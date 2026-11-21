using System;
using System.Collections.Generic;
using UnityEngine;

namespace Enemy.AI
{
    [Serializable]
    public class JsonStateData
    {
        [Tooltip("ステートの種類（Move, WaveMove, Attack, TargetedAttack, Ability など）")]
        public string stateType;

        [Header("AbilityState 固有パラメータ（JSONに記述がない場合はデフォルト値が使われます）")]
        public int abilityIndex = 0;      // 装備アビリティリストの何番を使うか
        public float chargeTime = 0.5f;   // 発動前の溜め時間（秒）
    }

    [Serializable]
    public class EnemyAIData
    {
        public string enemyAIEngineName;
        public string initialState;
        public List<JsonStateData> states;
        public List<JsonTransitionData> transitions;
    }

    [Serializable]
    public class JsonTransitionData
    {
        public string fromState;      // 遷移元のステート名
        public string conditionType;  // "Time", "HP" など
        public float conditionValue;  // 時間(秒)やHPの割合(0.3など)
        public string toState;        // 遷移先のステート名
    }
}
