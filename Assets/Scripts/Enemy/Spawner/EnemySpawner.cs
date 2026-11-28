using System;
using System.Collections.Generic;
using Systems;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Enemy
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("敵の共通ベースプレハブ")]
        [SerializeField] private GameObject enemyBasePrefab;

        [Header("難易度スケーリング設定（1ステージごとの上昇率）")]
        [Tooltip("0.1f なら1ステージ進むごとに敵のHPが +10% される（Stage 20で 2.9倍）")]
        [SerializeField] private float hpScalePerStage = 0.1f;
        [Tooltip("0.05f なら1ステージ進むごとに敵の攻撃力が +5% される（Stage 20で 1.95倍）")]
        [SerializeField] private float attackScalePerStage = 0.05f;

        private List<SpawnEvent> spawnTimeline = new List<SpawnEvent>();
        private float elapsedTime = 0f;

        // UIに進捗を伝えるためのイベント
        public static event Action<TimelineProgressInfo> OnTimelineProgressChanged;

        // 統計用のカウンター
        private TimelineProgressInfo timelineProgressInfo;

        private AsyncOperationHandle<TextAsset> handle;
        private int currentStageNum = 1;

        private void Awake()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetEnemySpawner(this);
                GameManager.Instance.ChangeState(GameState.Playing);
            }

            // StageProgressManager から現在のステージ番号（1〜20）を取得
            currentStageNum = (StageProgressManager.Instance != null)
                ? StageProgressManager.Instance.CurrentPlayingStageNum
                : 1;

            // ロードするステージJSON名の決定
            // （GameManagerに個別指定があればそれを優先し、なければ "Stage_1"〜"Stage_20" を自動指定）
            string targetJsonName = (GameManager.Instance != null && !string.IsNullOrEmpty(GameManager.Instance.StageJsonName))
                ? GameManager.Instance.StageJsonName
                : $"Stage_{currentStageNum}";

            LoadStage(targetJsonName);
        }

        private void NotifyProgress()
        {
            // 残りウェーブ数も最新値に同期
            timelineProgressInfo.remainingCount = spawnTimeline.Count;

            // 現在の目標テキストを条件クラスから取得
            if (spawnTimeline.Count > 0 && spawnTimeline[0].condition != null)
            {
                string conditionText = spawnTimeline[0].condition.ConditionText;
                timelineProgressInfo.currentConditionText = conditionText;
            }
            else
            {
                timelineProgressInfo.currentConditionText = "ALL WAVES SPAWNED";
            }

            // イベントを発火してUIシーンに届ける
            OnTimelineProgressChanged?.Invoke(timelineProgressInfo);
        }

        public int GetSpawnTimeLineCount() { return spawnTimeline.Count; }

        void Update()
        {
            if (spawnTimeline.Count == 0) return;

            elapsedTime += Time.deltaTime;

            NotifyProgress();

            spawnTimeline[0].condition.UpdateConditon();

            if (spawnTimeline[0].condition.CanSpawn(elapsedTime))
            {
                Spawn(spawnTimeline[0]);
                spawnTimeline.RemoveAt(0);

                timelineProgressInfo.completedCount++; // 達成数をカウントアップ

                // タイムラインが進んだのでUIに最新情報を通知
                NotifyProgress();
            }
        }

        private void Spawn(SpawnEvent spawnEvent)
        {
            if (enemyBasePrefab == null) return;

            GameObject newEnemy = Instantiate(enemyBasePrefab, spawnEvent.spawnPosition, Quaternion.identity);
            if (newEnemy.TryGetComponent(out EnemyController controller))
            {
                // マスターデータから基本ステータスとAIをロード
                controller.SetupFromMaster(spawnEvent.enemyId);

                // ステージ進行度（1〜20）に応じた難易度スケーリングを適用
                ApplyStageDifficultyScaling(controller.Status);
            }
        }

        // ステージ番号に応じて敵のHPや攻撃力を底上げする処理
        private void ApplyStageDifficultyScaling(EnemyStatus status)
        {
            if (status == null || currentStageNum <= 1) return;

            int stageStep = currentStageNum - 1;

            float hpMultiplier = 1.0f + (stageStep * hpScalePerStage);
            status.MaxHp = Mathf.RoundToInt(status.MaxHp * hpMultiplier);

            float attackMultiplier = 1.0f + (stageStep * attackScalePerStage);
            status.AttackPower = Mathf.RoundToInt(status.AttackPower * attackMultiplier);
        }

        public void LoadStage(TextAsset stageJson)
        {
            if (stageJson != null)
            {
                elapsedTime = 0f; // リトライや連続ロード時のために経過時間をリセット
                spawnTimeline = SpawnerJsonLoader.LoadTimelineFromJson(stageJson.text);
                timelineProgressInfo.remainingCount = spawnTimeline.Count;
                timelineProgressInfo.completedCount = 0;

                NotifyProgress();
            }
            else
            {
                Debug.LogError("ステージのJSONファイルが割り当てられていません。");
            }
        }

        public void LoadStage(string stageJsonName)
        {
            ReleasePreviousAssets();
            Addressables.LoadAssetAsync<TextAsset>("Json/Stage/" + stageJsonName).Completed += opHandle =>
            {
                if (opHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    this.handle = opHandle;
                    LoadStage(opHandle.Result);
                }
                else
                {
                    Debug.LogError($"AddressablesからのステージJSONロードに失敗しました: Json/{stageJsonName}");
                }
            };
        }

        private void ReleasePreviousAssets()
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
        }

        private void OnDestroy()
        {
            ReleasePreviousAssets();
        }
    }
}
