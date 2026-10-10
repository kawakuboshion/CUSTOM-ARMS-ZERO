using System;
using System.Collections.Generic;
using Systems;
using UnityEngine;

namespace Enemy
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("敵の共通ベースプレハブ")]
        [SerializeField] private GameObject enemyBasePrefab;

        [Header("ステージ設定用のJSONファイル")]
        [SerializeField] private TextAsset stageJsonFile;

        private List<SpawnEvent> spawnTimeline = new List<SpawnEvent>();
        private float elapsedTime = 0f;
        
        // UIに進捗を伝えるためのイベント
        public static event Action<TimelineProgressInfo> OnTimelineProgressChanged;

        // 統計用のカウンター
        private TimelineProgressInfo timelineProgressInfo;

        void Start()
        {
            if (stageJsonFile != null)
            {
                spawnTimeline = SpawnerJsonLoader.LoadTimelineFromJson(stageJsonFile.text);
                timelineProgressInfo.remainingCount = spawnTimeline.Count;
                timelineProgressInfo.completedCount = 0;

                NotifyProgress();
            }
            else
            {
                Debug.LogError("ステージのJSONファイルが割り当てられていません。");
            }
            GameManager.Instance.SetEnemySpawner(this);
        }

        private void NotifyProgress()
        {
            // 現在の目標テキストを条件クラスから取得
            if (spawnTimeline.Count > 0)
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

        public int GetSpawnTimeLineCount(){ return spawnTimeline.Count; }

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

                timelineProgressInfo.completedCount++;// 達成数をカウントアップ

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
                controller.SetupFromMaster(spawnEvent.enemyId);
            }
        }

        public void LoadNewStage(TextAsset nextStageJson)
        {
            stageJsonFile = nextStageJson;
            spawnTimeline = SpawnerJsonLoader.LoadTimelineFromJson(stageJsonFile.text);
            elapsedTime = 0f;
        }
    }
}
