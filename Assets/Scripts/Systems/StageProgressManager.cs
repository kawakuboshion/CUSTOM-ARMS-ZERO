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
        public const int MaxStageCount = 20;
        public bool IsAllStagesCleared => SaveData != null && SaveData.isAllStagesCleared;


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
            LoadGameProgress();
            int nextStage = CurrentPlayingStageNum + 1;

            // 通常ステージクリア時の次ステージ解放
            if (nextStage > SaveData.stageUnlocked && nextStage <= MaxStageCount)
            {
                SaveData.stageUnlocked = nextStage;
                NewlyUnlockedStage = nextStage;
            }
            else
            {
                NewlyUnlockedStage = -1;
            }

            // 最終ステージ（Stage 20）をクリアした場合、全ステージ制覇フラグを保存
            if (CurrentPlayingStageNum >= MaxStageCount)
            {
                SaveData.isAllStagesCleared = true;
            }

            SaveManager.Save(SaveData);
        }

        public bool IsItemUnlocked(int requiredStage)
        {
            // SaveData.unlockedStageCount は「現在挑戦できる最大ステージ番号」（初期値 1）
            int currentUnlockedStage = (SaveData != null) ? SaveData.stageUnlocked : 1;
            return currentUnlockedStage >= requiredStage;
        }
    }
}
