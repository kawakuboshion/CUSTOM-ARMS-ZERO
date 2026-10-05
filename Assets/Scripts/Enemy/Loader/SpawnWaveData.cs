using System;
using UnityEngine;
using System.Collections.Generic;

namespace Enemy
{
    [Serializable]
    public class SpawnEvent
    {
        [Header("出現させる敵のマスターID")]
        public string enemyId;

        [Header("出現させる座標")]
        public Vector2 spawnPosition;

        public SpawnCondition condition;
    }



    [Serializable]
    public class SpawnWaveData
    {
        [Header("ウェーブ内の出現スケジュールリスト")]
        public List<SpawnEvent> spawnEvents;
    }
}
