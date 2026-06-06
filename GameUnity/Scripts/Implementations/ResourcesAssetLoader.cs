using UnityEngine;

namespace YGame
{
    /// <summary>
    /// 基于 Resources.Load 的资源加载实现
    /// </summary>
    public class ResourcesAssetLoader : IAssetLoader
    {
        public T Load<T>(string path) where T : class
        {
            var obj = Resources.Load(path, typeof(T));
            return obj as T;
        }

        public void LoadAsync<T>(string path, System.Action<T> onCompleted) where T : class
        {
            var request = Resources.LoadAsync(path, typeof(T));
            request.completed += _ =>
            {
                onCompleted?.Invoke(request.asset as T);
            };
        }

        public void Preload(string path)
        {
            Resources.Load(path);
        }

        public IGameEntity Instantiate(string prefabPath)
        {
            var prefab = Resources.Load<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogError($"[ResourcesAssetLoader] Failed to load prefab: {prefabPath}");
                return null;
            }
            var go = Object.Instantiate(prefab);
            return new UnityGameEntity(go);
        }

        public IGameEntity Instantiate(string prefabPath, (float x, float y, float z) position)
        {
            var entity = Instantiate(prefabPath);
            if (entity != null)
            {
                entity.Position = position;
            }
            return entity;
        }

        public void Release(string path)
        {
            // Resources.UnloadAsset 需要传入 Object 实例，
            // 此处简化处理，实际项目建议配合引用计数
            // Resources.UnloadUnusedAssets();
        }
    }
}
