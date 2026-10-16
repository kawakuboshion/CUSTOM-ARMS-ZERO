using UnityEngine;

namespace Item
{
    public class PowerUpItem : MonoBehaviour
    {
        [Header("アイテムの設計図データ")]
        [SerializeField] private ItemData itemData;

        private SpriteRenderer spriteRenderer;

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
            //if (itemData == null) return;
            //transform.Translate(Vector3.down * itemData.moveSpeed * Time.deltaTime);

            //if (transform.position.y < -6f) Destroy(gameObject);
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
                    }
                }
                Destroy(gameObject);
            }
        }

    }
}
