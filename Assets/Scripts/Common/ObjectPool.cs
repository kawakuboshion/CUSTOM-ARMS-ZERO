using Bullet;
using System.Collections.Generic;
using UnityEngine;

namespace Common
{
    public class ObjectPool : MonoBehaviour
    {
        public static ObjectPool Instance { get; private set; }

        [System.Serializable]
        public struct PoolConfig
        {
            public BulletType type;       // 弾の種類
            public GameObject prefab;    // 弾のプレハブ
            public int defaultCount;     // 最初に生成しておく個数
        }

        [SerializeField] private List<PoolConfig> poolConfigs;

        // 種類ごとに「非アクティブな弾」をストックする辞書
        private Dictionary<BulletType, Queue<GameObject>> poolDictionary = new Dictionary<BulletType, Queue<GameObject>>();
        // プレハブを素早く検索するための辞書
        private Dictionary<BulletType, GameObject> prefabDictionary = new Dictionary<BulletType, GameObject>();

        private void Awake()
        {
            if (Instance == null) { Instance = this; }
            else { Destroy(gameObject); return; }

            InitPool();
        }

        /// <summary>
        /// プールの初期化
        /// </summary>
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
        }

        /// <summary>
        /// 弾をプールから借りる
        /// </summary>
        /// <param name="type">弾の種類</param>
        /// <param name="position">弾の座標</param>
        /// <param name="rotation">弾の回転</param>
        /// <returns>弾</returns>
        public GameObject Launch(BulletType type, HitTarget target, Vector3 position, Quaternion rotation)
        {
            if (!poolDictionary.ContainsKey(type))
            {
                Debug.LogWarning($"プールに {type} が登録されていません。");
                return null;
            }

            GameObject obj;

            // プールに空きがあれば使い回し、なければ新しく生成する
            if (poolDictionary[type].Count > 0)
            {
                obj = poolDictionary[type].Dequeue();
            }
            else
            {
                obj = Instantiate(prefabDictionary[type], transform);
            }

            // 弾のターゲットを設定
            obj.transform.GetComponent<BulletBase>().SetHitTarget(target);

            // 位置と角度を設定してアクティブにする
            obj.transform.position = position;
            obj.transform.rotation = rotation;
            obj.SetActive(true);

            return obj;
        }

        /// <summary>
        /// 弾をプールに戻す
        /// </summary>
        /// <param name="type">弾の種類</param>
        /// <param name="obj">弾</param>
        public void ReturnToPool(BulletType type, GameObject obj)
        {
            obj.SetActive(false);
            obj.transform.SetParent(transform); // プールの子要素に戻して整理
            poolDictionary[type].Enqueue(obj);
        }
    }
}
