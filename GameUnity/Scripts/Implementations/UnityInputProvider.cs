using UnityEngine;

namespace YGame
{
    /// <summary>
    /// 基于 Unity Input 的输入实现
    /// </summary>
    public class UnityInputProvider : IInputProvider
    {
        public float GetAxisHorizontal()
        {
            return Input.GetAxis("Horizontal");
        }

        public float GetAxisVertical()
        {
            return Input.GetAxis("Vertical");
        }

        public bool GetButtonDown(string buttonName)
        {
            return Input.GetButtonDown(buttonName);
        }

        public bool GetButton(string buttonName)
        {
            return Input.GetButton(buttonName);
        }

        public bool GetButtonUp(string buttonName)
        {
            return Input.GetButtonUp(buttonName);
        }

        public (float x, float y) GetMousePosition()
        {
            var pos = Input.mousePosition;
            return (pos.x, pos.y);
        }

        public bool AnyInput()
        {
            return Input.anyKey || Mathf.Abs(Input.GetAxis("Horizontal")) > 0.01f || Mathf.Abs(Input.GetAxis("Vertical")) > 0.01f;
        }
    }
}
