using Enemy;
using System.Collections.Generic;
using UnityEngine;

namespace Systems
{
    public class EnemyMasterManager : MonoBehaviour
    {
        public static EnemyMasterManager Instance { get; private set; }

        [SerializeField] private TextAsset masterJsonFile; // インスペクターで enemy_master.json をセット

        // IDをキーにして敵データを爆速で検索できる辞書
        private Dictionary<string, EnemyMasterRow> enemyMasterDict = new Dictionary<string, EnemyMasterRow>();

        private void Awake()
        {
            if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
            else { Destroy(gameObject); return; }

            LoadMasterData();
        }

        private void LoadMasterData()
        {
            if (masterJsonFile == null) return;

            EnemyMasterData data = JsonUtility.FromJson<EnemyMasterData>(masterJsonFile.text);
            foreach (var row in data.Sheets)
            {
                enemyMasterDict[row.EnemyId] = row;
            }
            Debug.Log($"敵マスターデータをロードしました。総数: {enemyMasterDict.Count}件");
        }

        // 外部から敵のデータを取得するための関数
        public EnemyMasterRow GetEnemyData(string enemyId)
        {
            if (enemyMasterDict.TryGetValue(enemyId, out var row))
            {
                return row;
            }
            Debug.LogError($"指定された敵IDが見つかりません: {enemyId}");
            return null;
        }
    }
}
