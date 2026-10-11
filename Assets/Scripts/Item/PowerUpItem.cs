using Player;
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
            if (itemData == null) return;
            transform.Translate(Vector3.down * itemData.moveSpeed * Time.deltaTime);

            if (transform.position.y < -6f) Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                if (itemData != null)
                {
                    // 時間制限付きのバフアイテムの場合
                    if (itemData.isTemporaryBuff)
                    {
                        var buffHandler = collision.GetComponent<Player.BuffHandler>();
                        if (buffHandler != null)
                        {
                            // バフハンドラーにバフの種類・倍率・時間を叩き込む！
                            buffHandler.AddBuff(itemData.buffType, itemData.buffMultiplier, itemData.duration);
                        }
                    }
                    else
                    {
                        // 永続ステータス上昇
                        var playerStatus = collision.GetComponent<PlayerStatus>();

                        // --- ステータスの直接上昇（バフ） ---
                        if (playerStatus != null)
                        {
                            // プレイヤーの各ステータス値を直接強化する
                            switch (itemData.buffType)
                            {
                                case BuffType.MoveSpeedMultiplier:
                                    playerStatus.MoveSpeed *= itemData.buffMultiplier;
                                    playerStatus.RotateSpeed *= itemData.buffMultiplier;
                                    break;
                                case BuffType.FireRateMultiplier:
                                    playerStatus.FireRate *= itemData.buffMultiplier;
                                    break;
                            }
                        }
                    }
                }
                Destroy(gameObject);
            }
        }

    }
}
