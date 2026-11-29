using Player;
using System;
using UnityEngine;

namespace Ability
{

    // UIへ送るクールタイム情報のデータ構造体
    public struct AbilityCooldownInfo
    {
        public AbilityType type;     // スキルか必殺技か
        public float remainingTime;  // 残り秒数（0なら使用可能）
        public float maxCooldown;    // 最大クールタイム（秒）
        public float fillRatio;      // ゲージの割合（0.0 = 使用可能, 1.0 = クールタイム開始直後）
        public Sprite icon;          // アビリティのアイコン画像（任意）
    }

    public class AbilityExecutor : MonoBehaviour
    {
        [SerializeField] private AbilityData[] equippedAbilities = new AbilityData[2];
        private float[] cooldownTimers = new float[2];

        // UIにクールタイムの変動を伝える静的イベント
        public static event Action<AbilityCooldownInfo> OnCooldownUpdated;

        private void Start()
        {
            // 開始時に初期状態（使用可能状態）をUIへ通知
            for (int i = 0; i < equippedAbilities.Length; i++)
            {
                NotifyCooldown((AbilityType)i);
            }
        }

        private void Update()
        {
            // ポーズ中（時間停止中）はクールタイムを進めない
            if (TimeSlowManager.IsPaused) return;

            for (int i = 0; i < cooldownTimers.Length; i++)
            {
                if (cooldownTimers[i] > 0f)
                {
                    // タイムスロー中は正常に進み、ポーズ中だけは上のガードで完全に止まる
                    cooldownTimers[i] = Mathf.Max(0f, cooldownTimers[i] - Time.unscaledDeltaTime);
                    NotifyCooldown((AbilityType)i);
                }
            }
        }

        public void TryExecuteAbility(int index)
        {
            if (index < 0 || index >= equippedAbilities.Length) return;
            AbilityData ability = equippedAbilities[index];
            if (ability == null) return;

            // クールタイム中なら発動しない
            if (cooldownTimers[index] > 0f) return;

            // アビリティを実行し、クールタイムを開始
            ability.Execute(gameObject);
            cooldownTimers[index] = ability.cooldownTime;

            NotifyCooldown((AbilityType)index);
        }

        // 装備変更時（カスタマイズ適用時など）に外部から呼ばれるメソッド
        public void SetAbility(AbilityType type, AbilityData data)
        {
            int index = (int)type;
            equippedAbilities[index] = data;
            cooldownTimers[index] = 0f;
            NotifyCooldown(type);
        }

        private void NotifyCooldown(AbilityType type)
        {
            int index = (int)type;
            AbilityData data = equippedAbilities[index];

            float maxCd = (data != null && data.cooldownTime > 0f) ? data.cooldownTime : 1f;
            float remain = cooldownTimers[index];

            AbilityCooldownInfo info = new AbilityCooldownInfo
            {
                type = type,
                remainingTime = remain,
                maxCooldown = maxCd,
                fillRatio = Mathf.Clamp01(remain / maxCd),
                icon = data != null ? data.icon : null
            };

            OnCooldownUpdated?.Invoke(info);
        }
    }
}
