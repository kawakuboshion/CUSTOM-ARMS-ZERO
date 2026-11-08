using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets; // Addressablesを使用するため必須
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Item
{
    public class ItemDropManager : MonoBehaviour
    {
        public static ItemDropManager Instance { get; private set; }

        [Header("共通のアイテムベースプレハブ")]
        [SerializeField] private GameObject itemBasePrefab;

        [Header("デフォルトのドロップ確率 (0.0〜1.0)")]
        [Range(0f, 1f)]
        [SerializeField] private float defaultDropChance = 0.3f;

        private List<ItemData> dropItems = new List<ItemData>(); // 💡ロードされたドロップ用リスト
        private bool isReady = false;

        private void Awake()
        {
            if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
            else { Destroy(gameObject); return; }

            LoadDropItemsAsync();
        }

        // Addressablesを使って、指定ラベルのドロップ用アセットを一括非同期ロード
        private void LoadDropItemsAsync()
        {
            Addressables.LoadAssetsAsync<ItemData>("DropItems", null).Completed += handle =>
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    dropItems = new List<ItemData>(handle.Result);
                    isReady = dropItems.Count > 0;
                    Debug.Log($"[ItemDropManager] ドロップ用データを {dropItems.Count} 件ロードし初期化しました。");
                }
                else
                {
                    Debug.LogError($"[ItemDropManager] ラベル [DropItems] のロードに失敗しました。");
                }
            };
        }

        public void TryDropItem(Vector3 dropPosition, float customDropChance = -1f)
        {
            // ロードが完了していないか、リストが空ならドロップ処理をスキップ
            if (!isReady || itemBasePrefab == null || dropItems.Count == 0) return;

            float chance = (customDropChance >= 0f) ? customDropChance : defaultDropChance;
            if (Random.value > chance) return;

            ItemData chosenItem = dropItems[Random.Range(0, dropItems.Count)];

            GameObject itemObj = Instantiate(itemBasePrefab, dropPosition, Quaternion.identity);
            PowerUpItem powerUpItem = itemObj.GetComponent<PowerUpItem>();
            if (powerUpItem != null)
            {
                powerUpItem.SetItemData(chosenItem);
            }
        }
    }
}
