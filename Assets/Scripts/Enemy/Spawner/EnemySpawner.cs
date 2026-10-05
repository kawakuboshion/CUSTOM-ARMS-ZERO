using System.Collections.Generic;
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

        void Start()
        {
            if (stageJsonFile != null)
            {
                spawnTimeline = SpawnerJsonLoader.LoadTimelineFromJson(stageJsonFile.text);
            }
            else
            {
                Debug.LogError("ステージのJSONファイルが割り当てられていません。");
            }
        }

        void Update()
        {
            if (spawnTimeline.Count == 0) return;

            elapsedTime += Time.deltaTime;

            if (spawnTimeline[0].condition.CanSpawn(elapsedTime))
            {
                Spawn(spawnTimeline[0]);

                spawnTimeline.RemoveAt(0);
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
