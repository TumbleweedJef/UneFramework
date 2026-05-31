using System;
using System.Collections.Generic;
using UnityEngine;

namespace UneFramework
{
    public class AnimEventRelay : MonoBehaviour
    {
        private readonly Dictionary<string, Action<AnimEvent>> mLocalHandlers = new();

        public void Register(string eventName, Action<AnimEvent> handler)
        {
            if (mLocalHandlers.ContainsKey(eventName))
                mLocalHandlers[eventName] += handler;
            else
                mLocalHandlers[eventName] = handler;
        }

        public void Unregister(string eventName, Action<AnimEvent> handler)
        {
            if (!mLocalHandlers.ContainsKey(eventName)) return;
            mLocalHandlers[eventName] -= handler;
            if (mLocalHandlers[eventName] == null)
                mLocalHandlers.Remove(eventName);
        }

        public void UnregisterAll(string eventName)
        {
            mLocalHandlers.Remove(eventName);
        }

        // Unity AnimationEvent 回调入口 —— Animation Clip 中配置调用此方法
        public void OnAnimEvent(AnimationEvent evt)
        {
            var animEvent = new AnimEvent(
                gameObject,
                evt.stringParameter,
                evt.intParameter,
                evt.floatParameter
            );

            if (mLocalHandlers.TryGetValue(evt.stringParameter, out var handler))
                handler.Invoke(animEvent);

            EventMgr.Instance.Broadcast(animEvent);
        }
    }
}
