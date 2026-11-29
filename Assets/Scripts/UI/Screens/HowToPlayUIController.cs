using Common;
using Systems;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

namespace UI
{
    public class HowToPlayUIController : MonoBehaviour
    {
        [Header("戻るボタン")]
        [SerializeField] private Button closeButton;
        private InputAction cancelAction;

        private void Awake()
        {
            // Escキーやキャンセルボタンでも閉じられるようにする
            cancelAction = InputSystem.actions.FindAction("Pause");
        }

        private void OnEnable()
        {
            if (closeButton != null) closeButton.onClick.AddListener(OnClickClose);
        }

        private void OnDisable()
        {
            if (closeButton != null) closeButton.onClick.RemoveListener(OnClickClose);
        }

        void Update()
        {
            // Escキー等が押されたらオプションシーンを閉じる
            if (cancelAction != null && cancelAction.WasPressedThisFrame())
            {
                OnClickClose();
            }
        }

        //「戻る」ボタンから呼ばれる処理
        public void OnClickClose()
        {
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySE("CancelSE");
            }
            HowToPlaySceneLoader.CloseHowToPlayScene();
        }
    }
}
