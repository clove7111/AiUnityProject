namespace YGame
{
    /// <summary>
    /// 游戏实体抽象接口
    /// 封装 Transform 操作，使 GameProject 不直接引用 Unity GameObject
    /// </summary>
    public interface IGameEntity
    {
        /// <summary>
        /// 实体唯一标识
        /// </summary>
        string Id { get; }

        /// <summary>
        /// 实体名称
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// 世界坐标位置
        /// </summary>
        (float x, float y, float z) Position { get; set; }

        /// <summary>
        /// 欧拉角旋转
        /// </summary>
        (float x, float y, float z) Rotation { get; set; }

        /// <summary>
        /// 缩放
        /// </summary>
        (float x, float y, float z) Scale { get; set; }

        /// <summary>
        /// 实体是否激活
        /// </summary>
        bool IsActive { get; set; }

        /// <summary>
        /// 获取子实体
        /// </summary>
        IGameEntity GetChild(string name);

        /// <summary>
        /// 添加组件（泛型，由具体实现决定）
        /// </summary>
        T AddComponent<T>() where T : class;

        /// <summary>
        /// 获取组件
        /// </summary>
        T GetComponent<T>() where T : class;

        /// <summary>
        /// 销毁实体
        /// </summary>
        void Destroy();
    }
}
