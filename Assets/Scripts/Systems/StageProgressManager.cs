using Save;
using UnityEngine;

namespace Systems
{
    public class StageProgressManager : MonoBehaviour
    {
        public static StageProgressManager Instance { get; private set; }

        public int CurrentPlayingStageNum { get; set; } = 1; // 現在プレイ中のステージ番号
        public GameSaveData SaveData { get; private set; }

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

        // ステージをクリアしたときに GameManager などから呼び出される関数
        public void ClearCurrentStage()
        {
            // もしプレイしていたステージが、アンロックされている最大ステージと同じなら、次のステージをアンロック
            if ((SaveData.stageUnlocked & 1 << CurrentPlayingStageNum - 1) == 0)
            {
                SaveData.stageUnlocked |= 1 << CurrentPlayingStageNum - 1;
                SaveManager.Save(SaveData); // 即座にセーブ
                Debug.Log($"ステージ {CurrentPlayingStageNum} クリア！ 次のステージをアンロックしました。");
            }
        }
    }
}
