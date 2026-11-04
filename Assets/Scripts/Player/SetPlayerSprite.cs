using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class SetPlayerSprite : MonoBehaviour
    {
        [SerializeField] private List<PlayerSpriteSetting> playerSprites;

        // オブジェクトが有効になったとき、プレイヤーのイベントを監視し始める
        private void OnEnable()
        {
            PlayerStatus.OnHpChanged += SetSprite;
        }

        // オブジェクトが無効（シーン終了など）になったとき、監視を解除する（メモリリーク防止）
        private void OnDisable()
        {
            PlayerStatus.OnHpChanged -= SetSprite;
        }

        private void SetSprite(float currentHp, float maxHp)
        {
            foreach(PlayerSpriteSetting setting in playerSprites)
            {
                if (setting.HpRatio >= (currentHp / maxHp))
                {
                    GetComponent<SpriteRenderer>().sprite = setting.Sprite;
                }
            }
        }
    }

    [System.Serializable]
    public struct PlayerSpriteSetting
    {
        public Sprite Sprite;
        public float HpRatio;
    }
}
