using UnityEngine;
using Common;
using Systems;

namespace Item
{
    public class PowerUpItem : MonoBehaviour, ICircleBoundary
    {
        [Header("アイテムの設計図データ")]
        [SerializeField] private ItemData itemData;
        private SpriteRenderer spriteRenderer;
        private Vector3 moveDirection = Vector3.down; // 基本の流れる方向

        void Start()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            if (itemData != null && spriteRenderer != null)
            {
                spriteRenderer.sprite = itemData.itemSprite;
            }
        }

        void Update()
        {
            if (itemData == null) return;
            transform.Translate(moveDirection * itemData.moveSpeed * Time.deltaTime);
            CheckCircleBoundary();
        }

        private void CheckCircleBoundary()
        {
            Vector2 centerToItem = transform.position;
            float currentDistance = centerToItem.magnitude;

            if (currentDistance > GameManager.MapRadius)
            {
                // マップの外枠（宇宙の果て）に流れ着いたら、自動で消滅させる
                Debug.Log($"アイテム [{itemData.itemName}] がマップ範囲外に流れたため消滅しました。");
                Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.transform.TryGetComponent(out Buff.BuffHandler buffHandler))
            {
                if (itemData != null)
                {
                    if (buffHandler != null)
                    {
                        // バフハンドラーにバフの種類・倍率・時間を叩き込む！
                        buffHandler.AddBuff(itemData.buffDefinition, itemData.buffMultiplier, itemData.duration);

                        SoundManager.Instance.PlaySE("GetItem");
                    }
                }
                Destroy(gameObject);
            }
        }

        public void SetItemData(ItemData data) => itemData = data;
    }
}
