using Common;
using System.IO;
using UnityEngine;

namespace Save
{
    public static class SaveManager
    {
        private static string SavePath => Path.Combine(Application.persistentDataPath, "stg_player_save.json");

        // データを保存する
        public static void Save(GameSaveData data)
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
            Debug.Log($"ゲームデータを保存しました: {SavePath}");
        }

        // データを読み込む
        public static GameSaveData Load()
        {
            if (!File.Exists(SavePath))
            {
                Debug.Log("セーブファイルがありません。新規作成します。");
                GameSaveData newData = new()
                {
                    stageUnlocked = 1,
                    EquippedBullets = new(){ BulletType.Normal },
                    PatternAssetNames = new(){ "1WayPattern" },
                    EquippedSkillName = "Body Attack",
                    EquippedUltimateName = "Energy Burst"
                };
                Save(newData); // 初期データを作成しておく
                return newData;
            }

            string json = File.ReadAllText(SavePath);
            return JsonUtility.FromJson<GameSaveData>(json);
        }
    }
}
