using Common;
using Pattern;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class PlayerStatus : MonoBehaviour,IStatus
    {
        public ActorType ActorType { get; set; } = ActorType.Player;
        public float MaxHp { get { return maxHp; } set { maxHp = value; } }
        public float CurrentHp { get; set; }
        public float MaxEp { get { return maxEp; } set { maxEp = value; } }
        public float CurrentEp { get; set; }
        public float AttackPower { get { return attackPower; } set { attackPower = value; } }
        public float MoveSpeed { get { return moveSpeed; } set { moveSpeed = value; } }
        public float RotateSpeed { get { return rotateSpeed; } set { rotateSpeed = value; } }
        public float FireRate { get; set; } // 連射速度
        public bool GetIsDied() { return CurrentHp <= 0; }
        public void ApplyDamage(float damage) { CurrentHp -= damage; }
        public List<BulletType> EquippedBullets { get => equippedBullets; set => equippedBullets = value; }
        public List<BulletPatternBase> CurrentPattern { get => currentPattern; set => currentPattern = value; }

        [SerializeField] private float maxHp = 100;
        [SerializeField] private float maxEp = 100;
        [SerializeField] private float attackPower = 100;
        [SerializeField] private float moveSpeed = 100;
        [SerializeField] private float rotateSpeed = 100;
        [SerializeField] private List<BulletType> equippedBullets = new List<BulletType>();
        [SerializeField] private List<BulletPatternBase> currentPattern = new List<BulletPatternBase>();
        public bool CanFire { get; private set; } = true;
        private int currentBulletIndex = 0;
        private int currentPatternIndex = 0;
        private float coolTime = 0f;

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
            if (coolTime <= currentPattern[currentPatternIndex].fireRate)
            {
                coolTime += Time.deltaTime;
            }
            else
            {
                CanFire = true;
            }
        }

        public void StartCoolTime()
        {
            CanFire = false;
            coolTime = 0f;
        }

        public (BulletType, BulletPatternBase) GetCurrentBulletAndPattern()
        {
            if (EquippedBullets.Count == 0 || CurrentPattern.Count == 0)
            {
                Debug.LogWarning("装備されている弾またはパターンがありません。");
                return (default, default);
            }
            BulletType currentBullet = EquippedBullets[currentBulletIndex];
            BulletPatternBase currentPattern = CurrentPattern[currentPatternIndex];
            return (currentBullet, currentPattern);
        }
    }
}
