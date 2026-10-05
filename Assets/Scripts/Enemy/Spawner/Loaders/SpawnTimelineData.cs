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

    [Serializable]
    public class SpawnTimelineData
    {
        public string stageName;
        public List<JsonSpawnEventData> spawnEvents;
    }
}
