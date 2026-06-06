using UnityEngine;

namespace YGame
{
    /// <summary>
    /// 基于 UnityEngine.Time 的时间提供实现
    /// </summary>
    public class UnityTimeProvider : ITimeProvider
    {
        public float DeltaTime => Time.deltaTime;
        public float UnscaledTime => Time.unscaledTime;
        public float TimeScale
        {
            get => Time.timeScale;
            set => Time.timeScale = value;
        }
        public int FrameCount => Time.frameCount;
        public float RealtimeSinceStartup => Time.realtimeSinceStartup;
    }
}
