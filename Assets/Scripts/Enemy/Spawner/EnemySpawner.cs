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

        private List<SpawnEvent> spawnTimeline = new List<SpawnEvent>();
        private float elapsedTime = 0f;
        
        // UIに進捗を伝えるためのイベント
        public static event Action<TimelineProgressInfo> OnTimelineProgressChanged;

        // 統計用のカウンター
        private TimelineProgressInfo timelineProgressInfo;

        private AsyncOperationHandle handle;

        private void Awake()
        {
            Debug.Log("Set");
            GameManager.Instance.SetEnemySpawner(this);
            GameManager.Instance.ChangeState(GameState.Playing); 
            LoadStage(GameManager.Instance.StageJsonName);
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

        public void LoadStage(TextAsset stageJson)
        {
            if (stageJson != null)
            {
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
            Addressables.LoadAssetAsync<TextAsset>("Json/" + stageJsonName).Completed += handle =>
            {
                this.handle = handle;
                LoadStage(handle.Result);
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
