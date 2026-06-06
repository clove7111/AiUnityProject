namespace YGame
{
    /// <summary>
    /// 输入抽象接口
    /// 封装键盘、鼠标、手柄输入，与 Unity Input 系统解耦
    /// </summary>
    public interface IInputProvider
    {
        /// <summary>
        /// 获取水平轴输入（-1 ~ 1）
        /// </summary>
        float GetAxisHorizontal();

        /// <summary>
        /// 获取垂直轴输入（-1 ~ 1）
        /// </summary>
        float GetAxisVertical();

        /// <summary>
        /// 检查按钮是否按下（当前帧）
        /// </summary>
        bool GetButtonDown(string buttonName);

        /// <summary>
        /// 检查按钮是否持续按住
        /// </summary>
        bool GetButton(string buttonName);

        /// <summary>
        /// 检查按钮是否抬起
        /// </summary>
        bool GetButtonUp(string buttonName);

        /// <summary>
        /// 获取鼠标位置
        /// </summary>
        (float x, float y) GetMousePosition();

        /// <summary>
        /// 检查是否有任何输入
        /// </summary>
        bool AnyInput();
    }
}
