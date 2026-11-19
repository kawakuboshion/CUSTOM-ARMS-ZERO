using Common;
using UnityEngine;

namespace Ability
{
    [CreateAssetMenu(fileName = "GravityWell", menuName = "ScriptableObject/Ability/Skill/GravityWell")]
    public class GravityWell : AbilityData
    {
        [Header("重力ウェル設定")]
        [Tooltip("GravityWellFieldをアタッチした重力場プレハブ")]
        [SerializeField] private GameObject gravityFieldPrefab;

        public override void Execute(GameObject user)
        {
            if (gravityFieldPrefab != null)
            {
                GameObject field = Instantiate(gravityFieldPrefab, user.transform.position, Quaternion.identity);
                field.GetComponent<GravityWellField>().Initialize(user, null);
                SoundManager.Instance.PlaySE("GravityWell");
            }
        }
    }
}
