namespace YGame
{
    /// <summary>
    /// 游戏核心入口
    /// 纯 C# 实现，不引用任何 Unity 命名空间
    /// 通过 YGameUnity 获取所有 Unity 依赖
    /// </summary>
    public class GameCore
    {
        private static GameCore _instance;
        public static GameCore Instance => _instance ??= new GameCore();

        /// <summary>
        /// 游戏是否已初始化
        /// </summary>
        public bool IsInitialized { get; private set; }

        /// <summary>
        /// 初始化游戏核心
        /// </summary>
        public void Initialize()
        {
            if (IsInitialized) return;

            // TODO: 初始化游戏系统
            // - 加载配置
            // - 初始化技能系统
            // - 初始化连招系统
            // - 初始化 AI 行为树
            // - 初始化世界生成器

            IsInitialized = true;
        }

        /// <summary>
        /// 游戏主循环更新（每帧调用）
        /// </summary>
        public void Update()
        {
            if (!IsInitialized) return;

            float deltaTime = YGameUnity.TimeProvider.DeltaTime;

            // TODO: 更新游戏系统
            // - 更新输入处理
            // - 更新技能冷却
            // - 更新 AI 行为
            // - 更新世界状态
        }

        /// <summary>
        /// 固定频率更新（物理更新）
        /// </summary>
        public void FixedUpdate()
        {
            if (!IsInitialized) return;

            // TODO: 固定频率逻辑
            // - 物理相关计算
            // - 角色移动
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Shutdown()
        {
            // TODO: 清理资源
            IsInitialized = false;
        }
    }
}
