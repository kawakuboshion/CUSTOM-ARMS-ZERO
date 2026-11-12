using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Common
{
    public class ObjectPool : MonoBehaviour
    {
        public static ObjectPool Instance { get; private set; }

        [System.Serializable]
        public struct PoolConfig
        {
            public PoolObjectType type;
            public GameObject prefab;
            public int defaultCount;
        }

        [Header("プール対象の設定リスト")]
        [SerializeField] private List<PoolConfig> poolConfigs;

        private Dictionary<PoolObjectType, Queue<GameObject>> poolDictionary = new Dictionary<PoolObjectType, Queue<GameObject>>();
        private Dictionary<PoolObjectType, GameObject> prefabDictionary = new Dictionary<PoolObjectType, GameObject>();
        private bool isPoolInitialized = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnEnable() => SceneManager.sceneLoaded += OnSceneLoaded;
        private void OnDisable() => SceneManager.sceneLoaded -= OnSceneLoaded;

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            bool isGameplayScene = FindAnyObjectByType<Enemy.EnemySpawner>() != null;
            bool isCustomizeScene = FindAnyObjectByType<Player.PlayerShowCustomize>() != null;

            if (isGameplayScene || isCustomizeScene)
            {
                if (!isPoolInitialized) InitPool();
                else ResetAllObjects();
            }
        }

        private void InitPool()
        {
            foreach (var config in poolConfigs)
            {
                if (config.prefab == null) continue;

                poolDictionary[config.type] = new Queue<GameObject>();
                prefabDictionary[config.type] = config.prefab;

                for (int i = 0; i < config.defaultCount; i++)
                {
                    GameObject obj = Instantiate(config.prefab, transform);
                    obj.SetActive(false);
                    poolDictionary[config.type].Enqueue(obj);
                }
            }
            isPoolInitialized = true;
        }

        private void ResetAllObjects()
        {
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(false);
            }
        }

        // 汎用的な取得メソッド（弾・エフェクト・アイテム共通）
        public GameObject Spawn(PoolObjectType type, Vector3 position, Quaternion rotation)
        {
            if (!isPoolInitialized || !poolDictionary.ContainsKey(type)) return null;

            GameObject obj = (poolDictionary[type].Count > 0)
                ? poolDictionary[type].Dequeue()
                : Instantiate(prefabDictionary[type], transform);

            obj.transform.position = position;
            obj.transform.rotation = rotation;
            obj.SetActive(true);
            return obj;
        }

        // 汎用的な返却メソッド
        public void ReturnToPool(PoolObjectType type, GameObject obj)
        {
            obj.SetActive(false);
            obj.transform.SetParent(transform);
            poolDictionary[type].Enqueue(obj);
        }
    }
}
