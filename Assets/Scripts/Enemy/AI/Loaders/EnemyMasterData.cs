using System;
using System.Collections.Generic;

namespace Enemy
{
    [Serializable]
    public class EnemyMasterRow
    {
        public string EnemyId;
        public string EnemyName; 
        public string SpriteAssetName;
        public float Scale = 1.0f;
        public int MaxHp;
        public int MaxEp;
        public float AttackPower;
        public float MoveSpeed;
        public float RotateSpeed;
        public string AiJsonName;       // AIのJSONファイル名
        public string[] BulletTypeName;  // 弾のタイプ名
        public string[] PatternAssetName; // パターンのSOアセット名
        public string[] EquippedAbilities; // 使用するアビリティの名前
    }

    [Serializable]
    public class EnemyMasterData
    {
        public List<EnemyMasterRow> Sheets;
    }
}
