using UnityEngine;

namespace Item
{
    [CreateAssetMenu(fileName = "NewItemData", menuName = "ScriptableObject/Item Data")]
    public class ItemData : ScriptableObject
    {
        [Header("アイテムの基本設定")]
        public string itemName;
        public Sprite itemSprite;
        public float moveSpeed = 2f;

        [Header("--- 時間制限付きバフ効果 ---")]
        public Buff.BuffDefinition buffDefinition; // 作成したバフの定義SOをセット
        public float buffMultiplier = 1.5f;            // 効果倍率
        public float duration = 3.0f;                  // 効果時間
    }
}
