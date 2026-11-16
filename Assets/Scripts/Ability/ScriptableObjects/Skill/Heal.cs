using Player;
using Common;
using UnityEngine;

namespace Ability
{
    [CreateAssetMenu(fileName = "Heal", menuName = "ScriptableObject/Ability/Skill/Heal")]
    public class Heal : AbilityData
    {
        [Header("回復設定")]
        [SerializeField] private int healAmount = 30;

        public override void Execute(GameObject user)
        {
            GameObject effectInstance = ObjectPool.Instance.Spawn(PoolObjectType.Heal, user.transform.position, Quaternion.identity);

            SoundManager.Instance.PlaySE("Heal");
            if (user.TryGetComponent<IStatus>(out var status))
            {
                // HPを回復
                status.CurrentHp = Mathf.Min(status.CurrentHp + healAmount, status.MaxHp);
            }
        }
    }
}
