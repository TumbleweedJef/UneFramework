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


    // 新增Unity对象检查扩展方法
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
        #region Singleton
        private static readonly Lazy<EventMgr> _instance = new(() => new EventMgr());
        public static EventMgr Instance => _instance.Value;
        private EventMgr() { }
        #endregion

        #region 内部数据结构
        private class EventHandlerWrapper
        {
            public WeakReference<Delegate> HandlerRef;
            public Delegate StrongRef;
            public EventPriority Priority;
            public WeakReference<object> OwnerRef;  // 新增对象绑定引用

            // 新增方法检查处理器有效性
            public bool IsValid()
            {
                // 检查处理器引用
                if (!HandlerRef.TryGetTarget(out var handler)) return false;

                // 检查处理器目标对象有效性
                if (handler.Target != null && !handler.Target.IsAlive())
                    return false;

                // 检查绑定对象有效性
                if (OwnerRef != null &&
                    (!OwnerRef.TryGetTarget(out var owner) || !owner.IsAlive()))
                    return false;

                return true;
            }
        }

        private readonly Dictionary<Type, List<EventHandlerWrapper>> _eventHandlers = new();
        private readonly List<IEventInterceptor> _interceptors = new();
        private readonly List<EventDebugInfo> _eventLogs = new();
        #endregion

        #region 添加监听器（增强版）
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
        #endregion

        #region 事件广播优化
        public void Broadcast<T>(T eventData) where T : GameEvent
        {
            RecordEvent(typeof(T));

            // 拦截器预处理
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
                    // 使用IsValid方法进行完整有效性检查
                    var validWrappers = handlers.Where(w => w.IsValid()).ToList();

                    // 清理无效处理器
                    if (validWrappers.Count != handlers.Count)
                    {
                        _eventHandlers[eventType] = validWrappers;
                    }

                    // 构建执行列表时进行最终验证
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

            // 执行处理器时进行最终检查
            foreach (var handler in validHandlers)
            {
                try
                {
                    if (handler.Target.IsAlive()) // 最终确认
                    {
                        handler(eventData);
                    }
                }
                catch (MissingReferenceException)
                {
                    // 记录日志或自动移除无效处理器
                    UnityEngine.Debug.LogWarning($"自动清理已销毁对象的事件处理器: {typeof(T).Name}");
                    RemoveListener<T>(handler);
                }
            }

            // 拦截器后处理
            foreach (var interceptor in _interceptors)
            {
                interceptor.PostHandle(eventData);
            }
        }
        #endregion

        #region 核心注册逻辑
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

                // 插入排序保持优先级顺序
                int index = handlers.FindIndex(w => w.Priority > priority);
                handlers.Insert(index < 0 ? handlers.Count : index, wrapper);
            }
        }
        #endregion

        // 其他方法保持不变...
        #region 移除监听器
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
        #endregion

        #region 拦截器相关
        public void RegisterInterceptor(IEventInterceptor interceptor)
        {
            lock (_interceptors)
            {
                if (!_interceptors.Contains(interceptor))
                    _interceptors.Add(interceptor);
            }
        }
        #endregion

        #region 日志 & 清理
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
        #endregion
    }
}