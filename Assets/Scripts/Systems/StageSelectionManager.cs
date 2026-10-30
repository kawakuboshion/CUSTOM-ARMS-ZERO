using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Systems
{
    public class StageSelectionManager : MonoBehaviour
    {
        [Header("ステージ選択ボタンのリスト (要素0=ステージ1, 要素1=ステージ2...)")]
        [SerializeField] private List<Button> stageButtons;

        void Start()
        {
            RefreshStageButtons();
        }

        // セーブデータを確認して、ボタンの有効・無効をカチカチ切り替える核心の処理
        private void RefreshStageButtons()
        {
            if (StageProgressManager.Instance == null) return;

            int stageUnlocked = StageProgressManager.Instance.SaveData.stageUnlocked;

            for (int i = 0; i < stageButtons.Count; i++)
            {
                if ((stageUnlocked & 1 << i) != 0)
                {
                    // アンロックされている：ボタンを押せるようにする
                    stageButtons[i].interactable = true;
                }
                else
                {
                    // ロックされている：グレーアウトして押せなくする
                    stageButtons[i].interactable = false;
                }
            }
        }

        // 各ボタンの OnClick イベントに登録する関数
        public void SelectStage(string stageJsonName)
        {
            if (GameManager.Instance == null) return;

            // 遊ぶステージをマネージャーに記憶させてからシーン遷移
            GameManager.Instance.StageJsonName = stageJsonName;
            SceneManager.LoadScene("GamePlay");
        }
    }
}
