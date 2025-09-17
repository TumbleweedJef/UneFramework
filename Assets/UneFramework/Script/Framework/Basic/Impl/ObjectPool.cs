using System;
using System.Collections.Generic;

namespace UneFramework
{
    public interface IPoolable
    {
        void OnGet();
        void OnRecycle();
        bool IsValid();
    }

    public class ObjectPool<T> where T : class
    {
        private readonly Stack<T> _pool = new Stack<T>();
        private readonly Func<T> _create;
        private readonly Action<T> _onGet;
        private readonly Action<T> _onRelease;
        private readonly int _maxSize;
        private int _activeCount;

        public int ActiveCount => _activeCount;
        public int InactiveCount => _pool.Count;
        public int TotalCount => _activeCount + _pool.Count;

        public ObjectPool(
            Func<T> create,
            Action<T> onGet = null,
            Action<T> onRelease = null,
            int initialSize = 0,
            int maxSize = 1000)
        {
            _create = create ?? throw new ArgumentNullException(nameof(create));
            _maxSize = Math.Max(maxSize, 1);

            // 自动处理IPoolable接口
            var isPoolable = typeof(IPoolable).IsAssignableFrom(typeof(T));
            _onGet = obj =>
            {
                if (isPoolable) (obj as IPoolable).OnGet();
                onGet?.Invoke(obj);
            };

            _onRelease = obj =>
            {
                if (isPoolable) (obj as IPoolable).OnRecycle();
                onRelease?.Invoke(obj);
            };

            Initialize(initialSize);
        }

        private void Initialize(int initialSize)
        {
            for (var i = 0; i < Math.Min(initialSize, _maxSize); i++)
            {
                _pool.Push(Create());
            }
        }

        public T Get()
        {
            lock (_pool)
            {
                T obj = null;
                while (_pool.Count > 0 && (obj = _pool.Pop()) != null)
                {
                    if (IsValid(obj)) break;
                    obj = null;
                }

                obj ??= Create();
                _activeCount++;
                _onGet(obj);
                return obj;
            }
        }

        public void Release(T obj)
        {
            if (obj == null) return;

            lock (_pool)
            {
                _activeCount--;
                _onRelease(obj);

                if (IsValid(obj) && _pool.Count < _maxSize)
                {
                    _pool.Push(obj);
                }
            }
        }

        public void Clear()
        {
            lock (_pool)
            {
                _pool.Clear();
            }
        }

        private T Create() => _create();

        private bool IsValid(T obj)
        {
            return obj switch
            {
                IPoolable p => p.IsValid(),
                _ => true
            };
        }
    }
}