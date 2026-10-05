using Common;
using Enemy.AI;
using Pattern;
using Systems;
using System;
using UnityEngine;

namespace Enemy
{
    [RequireComponent(typeof(EnemyStatus))]
    public class EnemyController : MonoBehaviour
    {
        // ランタイムで保持する動的なステータス
        public EnemyStatus Status { get; private set; }
        private EnemyStateBase currentState;

        private void Awake()
        {
            Status = GetComponent<EnemyStatus>();
        }

        public void SetupFromMaster(string enemyId)
        {
            if (EnemyMasterManager.Instance == null)
            {
                Debug.LogError("EnemyMasterManager がシーン内に存在しないか、初期化が間に合っていません！");
                return;
            }

            EnemyMasterRow master = EnemyMasterManager.Instance.GetEnemyData(enemyId);

            if (master == null)
            {
                Debug.LogError($"敵ID: [{enemyId}] はマスターデータに登録されていません。");
                return;
            }

            // 1. 基本ステータスの適用
            Status.EnemyId = master.EnemyId;
            Status.EnemyName = master.EnemyName;
            Status.MaxHp = master.MaxHp;
            Status.AttackPower = master.AttackPower;
            Status.MoveSpeed = master.MoveSpeed;
            Status.RotateSpeed = master.RotateSpeed;

            // 2. 弾とパターンのScriptableObjectをResourcesから動的ロード
            Debug.Log(master.BulletTypeName[0]);
            for (int i = 0; i < master.BulletTypeName.Length; i++)
            {
                Status.EquippedBullets.Add(Enum.Parse<BulletType>(master.BulletTypeName[i]));
            }

            for(int i = 0; i < master.PatternAssetName.Length; i++)
            {
                Status.CurrentPattern.Add(Resources.Load<BulletPatternBase>($"Patterns/{master.PatternAssetName[i]}"));
            }

            // 3. AIのJSONファイルをResourcesから読み込んで組み立て
            TextAsset aiJson = Resources.Load<TextAsset>($"Json/{master.AiJsonName}");
            if (aiJson != null)
            {
                AILoader.BuildAIFromJson(this, aiJson.text, out var startState);
                if (startState != null) TransitionTo(startState);
            }
        }

        private void Update() => currentState?.Update();

        public void TransitionTo(EnemyStateBase newState)
        {
            currentState?.Exit();
            currentState = newState;
            currentState?.Enter();
        }

        public void FireWeapon()
        {
            var (enemyBullet, enemyPattern) = Status.GetCurrentBulletAndPattern();
            if (enemyPattern != null)
            {
                enemyPattern.Fire(enemyBullet, HitTarget.Player, transform.position, transform.rotation);
            }
        }
    }
}
