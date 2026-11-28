using Save;
using UnityEngine;

namespace Systems
{
    public class StageProgressManager : MonoBehaviour
    {
        public static StageProgressManager Instance { get; private set; }

        public int CurrentPlayingStageNum { get; set; } = 1; // 現在プレイ中のステージ番号
        public GameSaveData SaveData { get; private set; }
        public int LastResultScore { get; set; } = 0;       // リザルト画面へ渡す最終スコア
        public bool IsLastStageCleared { get; set; } = false; // クリアかゲームオーバーかの判定用
        public int NewlyUnlockedStage { get; private set; } = -1;


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadGameProgress(); // 起動時にセーブデータをロード
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void LoadGameProgress()
        {
            SaveData = SaveManager.Load();
        }

        public void ClearCurrentStage()
        {
            int previousUnlocked = SaveData.stageUnlocked;

            // 現在のステージをクリアしたことで、次のステージ（CurrentPlayingStageNum + 1）が解放される判定
            int nextStage = CurrentPlayingStageNum + 1;
            if (nextStage > SaveData.stageUnlocked && nextStage <= 20)
            {
                SaveData.stageUnlocked = nextStage;
                NewlyUnlockedStage = nextStage; // 新規アンロック発生！
                SaveManager.Save(SaveData);
            }
            else
            {
                NewlyUnlockedStage = -1; // すでにクリア済みのステージだった場合は通知しない
            }
        }

        public bool IsItemUnlocked(int requiredStage)
        {
            // SaveData.unlockedStageCount は「現在挑戦できる最大ステージ番号」（初期値 1）
            int currentUnlockedStage = (SaveData != null) ? SaveData.stageUnlocked : 1;
            return currentUnlockedStage >= requiredStage;
        }
    }
}
