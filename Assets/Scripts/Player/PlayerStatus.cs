using Buff;
using Common;
using Bullet;
using Pattern;
using System;
using System.Collections.Generic;
using Systems;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerStatus : MonoBehaviour,IStatus
    {
        public ActorType ActorType { get; set; } = ActorType.Player;
        public float MaxHp { get { return maxHp; } set { OnHpChanged?.Invoke(currentHp,value); maxHp = value; } }
        public float CurrentHp { get { return currentHp; } set { OnHpChanged?.Invoke(value, MaxHp); currentHp = value; } }
        public float MaxEp { get { return maxEp; } set { maxEp = value; } }
        public float CurrentEp { get; set; }
        public float AttackPower { get { return attackPower; } set { attackPower = value; } }
        public float MoveSpeed { get { return moveSpeed * buffHandler.GetMultiplier(BuffTargetStatus.MoveSpeed); } set { moveSpeed = value; } }
        public float RotateSpeed { get { return rotateSpeed * buffHandler.GetMultiplier(BuffTargetStatus.MoveSpeed); } set { rotateSpeed = value; } }
        public bool GetIsDied() { return CurrentHp <= 0; }
        public void ApplyDamage(float damage) { CurrentHp -= damage; }
        public List<BulletBase> EquippedBullets { get => equippedBullets; set => equippedBullets = value; }
        public List<BulletPatternBase> CurrentPattern { get => currentPattern; set => currentPattern = value; }

        [SerializeField] private float maxHp = 100;
        [SerializeField] private float currentHp = 100;
        [SerializeField] private float maxEp = 100;
        [SerializeField] private float attackPower = 100;
        [SerializeField] private float moveSpeed = 100;
        [SerializeField] private float rotateSpeed = 100;
        [SerializeField] private List<BulletBase> equippedBullets = new List<BulletBase>();
        [SerializeField] private List<BulletPatternBase> currentPattern = new List<BulletPatternBase>();
        [SerializeField] private BuffHandler buffHandler;
        public bool CanFire { get; private set; } = true;
        private int currentBulletIndex = 0;
        private int currentPatternIndex = 0;
        private float coolTime = 0f;

        // HPが変更されたことを外部に通知するイベント（現在のHP, 最大HP を一緒に送る）
        public static event Action<float, float> OnHpChanged;

        [Header("死亡時の演出設定")]
        [SerializeField] private GameObject explosionPrefab; // 爆発エフェクトのプレハブ
        [SerializeField] private string explosionSeKey = "Explosion"; // SoundManagerに登録したSE名

        private void Start()
        {
            CurrentHp = MaxHp;
        }

        private void Update()
        {
            if(CurrentPattern.Count == 0)
            {
                Debug.LogWarning("パターンが設定されていません。");
                return;
            }
            if (coolTime <= currentPattern[currentPatternIndex].fireRate * buffHandler.GetMultiplier(BuffTargetStatus.FireRate))
            {
                coolTime += Time.deltaTime;
            }
            else
            {
                CanFire = true;
            }
            CurrentEp = Mathf.Min(CurrentEp + Time.deltaTime * 5f, MaxEp); // EPの自然回復
        }

        private void LateUpdate()
        {
            if (GetIsDied())
            {
                Debug.Log("プレイヤーが死亡しました。");

                // 爆発エフェクトの生成
                if (explosionPrefab != null)
                {
                    Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                }

                // 効果音（SE）の再生
                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.PlaySE(explosionSeKey);
                }

                GameManager.Instance.ChangeState(GameState.GameOver);

                // プレイヤーオブジェクトを非アクティブ化
                gameObject.SetActive(false);
            }
        }

        public void StartCoolTime()
        {
            CanFire = false;
            coolTime = 0f;
        }

        public (BulletBase, BulletPatternBase) GetCurrentBulletAndPattern()
        {
            if (EquippedBullets.Count == 0 || CurrentPattern.Count == 0)
            {
                Debug.LogWarning("装備されている弾またはパターンがありません。");
                return (default, default);
            }
            BulletBase currentBullet = EquippedBullets[currentBulletIndex];
            BulletPatternBase currentPattern = CurrentPattern[currentPatternIndex];
            return (currentBullet, currentPattern);
        }
    }
}
