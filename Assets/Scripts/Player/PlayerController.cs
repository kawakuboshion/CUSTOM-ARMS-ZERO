using Ability;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Common;

namespace Player
{
    public class PlayerController : MonoBehaviour, ICircleBoundary
    {
        [SerializeField] private PlayerStatus status;
        [SerializeField] private AbilityExecutor abilityExecutor;
        [SerializeField] private PlayerShot shot;
        private Rigidbody2D rb;
        private InputAction moveAction;
        private InputAction shotAction;
        private InputAction skillAction;
        private InputAction ultimateAction;

        public Vector3 AddVelocity { get; set; } = Vector3.zero;

        // Updateで取得した入力を保持する変数を用意
        private Vector2 moveInput;

        [Header("円形マップ制限の設定")]
        [SerializeField] private float mapRadius = 40f; // 中心(0,0)からの飛行限界半径

        // 外部のUI（警告エフェクト）に進行状況（0.0〜1.0）を伝えるためのイベント
        // 1.0 に近づくほどマップの限界の壁に近づいていることを意味する
        public static event Action<float> OnBorderProximityChanged;


        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            moveAction = InputSystem.actions.FindAction("Move");
            shotAction = InputSystem.actions.FindAction("Shot");
            skillAction = InputSystem.actions.FindAction("Skill");
            ultimateAction = InputSystem.actions.FindAction("Ultimate");

            // ガタツキを物理的に補間する設定をコード側からも念のため適用
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }

        // 毎フレームの入力受付と射撃はUpdateで行う
        void Update()
        {
            // ポーズ中（または時間停止中）は一切の入力・射撃を受け付けない
            if (TimeSlowManager.IsPaused || Time.timeScale <= 0f) return;

            // 入力の取得だけをUpdateで行う（入力の取りこぼしを防ぐため）
            moveInput = moveAction.ReadValue<Vector2>();

            Shot();
            Skill();
            Ultimate();
        }

        void FixedUpdate()
        {
            // ポーズ中は物理移動や境界制限をスキップ
            if (TimeSlowManager.IsPaused || Time.timeScale <= 0f) return;

            Movement();
            ApplyCircleBoundary();
        }

        private void Movement()
        {
            // 現在の時間倍率の逆数を計算（timeScaleが 0.25 なら 4.0倍 になる。0除算防止のガード付き）
            float timeCompensation = (Time.timeScale > 0.001f) ? (1f / Time.timeScale) : 1f;

            if (moveInput.sqrMagnitude > 0.01f)
            {
                float targetAngle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg - 90f;
                Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);

                // 旋回はスローの影響を受けない unscaledDeltaTime を使用
                float rotateSpeed = status.RotateSpeed * Time.unscaledDeltaTime;
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed);
            }

            // 速度に時間補正（timeCompensation）を掛けて、スロー中も通常速度で移動させる
            rb.linearVelocity = transform.up * (status.MoveSpeed * timeCompensation);
        }

        private void Shot()
        {
            if (shotAction.IsPressed())
            {
                shot.Fire();
            }
        }

        private void Skill()
        {
            if (skillAction.WasPressedThisFrame())
            {
                abilityExecutor.TryExecuteAbility((int)AbilityType.Skill);
            }
        }

        private void Ultimate()
        {
            if (ultimateAction.WasPressedThisFrame())
            {
                abilityExecutor.TryExecuteAbility((int)AbilityType.Ultimate);
            }
        }
        private void ApplyCircleBoundary()
        {
            Vector2 centerToPlayer = transform.position;
            float currentDistance = centerToPlayer.magnitude;

            // 限界接近の度合いを計算（例：半径の75%を超えたら警告カウントを開始）
            float warningStartThreshold = 0.75f;
            float proximityRatio = currentDistance / mapRadius;

            if (proximityRatio > warningStartThreshold)
            {
                // 75%〜100%の間を、0.0〜1.0 の値に変換してイベント送信
                float alertIntensity = (proximityRatio - warningStartThreshold) / (1f - warningStartThreshold);
                OnBorderProximityChanged?.Invoke(alertIntensity);
            }
            else
            {
                OnBorderProximityChanged?.Invoke(0f); // 安全圏内なら警告なし
            }

            // 限界半径を超えていたら強制クランプ
            if (currentDistance > mapRadius)
            {
                Vector2 clampedPosition = centerToPlayer.normalized * mapRadius;
                transform.position = new Vector3(clampedPosition.x, clampedPosition.y, transform.position.z);
            }
        }
    }
}
