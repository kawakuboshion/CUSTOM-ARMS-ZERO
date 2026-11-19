using Common;
using UnityEngine;

namespace Ability
{
    [CreateAssetMenu(fileName = "ReflectShield", menuName = "ScriptableObject/Ability/Skill/ReflectShield")]
    public class ReflectShield : AbilityData
    {
        [Header("シールド設定")]
        [Tooltip("ReflectShieldFieldをアタッチしたシールドプレハブ")]
        [SerializeField] private GameObject shieldPrefab;
        [SerializeField] private float duration = 3.0f;

        public override void Execute(GameObject user)
        {
            if (shieldPrefab == null) return;

            SoundManager.Instance.PlaySE("ReflectShield");

            // プレイヤーの子要素としてバリアを生成し、自機の移動に追従させる
            GameObject shieldObj = Instantiate(shieldPrefab, user.transform.position, Quaternion.identity, user.transform);
            if (shieldObj.TryGetComponent<ReflectShieldField>(out var shield))
            {
                shield.Initialize(user, duration);
            }
        }
    }
}
