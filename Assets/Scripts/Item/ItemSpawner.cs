using Common;
using System.Collections.Generic;
using Systems;
using UnityEngine;
using UnityEngine.AddressableAssets; 
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Item
{
    public class ItemSpawner : MonoBehaviour
    {
        [Header("共通のアイテムベースプレハブ")]
        [SerializeField] private GameObject itemBasePrefab;

        [Header("生成のルール設定")]
        [SerializeField] private float spawnInterval = 10f; // 10秒おきに生成

        private List<ItemData> spawnableItems;
        private bool isReady = false;
        private float timer;

        void Start()
        {
            LoadItemsAsync();
        }

        void Update()
        {
            timer += Time.deltaTime;
            if (timer >= spawnInterval)
            {
                timer = 0f;
                SpawnRandomItem();
            }
        }

        private void LoadItemsAsync()
        {
            Addressables.LoadAssetsAsync<ItemData>("SpawnableItems", null).Completed += handle =>
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    // 読み込まれたアセットリスト（IList）を自分のリストにコピー
                    spawnableItems = new List<ItemData>(handle.Result);
                    isReady = spawnableItems.Count > 0;
                    Debug.Log($"[ItemSpawner] アイテムデータを {spawnableItems.Count} 件ロードし初期化しました。");
                }
                else
                {
                    Debug.LogError($"[ItemSpawner] ラベル [SpawnableItems] のロードに失敗しました。");
                }
            };
        }

        private void SpawnRandomItem()
        {
            if (itemBasePrefab == null || spawnableItems.Count == 0) return;

            // 円形マップの内側に均等にばら撒くランダム座標計算
            // 単純にRandom.insideUnitCircleに半径を掛けると中心付近に密度が偏るため、平方根（Mathf.Sqrt）を使う
            float angle = Random.Range(0f, Mathf.PI * 2f);
            float radius = Mathf.Sqrt(Random.Range(0f, 1f)) * (GameManager.MapRadius * 0.8f); // 限界のフチすぎない位置（80%）にする

            Vector3 randomPosition = new Vector3(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius,
                0f
            );

            // アイテムリストからランダムに1つ選択
            ItemData selectedData = spawnableItems[Random.Range(0, spawnableItems.Count)];

            // アイテムを生成してデータを流し込む
            GameObject itemObj = ObjectPool.Instance.Spawn(PoolObjectType.PowerUpItem, randomPosition, Quaternion.identity);
            if (itemObj.TryGetComponent<PowerUpItem>(out var powerUpItem))
            {
                powerUpItem.SetItemData(selectedData);
            }
        }
    }
}
