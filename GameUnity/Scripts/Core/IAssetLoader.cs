namespace YGame
{
    /// <summary>
    /// 资源加载抽象接口
    /// 通过宏定义切换底层实现（Resources / Addressables / AssetDatabase）
    /// </summary>
    public interface IAssetLoader
    {
        /// <summary>
        /// 同步加载资源
        /// </summary>
        T Load<T>(string path) where T : class;

        /// <summary>
        /// 异步加载资源（回调方式）
        /// </summary>
        void LoadAsync<T>(string path, System.Action<T> onCompleted) where T : class;

        /// <summary>
        /// 预加载资源到内存
        /// </summary>
        void Preload(string path);

        /// <summary>
        /// 实例化预制体，返回 IGameEntity 接口
        /// </summary>
        IGameEntity Instantiate(string prefabPath);

        /// <summary>
        /// 实例化预制体到指定位置
        /// </summary>
        IGameEntity Instantiate(string prefabPath, (float x, float y, float z) position);

        /// <summary>
        /// 释放资源
        /// </summary>
        void Release(string path);
    }
}
