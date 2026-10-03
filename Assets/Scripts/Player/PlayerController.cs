using Ability;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private PlayerStatus status;
        [SerializeField] private PlayerShot shooter;
        [SerializeField] private AbilityExecutor abilityExecutor;
        private Rigidbody2D rb;
        private InputAction moveAction;
        private InputAction shotAction;
        private InputAction skillAction;
        private InputAction ultimateAction;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            moveAction = InputSystem.actions.FindAction("Move");
            shotAction = InputSystem.actions.FindAction("Shot");
            skillAction = InputSystem.actions.FindAction("Skill");
            ultimateAction = InputSystem.actions.FindAction("Ultimate");
        }

        void Update()
        {
            Movement();
            Shot();
            UseAbility();
        }

        private void Movement()
        {
            // 入力値の取得
            Vector2 moveInput = moveAction.ReadValue<Vector2>();

            // 入力があるときだけ回転を計算する
            if (moveInput.sqrMagnitude > 0.01f)
            {
                // 入力方向への目標角度を計算（2Dシューティングで上方向を正面とする場合）
                float targetAngle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg - 90f;
                Quaternion targetRotation = Quaternion.Euler(0, 0, targetAngle);

                // スムーズに回転を補間
                float rotateSpeed = status.RotateSpeed * Time.deltaTime;
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotateSpeed);
            }

            // Rigidbody2Dの速度を設定（Time.deltaTimeは掛けない）
            // 物理挙動の速度（linearVelocity）は「1秒間の移動量」としてUnityが内部で時間を計算するため、deltaTimeを掛けると遅くなります。
            rb.linearVelocity = transform.up * status.MoveSpeed;
        }

        private void Shot()
        {
            if (shotAction.IsPressed())
            {
                shooter.Fire();
            }
        }

        private void UseAbility()
        {
            if (skillAction.IsPressed())
            {
                abilityExecutor.TryExecuteAbility((int)AbilityType.Skill);
            }

            if (ultimateAction.IsPressed())
            {
                abilityExecutor.TryExecuteAbility((int)AbilityType.Ultimate);
            }
        }
    }
}
