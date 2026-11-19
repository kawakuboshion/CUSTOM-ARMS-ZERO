using System.Collections;
using UnityEngine;
using Common;
using Player;

namespace Ability.ScriptableObjects.Skill
{
    [CreateAssetMenu(fileName = "New Body Attack", menuName = "ScriptableObject/Ability/Skill/Body Attack")]
    public class BodyAttack : AbilityData
    {
        [Header("攻撃パラメータ")]
        public float damageAmount = 10f; // 攻撃力
        public float attackRange = 1f; // 攻撃範囲
        public float attackDuration = 0.5f; // 攻撃の持続時間
        public float speedBoost = 5f; // 突進の速度ブースト量
        public override void Execute(GameObject user)
        {
            user.GetComponent<MonoBehaviour>().StartCoroutine(AttackCoroutine(user));
        }

        private IEnumerator AttackCoroutine(GameObject user)
        {
            GameObject effectInstance = ObjectPool.Instance.Spawn(PoolObjectType.BodyAttack, user.transform.position, user.transform.rotation);
            effectInstance.transform.SetParent(user.transform); // エフェクトをユーザーの子にする

            SoundManager.Instance.PlaySE("BodyAttack");
            if (user.TryGetComponent(out IStatus status))
            {
                if (user.TryGetComponent(out PlayerController controller))
                {
                    controller.AddVelocity = (user.transform.up * speedBoost); // 前方に突進する力を加える
                }
                else if(user.TryGetComponent(out Rigidbody2D rb))
                {
                    rb.linearVelocity = user.transform.up * speedBoost; // Rigidbody2Dを持つ場合は速度を加える
                }

                if (user.TryGetComponent(out Collider2D collider))
                {
                    collider.enabled = false; // 攻撃中は当たり判定を無効化
                }

                float elapsedTime = 0f;
                while (elapsedTime < attackDuration)
                {
                    elapsedTime += Time.deltaTime;
                    // 攻撃範囲内の敵を検出してダメージを与える
                    Collider2D[] hitColliders = Physics2D.OverlapCircleAll(user.transform.position, attackRange);
                    foreach (var hitCollider in hitColliders)
                    {
                        if (hitCollider.TryGetComponent(out IStatus enemyStatus) && enemyStatus != status)
                        {
                            enemyStatus.ApplyDamage(damageAmount + status.AttackPower);
                        }
                    }
                    yield return null;
                }

                if (collider != null)
                {
                    collider.enabled = true; // 攻撃後は当たり判定を有効化
                }

                if(controller != null)
                {
                    controller.AddVelocity = Vector2.zero; // 突進後は速度をリセット
                }
                else if (user.TryGetComponent(out Rigidbody2D rbAfter))
                {
                    rbAfter.linearVelocity = Vector2.zero; // Rigidbody2Dを持つ場合も速度をリセット
                }

                ObjectPool.Instance.ReturnToPool(PoolObjectType.BodyAttack, effectInstance); // エフェクトをプールに返す
            }        
        }
    }
}
