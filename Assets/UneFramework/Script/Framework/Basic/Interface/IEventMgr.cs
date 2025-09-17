using System;

public interface IEventMgr
{
    void AddListener<T>(string eventName, Action<T> listener);
    void RemoveListener<T>(string eventName, Action<T> listener);
    void Broadcast<T>(string eventName, T eventData);
    void Clear();
}
