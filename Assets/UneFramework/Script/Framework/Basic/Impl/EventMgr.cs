using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using UnityEngine;

namespace UneFramework
{
    public abstract class GameEvent { }

    public enum EventPriority
    {
        Critical,
        High,
        Normal,
        Low
    }

    public interface IEventInterceptor
    {
        bool PreHandle<T>(ref T eventData) where T : GameEvent;
        void PostHandle<T>(T eventData) where T : GameEvent;
    }

    public class EventDebugInfo
    {
        public Type EventType { get; set; }
        public DateTime TriggerTime { get; set; }
        public StackTrace CallStack { get; set; }
    }

    internal static class UnityObjectExtensions
    {
        public static bool IsAlive(this object obj)
        {
            if (obj is UnityEngine.Object unityObj)
                return unityObj != null && unityObj;
            return obj != null;
        }
    }

    public sealed class EventMgr
    {
        private static readonly Lazy<EventMgr> _instance = new(() => new EventMgr());
        public static EventMgr Instance => _instance.Value;
        private EventMgr() { }

        private class EventHandlerWrapper
        {
            public WeakReference<Delegate> HandlerRef;
            public Delegate StrongRef;
            public EventPriority Priority;
            public WeakReference<object> OwnerRef;

            public bool IsValid()
            {
                if (!HandlerRef.TryGetTarget(out var handler)) return false;

                if (handler.Target != null && !handler.Target.IsAlive())
                    return false;

                if (OwnerRef != null &&
                    (!OwnerRef.TryGetTarget(out var owner) || !owner.IsAlive()))
                    return false;

                return true;
            }
        }

        private readonly Dictionary<Type, List<EventHandlerWrapper>> _eventHandlers = new();
        private readonly List<IEventInterceptor> _interceptors = new();
        private readonly List<EventDebugInfo> _eventLogs = new();

        public void AddListener<T>(Action<T> handler, EventPriority priority = EventPriority.Normal)
            where T : GameEvent
        {
            AddInternal(handler, priority, true, handler.Target);
        }

        public void AddListener<T>(object owner, Action<T> handler, EventPriority priority = EventPriority.Normal)
            where T : GameEvent
        {
            if (owner == null) throw new ArgumentNullException(nameof(owner));
            AddInternal(handler, priority, true, owner);
        }

        public void AddWeakListener<T>(Action<T> handler, EventPriority priority = EventPriority.Normal)
            where T : GameEvent
        {
            AddInternal(handler, priority, false, handler.Target);
        }

        public void AddWeakListener<T>(object owner, Action<T> handler, EventPriority priority = EventPriority.Normal)
            where T : GameEvent
        {
            if (owner == null) throw new ArgumentNullException(nameof(owner));
            AddInternal(handler, priority, false, owner);
        }

        public void Broadcast<T>(T eventData) where T : GameEvent
        {
            RecordEvent(typeof(T));

            foreach (var interceptor in _interceptors)
            {
                if (!interceptor.PreHandle(ref eventData))
                    return;
            }

            List<Action<T>> validHandlers = new();
            Type eventType = typeof(T);

            lock (_eventHandlers)
            {
                if (_eventHandlers.TryGetValue(eventType, out var handlers))
                {
                    var validWrappers = handlers.Where(w => w.IsValid()).ToList();

                    if (validWrappers.Count != handlers.Count)
                    {
                        _eventHandlers[eventType] = validWrappers;
                    }

                    foreach (var wrapper in validWrappers.OrderBy(w => w.Priority))
                    {
                        if (wrapper.HandlerRef.TryGetTarget(out Delegate handler))
                        {
                            var action = handler as Action<T>;
                            if (action != null && action.Target.IsAlive())
                            {
                                validHandlers.Add(action);
                            }
                        }
                    }
                }
            }

            foreach (var handler in validHandlers)
            {
                try
                {
                    if (handler.Target.IsAlive())
                    {
                        handler(eventData);
                    }
                }
                catch (MissingReferenceException)
                {
                    UnityEngine.Debug.LogWarning($"自动清理已销毁对象的事件处理器: {typeof(T).Name}");
                    RemoveListener<T>(handler);
                }
            }

            foreach (var interceptor in _interceptors)
            {
                interceptor.PostHandle(eventData);
            }
        }

        private void AddInternal<T>(Action<T> handler, EventPriority priority, bool useStrongRef, object owner)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));

            Type eventType = typeof(T);
            var wrapper = new EventHandlerWrapper
            {
                HandlerRef = new WeakReference<Delegate>(handler),
                StrongRef = useStrongRef ? handler : null,
                Priority = priority,
                OwnerRef = owner != null ? new WeakReference<object>(owner) : null
            };

            lock (_eventHandlers)
            {
                if (!_eventHandlers.TryGetValue(eventType, out var handlers))
                {
                    handlers = new List<EventHandlerWrapper>();
                    _eventHandlers[eventType] = handlers;
                }

                int index = handlers.FindIndex(w => w.Priority > priority);
                handlers.Insert(index < 0 ? handlers.Count : index, wrapper);
            }
        }

        public void RemoveListener<T>(Action<T> handler) where T : GameEvent
        {
            Type eventType = typeof(T);
            lock (_eventHandlers)
            {
                if (_eventHandlers.TryGetValue(eventType, out var handlers))
                {
                    var wrapper = handlers.FirstOrDefault(w =>
                        w.HandlerRef.TryGetTarget(out var target) && target == (Delegate)handler);

                    if (wrapper != null)
                    {
                        handlers.Remove(wrapper);
                    }

                    if (handlers.Count == 0)
                        _eventHandlers.Remove(eventType);
                }
            }
        }

        public void RemoveAllListeners(object owner)
        {
            if (owner == null) return;

            lock (_eventHandlers)
            {
                var emptyKeys = new List<Type>();

                foreach (var kvp in _eventHandlers)
                {
                    kvp.Value.RemoveAll(w =>
                        w.OwnerRef != null &&
                        w.OwnerRef.TryGetTarget(out var o) &&
                        ReferenceEquals(o, owner));

                    if (kvp.Value.Count == 0)
                        emptyKeys.Add(kvp.Key);
                }

                foreach (var key in emptyKeys)
                    _eventHandlers.Remove(key);
            }
        }

        public void RegisterInterceptor(IEventInterceptor interceptor)
        {
            lock (_interceptors)
            {
                if (!_interceptors.Contains(interceptor))
                    _interceptors.Add(interceptor);
            }
        }

        public IEnumerable<EventDebugInfo> GetEventLogs()
        {
            lock (_eventLogs)
            {
                return _eventLogs.ToArray();
            }
        }

        public void Clear()
        {
            lock (_eventHandlers)
            {
                _eventHandlers.Clear();
            }
        }

        private void RecordEvent(Type eventType)
        {
#if DEBUG
            lock (_eventLogs)
            {
                _eventLogs.Add(new EventDebugInfo
                {
                    EventType = eventType,
                    TriggerTime = DateTime.Now,
                    CallStack = new StackTrace(2, true)
                });

                if (_eventLogs.Count > 100)
                {
                    _eventLogs.RemoveAt(0);
                }
            }
#endif
        }
    }
}
