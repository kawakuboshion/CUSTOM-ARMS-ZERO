using Player;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
    public class PlayerHpBar : MonoBehaviour
    {
        [SerializeField] private Slider hpSlider; // UIのSliderをセット
        [SerializeField] private float lerpSpeed = 5f; // ゲージが追従する滑らかさ

        private float targetFillAmount = 1f;



        // オブジェクトが有効になったとき、プレイヤーのイベントを監視し始める
        private void OnEnable()
        {
            PlayerStatus.OnHpChanged += ReceiveHpChanged;
        }

        // オブジェクトが無効（シーン終了など）になったとき、監視を解除する（メモリリーク防止）
        private void OnDisable()
        {
            PlayerStatus.OnHpChanged -= ReceiveHpChanged;
        }

        // プレイヤーが被弾すると、この関数が自動的に呼び出される
        private void ReceiveHpChanged(float currentHp, float maxHp)
        {
            if (maxHp <= 0) return;
            targetFillAmount = currentHp / maxHp;
        }

        void Update()
        {
            if (hpSlider == null) return;

            // 現在のゲージ位置から、目標の位置まで滑らかに補間移動（アニメーション効果）
            hpSlider.value = Mathf.Lerp(hpSlider.value, targetFillAmount, lerpSpeed * Time.deltaTime);
        }
    }
}
