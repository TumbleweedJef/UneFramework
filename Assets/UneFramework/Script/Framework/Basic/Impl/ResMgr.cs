using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace UneFramework
{
    public class ResMgr : IResMgr
    {
        // 资源缓存字典
        private Dictionary<string, ResourceItem> m_ResourceCache;

        public void Initialize()
        {
            m_ResourceCache = new Dictionary<string, ResourceItem>();
        }

        public void Deserialize()
        {
            //TODO
        }

        // 同步加载
        public T Load<T>(string path) where T : UnityEngine.Object
        {
            if (string.IsNullOrEmpty(path)) return null;

            // 检查缓存
            if (m_ResourceCache.TryGetValue(path, out ResourceItem item))
            {
                item.RefCount++;
                return item.Resource as T;
            }

            T resource = LoadFromAddressables<T>(path);

            if (resource != null)
            {
                m_ResourceCache[path] = new ResourceItem
                {
                    Resource = resource,
                    RefCount = 1,
                    LoadType = ResourceLoadType.Addressables
                };
            }

            return resource;
        }

        //带有加载器的同步加载
        public T Load<T>(AssetLoader loader, string path) where T : UnityEngine.Object
        {
            string newPath = $"{loader.Path}/{path}{loader.Extension}";

            if (string.IsNullOrEmpty(newPath)) return null;

            // 检查缓存
            if (m_ResourceCache.TryGetValue(newPath, out ResourceItem item))
            {
                item.RefCount++;
                return item.Resource as T;
            }

            T resource = LoadFromAddressables<T>(newPath);

            if (resource != null)
            {
                m_ResourceCache[newPath] = new ResourceItem
                {
                    Resource = resource,
                    RefCount = 1,
                    LoadType = ResourceLoadType.Addressables
                };
            }

            return resource;
        }

        // 异步加载
        public void LoadAsync<T>(string path, Action<T> callback) where T : UnityEngine.Object
        {
            GameMode.Instance.StartCoroutine(LoadAsyncCoroutine(path, callback));
        }

        private IEnumerator LoadAsyncCoroutine<T>(string path, Action<T> callback) where T : UnityEngine.Object
        {
            if (m_ResourceCache.TryGetValue(path, out ResourceItem item))
            {
                item.RefCount++;
                callback?.Invoke(item.Resource as T);
                yield break;
            }

            AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(path);
            yield return handle;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                T resource = handle.Result;
                m_ResourceCache[path] = new ResourceItem
                {
                    Resource = resource,
                    RefCount = 1,
                    LoadType = ResourceLoadType.Addressables
                };
                callback?.Invoke(resource);
            }
            else
            {
                Debug.LogError($"Load async failed: {path}");
                callback?.Invoke(null);
            }
        }

        // 释放资源
        public void Unload(string path, bool forceUnload = false)
        {
            if (m_ResourceCache.TryGetValue(path, out ResourceItem item))
            {
                item.RefCount--;

                if (item.RefCount <= 0 || forceUnload)
                {
                    switch (item.LoadType)
                    {
                        case ResourceLoadType.Addressables:
                            Addressables.Release(item.Resource);
                            break;
                    }

                    m_ResourceCache.Remove(path);
                }
            }
        }

        // 场景卸载时调用
        public void UnloadAll(bool forceUnload = false)
        {
            List<string> keys = new List<string>(m_ResourceCache.Keys);
            foreach (var key in keys)
            {
                Unload(key, forceUnload);
            }
        }

        // 同步加载Addressables资源
        private T LoadFromAddressables<T>(string path) where T : UnityEngine.Object
        {
            // 从 Addressables 中加载资源
            AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(path);

            // 阻塞当前线程，直到异步操作完成
            handle.WaitForCompletion();

            // 检查加载状态
            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                return handle.Result;
            }
            else
            {
                Debug.LogError($"Failed to load from Addressables: {path}");
                return null;
            }
        }

       
    }

}