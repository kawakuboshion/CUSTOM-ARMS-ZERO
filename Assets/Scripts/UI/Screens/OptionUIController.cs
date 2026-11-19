using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Common;
using Systems;

namespace UI
{
    public class OptionUIController : MonoBehaviour
    {
        [Header("音量調整スライダー（Min: 0, Max: 1）")]
        [SerializeField] private Slider masterSlider;
        [SerializeField] private Slider bgmSlider;
        [SerializeField] private Slider seSlider;

        [Header("戻るボタン")]
        [SerializeField] private Button closeButton;

        [Header("SEスライダー操作時のテスト音")]
        [SerializeField] private string testSeKey = "SelectSE";

        private float sePreviewCooldown = 0f;
        private InputAction cancelAction;

        private void Awake()
        {
            // Escキーやキャンセルボタンでも閉じられるようにする
            cancelAction = InputSystem.actions.FindAction("Pause");
        }

        private void OnEnable()
        {
            if (SoundManager.Instance != null)
            {
                if (masterSlider != null)
                {
                    masterSlider.SetValueWithoutNotify(SoundManager.Instance.MasterVolume);
                    masterSlider.onValueChanged.AddListener(OnMasterSliderChanged);
                }

                if (bgmSlider != null)
                {
                    bgmSlider.SetValueWithoutNotify(SoundManager.Instance.BgmMasterVolume);
                    bgmSlider.onValueChanged.AddListener(OnBgmSliderChanged);
                }

                if (seSlider != null)
                {
                    seSlider.SetValueWithoutNotify(SoundManager.Instance.SeMasterVolume);
                    seSlider.onValueChanged.AddListener(OnSeSliderChanged);
                }
            }

            if (closeButton != null)
            {
                closeButton.onClick.AddListener(OnClickClose);
            }
        }

        private void OnDisable()
        {
            if (masterSlider != null) masterSlider.onValueChanged.RemoveListener(OnMasterSliderChanged);
            if (bgmSlider != null) bgmSlider.onValueChanged.RemoveListener(OnBgmSliderChanged);
            if (seSlider != null) seSlider.onValueChanged.RemoveListener(OnSeSliderChanged);
            if (closeButton != null) closeButton.onClick.RemoveListener(OnClickClose);
        }

        private void Update()
        {
            if (sePreviewCooldown > 0f)
            {
                sePreviewCooldown -= Time.unscaledDeltaTime;
            }

            // Escキー等が押されたらオプションシーンを閉じる
            if (cancelAction != null && cancelAction.WasPressedThisFrame())
            {
                OnClickClose();
            }
        }

        private void OnMasterSliderChanged(float value)
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.SetMasterVolume(value);
            }
        }

        private void OnBgmSliderChanged(float value)
        {
            if (SoundManager.Instance != null) SoundManager.Instance.SetBgmMasterVolume(value);
        }

        private void OnSeSliderChanged(float value)
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.SetSeMasterVolume(value);
                if (!string.IsNullOrEmpty(testSeKey) && sePreviewCooldown <= 0f)
                {
                    SoundManager.Instance.PlaySE(testSeKey);
                    sePreviewCooldown = 0.15f;
                }
            }
        }

        //「戻る」ボタンから呼ばれる処理
        public void OnClickClose()
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySE("CancelSE");
            }
            OptionSceneLoader.CloseOptionScene();
        }
    }
}
