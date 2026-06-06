using UnityEngine;

namespace YGame
{
    /// <summary>
    /// Unity 场景入口
    /// 唯一继承 MonoBehaviour 的类，作为 GameProject.dll 与 Unity 的桥接
    /// 挂载到场景中的空 GameObject 上
    /// </summary>
    public class GameLauncher : MonoBehaviour
    {
        [Header("启动配置")]
        [SerializeField] private bool _autoInitialize = true;

        private void Awake()
        {
            if (_autoInitialize)
            {
                GameCore.Instance.Initialize();
            }
        }

        private void Update()
        {
            GameCore.Instance.Update();
        }

        private void FixedUpdate()
        {
            GameCore.Instance.FixedUpdate();
        }

        private void OnDestroy()
        {
            GameCore.Instance.Shutdown();
        }
    }
}
