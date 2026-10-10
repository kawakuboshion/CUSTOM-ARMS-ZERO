using System;
using System.Collections.Generic;

namespace Enemy
{
    [Serializable]
    public class JsonSpawnEventData
    {
        public string enemyId;
        public float spawnX;
        public float spawnY;
        public string conditionType;   // "Time" や "Defeat" など
        public float conditionValue;   // Time条件の秒数など
    }

    public struct TimelineProgressInfo
    {
        public string currentConditionText; // 現在の目標（例：「時間経過: 5.0秒」や「敵の全滅」）
        public float currentValue;          // 現在の値（現在の経過時間、または現在の敵の数）
        public float targetValue;           // 目標の値（出現に必要な時間、または目標の敵の数「0」）
        public int completedCount;         // 達成した（出現し終えた）イベント数
        public int remainingCount;         // 残りのイベント数
    }

    [Serializable]
    public class SpawnTimelineData
    {
        public string stageName;
        public List<JsonSpawnEventData> spawnEvents;
    }
}
