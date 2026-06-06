namespace YGame
{
    /// <summary>
    /// 时间抽象接口
    /// 替代 UnityEngine.Time，使 GameProject 不直接依赖 Unity
    /// </summary>
    public interface ITimeProvider
    {
        /// <summary>
        /// 上一帧到当前帧的时间间隔（秒）
        /// 对应 Time.deltaTime
        /// </summary>
        float DeltaTime { get; }

        /// <summary>
        /// 游戏开始后的总时间（秒），不受 Time.timeScale 影响
        /// 对应 Time.unscaledTime
        /// </summary>
        float UnscaledTime { get; }

        /// <summary>
        /// 当前时间缩放因子
        /// 对应 Time.timeScale
        /// </summary>
        float TimeScale { get; set; }

        /// <summary>
        /// 当前帧数
        /// 对应 Time.frameCount
        /// </summary>
        int FrameCount { get; }

        /// <summary>
        /// 真实时间（系统时间戳）
        /// </summary>
        float RealtimeSinceStartup { get; }
    }
}
