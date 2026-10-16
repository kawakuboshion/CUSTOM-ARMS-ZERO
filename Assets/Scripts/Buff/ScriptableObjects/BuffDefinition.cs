using UnityEngine;
using Effect;

namespace Buff
{
    public enum BuffTargetStatus
    {
        MoveSpeed,
        FireRate,
        AttackPower,
        Invincible
    }

    [CreateAssetMenu(fileName = "NewBuffDefinition", menuName = "ScriptableObject/Buff Definition")]
    public class BuffDefinition : ScriptableObject
    {
        [Header("バフの基本設定")]
        public string buffName;
        public BuffTargetStatus targetStatus;

        [Header("このバフ専用のVFXプレハブ")]
        [Tooltip("Visual Effectコンポーネントがついたエフェクト用プレハブをセット")]
        public GameObject vfxPrefab;

        [SerializeReference]
        [VfxParameterSelection]
        public IVfxParameter[] parameters;
    }
}