using System;
using System.Collections.Generic;

namespace Enemy.AI
{
    [Serializable]
    public class JsonStateData
    {
        public string stateType; // "Move", "Attack" など
    }

    [Serializable]
    public class JsonTransitionData
    {
        public string fromState;      // 遷移元のステート名
        public string conditionType;  // "Time", "HP" など
        public float conditionValue;  // 時間(秒)やHPの割合(0.3など)
        public string toState;        // 遷移先のステート名
    }

    [Serializable]
    public class EnemyAIData
    {
        public string enemyAIEngineName;
        public string initialState;
        public List<JsonStateData> states;
        public List<JsonTransitionData> transitions;
    }
}
