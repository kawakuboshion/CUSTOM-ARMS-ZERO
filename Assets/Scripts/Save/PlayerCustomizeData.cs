using Common;
using System.Collections.Generic;

[System.Serializable]
public class PlayerCustomizeData
{
    public int SaveId;                 // セーブデータのID（将来的に複数セーブに対応する場合に使用）
    public string SaveName;               // セーブデータの名前（ユーザーが設定可能にする）
    public List<BulletType> EquippedBullets;       // 選択中の弾の種類（Enum）
    public List<string> PatternAssetNames;     // 選択中のパターンの名前（アセット名、またはJSONファイル名）
}
