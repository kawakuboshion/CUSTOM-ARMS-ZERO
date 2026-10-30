using System.Collections.Generic;
using Systems;
using UnityEngine;

namespace Enemy
{
    public static class SpawnerJsonLoader
    {
        // JSONテキストを読み込んで、ゲームが理解できる ExtendedSpawnEvent のリストに変換する
        public static List<SpawnEvent> LoadTimelineFromJson(string jsonText)
        {
            List<SpawnEvent> runtimeTimeline = new List<SpawnEvent>();

            // 1. JSONをパース
            SpawnTimelineData data = JsonUtility.FromJson<SpawnTimelineData>(jsonText);
            if (data == null || data.spawnEvents == null) return runtimeTimeline;

            if(StageProgressManager.Instance != null)
            {
                StageProgressManager.Instance.CurrentPlayingStageNum = data.stageId;
            }

            Debug.Log($"ステージタイムラインをロード中: {data.stageId}");

            // 2. JSON専用データをゲーム用データ（ExtendedSpawnEvent）に変換
            foreach (var jsonData in data.spawnEvents)
            {
                // 座標の復元
                Vector2 position = new Vector2(jsonData.spawnX, jsonData.spawnY);

                // 文字列から対応する出現条件インスタンスを生成
                SpawnCondition condition = CreateConditionInstance(jsonData.conditionType, jsonData.conditionValue);

                if (condition != null)
                {
                    SpawnEvent newEvent = new SpawnEvent
                    {
                        enemyId = jsonData.enemyId,
                        spawnPosition = position,
                        condition = condition
                    };
                    runtimeTimeline.Add(newEvent);
                }
            }

            return runtimeTimeline;
        }

        // 文字列から対応する条件クラスのインスタンスを作るヘルパー
        private static SpawnCondition CreateConditionInstance(string type, float value)
        {
            return type switch
            {
                "Time" => new SpawnTimeCondition(value),
                "Defeat" => new SpawnDefeatCondition(),
                "Score" => new SpawnScoreCondition((int)value),
                _ => null
            };
        }
    }
}
