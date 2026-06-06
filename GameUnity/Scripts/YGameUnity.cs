namespace YGame
{
    /// <summary>
    /// GameUnity 服务定位器
    /// 提供对 Unity 基础接口的单例访问
    /// GameProject 通过此类获取所有 Unity 依赖，不直接引用 UnityEngine
    /// </summary>
    public static class YGameUnity
    {
        private static IAssetLoader _assetLoader;
        private static IInputProvider _inputProvider;
        private static ITimeProvider _timeProvider;

        /// <summary>
        /// 资源加载器（懒加载）
        /// </summary>
        public static IAssetLoader AssetLoader => _assetLoader ??= new ResourcesAssetLoader();

        /// <summary>
        /// 输入提供器（懒加载）
        /// </summary>
        public static IInputProvider InputProvider => _inputProvider ??= new UnityInputProvider();

        /// <summary>
        /// 时间提供器（懒加载）
        /// </summary>
        public static ITimeProvider TimeProvider => _timeProvider ??= new UnityTimeProvider();

        /// <summary>
        /// 手动设置实现（用于测试注入）
        /// </summary>
        public static void SetAssetLoader(IAssetLoader loader) => _assetLoader = loader;
        public static void SetInputProvider(IInputProvider provider) => _inputProvider = provider;
        public static void SetTimeProvider(ITimeProvider provider) => _timeProvider = provider;

        /// <summary>
        /// 重置所有服务（测试/场景切换时使用）
        /// </summary>
        public static void Reset()
        {
            _assetLoader = null;
            _inputProvider = null;
            _timeProvider = null;
        }
    }
}
