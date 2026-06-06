using UnityEngine;

namespace YGame
{
    /// <summary>
    /// Unity GameObject 的 IGameEntity 实现
    /// 作为 GameUnity.dll 与 Unity 的桥接层
    /// </summary>
    public class UnityGameEntity : IGameEntity
    {
        private readonly GameObject _gameObject;
        private readonly Transform _transform;

        public string Id { get; }
        public string Name
        {
            get => _gameObject.name;
            set => _gameObject.name = value;
        }

        public (float x, float y, float z) Position
        {
            get => (_transform.position.x, _transform.position.y, _transform.position.z);
            set => _transform.position = new Vector3(value.x, value.y, value.z);
        }

        public (float x, float y, float z) Rotation
        {
            get => (_transform.eulerAngles.x, _transform.eulerAngles.y, _transform.eulerAngles.z);
            set => _transform.eulerAngles = new Vector3(value.x, value.y, value.z);
        }

        public (float x, float y, float z) Scale
        {
            get => (_transform.localScale.x, _transform.localScale.y, _transform.localScale.z);
            set => _transform.localScale = new Vector3(value.x, value.y, value.z);
        }

        public bool IsActive
        {
            get => _gameObject.activeSelf;
            set => _gameObject.SetActive(value);
        }

        public UnityGameEntity(GameObject gameObject)
        {
            _gameObject = gameObject;
            _transform = gameObject.transform;
            Id = gameObject.GetInstanceID().ToString();
        }

        public IGameEntity GetChild(string name)
        {
            var child = _transform.Find(name);
            return child != null ? new UnityGameEntity(child.gameObject) : null;
        }

        public T AddComponent<T>() where T : class
        {
            return _gameObject.AddComponent(typeof(T)) as T;
        }

        public T GetComponent<T>() where T : class
        {
            return _gameObject.GetComponent(typeof(T)) as T;
        }

        public void Destroy()
        {
            Object.Destroy(_gameObject);
        }

        /// <summary>
        /// 创建新实体（静态工厂方法）
        /// </summary>
        public static UnityGameEntity Create(string name)
        {
            var go = new GameObject(name);
            return new UnityGameEntity(go);
        }
    }
}
