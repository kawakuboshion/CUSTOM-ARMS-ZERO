using Ability;
using Common;
using System;
using System.Collections.Generic;

namespace Save
{
    [Serializable]
    public class GameSaveData
    {
        // 1. ステージ進捗データ
        public int stageUnlocked = 1; //アンロックされているステージ(ビットフラグとして使用、初期値はステージ1のみ）
        public bool isAllStagesCleared = false;

        // 2. プレイヤーのカスタマイズデータ（以前のものを統合）
        public List<BulletType> EquippedBullets;       // 選択中の弾の種類（Enum）
        public List<string> PatternAssetNames;     // 選択中のパターンの名前（アセット名）
        public string EquippedSkillName;
        public string EquippedUltimateName;
    }
}
