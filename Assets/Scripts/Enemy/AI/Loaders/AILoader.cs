using System.Collections.Generic;
using UnityEditor.Overlays;
using UnityEngine;

namespace Enemy.AI
{
    public static class AILoader
    {
        public static EnemyStateBase BuildAIFromJson(EnemyController enemy, string jsonText, out EnemyStateBase initialState)
        {
            initialState = null;

            // 1. JSON文字列をオブジェクトにデシリアライズ
            EnemyAIData aiData = JsonUtility.FromJson<EnemyAIData>(jsonText);
            if (aiData == null) return null;

            // 文字列（ステート名）から、生成した実際のステートオブジェクトを取り出すための辞書
            Dictionary<string, EnemyStateBase> stateMap = new Dictionary<string, EnemyStateBase>();

            // 2. すべてのステート（ノード）を生成
            foreach (var sData in aiData.states)
            {
                EnemyStateBase stateInstance = CreateStateInstance(sData, sData.stateType, enemy);
                if (stateInstance != null)
                {
                    stateMap[sData.stateType] = stateInstance;
                }
            }

            // 3. すべての遷移条件（エッジ）を生成してステートに結合
            foreach (var tData in aiData.transitions)
            {
                if (!stateMap.ContainsKey(tData.fromState) || !stateMap.ContainsKey(tData.toState)) continue;

                EnemyStateBase fromState = stateMap[tData.fromState];
                EnemyStateBase toState = stateMap[tData.toState];

                // 条件インスタンスの生成
                AICondition condition = CreateConditionInstance(tData.conditionType, enemy, tData.conditionValue);

                if (condition != null)
                {
                    // 前のステップで作った AddTransition を呼び出してルールを結合！
                    fromState.AddTransition(condition, toState);
                }
            }

            // 4. 初期ステートの決定
            if (stateMap.ContainsKey(aiData.initialState))
            {
                initialState = stateMap[aiData.initialState];
            }

            return initialState;
        }

        // 文字列から対応するステートクラスのインスタンスを作るヘルパー
        private static EnemyStateBase CreateStateInstance(JsonStateData stateData, string type, EnemyController enemy)
        {
            return type switch
            {
                "Move" => new MoveState(enemy),
                "WaveMove" => new WaveMoveState(enemy),
                "Chase" => new ChaseState(enemy),
                "Attack" => new AttackState(enemy),
                "TargetedAttack" => new TargetedAttackState(enemy),
                "Ability" => new AbilityState(enemy, stateData.abilityIndex, stateData.chargeTime),
                // 将来新しいステート（例: "Evade"）が増えたらここに1行足すだけ
                _ => null
            };
        }

        // 文字列から対応する条件クラスのインスタンスを作るヘルパー
        private static AICondition CreateConditionInstance(string type, EnemyController enemy, float value)
        {
            return type switch
            {
                "Time" => new TimeCondition(enemy, value),
                "HP" => new HpCondition(enemy, value),
                _ => null
            };
        }
    }
}
