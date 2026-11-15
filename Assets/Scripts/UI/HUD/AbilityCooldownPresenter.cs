using Ability;
using Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace STG.UI
{
    public class AbilityCooldownPresenter : MonoBehaviour
    {
        [System.Serializable]
        public struct AbilitySlotUI
        {
            public Image iconImage;              // アビリティのアイコン画像
            public Image cooldownOverlayImage;   // クールタイム中に覆いかぶさる暗幕ゲージ（Image Type = Filled）
            public TMP_Text cooldownText;        // 残り秒数のテキスト（例: "3.2"）
            public GameObject readyHighlight;    // 使用可能（クールタイム0）のときに光らせる枠など
        }

        [Header("スキル用UIスロット")]
        [SerializeField] private AbilitySlotUI skillSlot;

        [Header("必殺技用UIスロット")]
        [SerializeField] private AbilitySlotUI ultimateSlot;

        private void OnEnable()
        {
            AbilityExecutor.OnCooldownUpdated += UpdateSlotUI;
        }

        private void OnDisable()
        {
            AbilityExecutor.OnCooldownUpdated -= UpdateSlotUI;
        }

        private void UpdateSlotUI(AbilityCooldownInfo info)
        {
            // スキルか必殺技かで更新するUIスロットを切り替え
            AbilitySlotUI targetSlot = (info.type == AbilityType.Skill) ? skillSlot : ultimateSlot;

            // 1. アイコン画像の同期
            if (targetSlot.iconImage != null && info.icon != null)
            {
                targetSlot.iconImage.sprite = info.icon;
            }

            bool isCoolingDown = info.remainingTime > 0f;

            // 2. 暗幕ゲージ（Filled Image）の更新（1.0で真っ暗、0.0で完全に晴れ）
            if (targetSlot.cooldownOverlayImage != null)
            {
                targetSlot.cooldownOverlayImage.fillAmount = info.fillRatio;
            }

            // 3. 残り秒数テキストの更新（クールタイム中のみ小数点1桁で表示）
            if (targetSlot.cooldownText != null)
            {
                targetSlot.cooldownText.gameObject.SetActive(isCoolingDown);
                if (isCoolingDown)
                {
                    targetSlot.cooldownText.text = $"{info.remainingTime:F1}";
                }
            }

            // 4. 使用可能時のハイライト枠表示
            if (targetSlot.readyHighlight != null)
            {
                targetSlot.readyHighlight.SetActive(!isCoolingDown);
            }
        }
    }
}
