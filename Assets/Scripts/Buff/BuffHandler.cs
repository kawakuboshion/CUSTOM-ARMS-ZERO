using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

namespace Buff
{
    public class ActiveBuff
    {
        public BuffDefinition definition;
        public float multiplier;
        public float remainingTime;
        public GameObject spawnedVfxInstance; // 生成したVFXのインスタンスを記憶しておく

        public ActiveBuff(BuffDefinition def, float mult, float dur)
        {
            definition = def;
            multiplier = mult;
            remainingTime = dur;
        }
    }

    public class BuffHandler : MonoBehaviour
    {
        [Header("VFXを生成して配置するプレイヤー内の位置（空の子供オブジェクトなど）")]
        [SerializeField] private Transform vfxContainer;

        private List<ActiveBuff> activeBuffs = new List<ActiveBuff>();
        private Dictionary<BuffTargetStatus, float> currentMultipliers = new Dictionary<BuffTargetStatus, float>();

        void Start()
        {
            if (vfxContainer == null) vfxContainer = transform; // 未設定なら自身を親にする

            foreach (BuffTargetStatus status in System.Enum.GetValues(typeof(BuffTargetStatus)))
            {
                currentMultipliers[status] = 1.0f;
            }
        }

        // バフがかかった時の処理
        public void AddBuff(BuffDefinition def, float multiplier, float duration)
        {
            if (def == null) return;

            ActiveBuff existing = activeBuffs.Find(b => b.definition == def);
            if (existing != null)
            {
                // すでにかかっているバフなら時間をリセット（VFXはそのまま維持）
                existing.remainingTime = duration;
                existing.multiplier = multiplier;
            }
            else
            {
                // 新規バフの場合
                ActiveBuff newBuff = new ActiveBuff(def, multiplier, duration);

                // バフ定義データにVFXプレハブがあれば、その場で生成してプレイヤーの子供にする
                if (def.vfxPrefab != null)
                {
                    GameObject vfxObj = Instantiate(def.vfxPrefab, vfxContainer.position, vfxContainer.rotation, vfxContainer);
                    newBuff.spawnedVfxInstance = vfxObj;
                }

                activeBuffs.Add(newBuff);
            }

            Recalculate();
        }

        void Update()
        {
            if (activeBuffs.Count == 0) return;

            bool isChanged = false;
            for (int i = activeBuffs.Count - 1; i >= 0; i--)
            {
                activeBuffs[i].remainingTime -= Time.deltaTime;

                // バフの制限時間が切れたとき
                if (activeBuffs[i].remainingTime <= 0f)
                {
                    // 記憶しておいたこのバフ専用のVFXインスタンスを安全に削除（消去）する
                    if (activeBuffs[i].spawnedVfxInstance != null)
                    {
                        VisualEffect[] vfxComponents = activeBuffs[i].spawnedVfxInstance.GetComponentsInChildren<VisualEffect>();
                        foreach (VisualEffect vfx in vfxComponents)
                        {
                            vfx.Stop();
                        }
                        Destroy(activeBuffs[i].spawnedVfxInstance, 1f);
                    }

                    activeBuffs.RemoveAt(i);
                    isChanged = true;
                }
            }

            if (isChanged) Recalculate();
        }

        private void Recalculate()
        {
            foreach (BuffTargetStatus status in System.Enum.GetValues(typeof(BuffTargetStatus)))
            {
                currentMultipliers[status] = 1.0f;
            }

            foreach (var buff in activeBuffs)
            {
                currentMultipliers[buff.definition.targetStatus] *= buff.multiplier;
            }
        }

        public float GetMultiplier(BuffTargetStatus status)
        {
            return currentMultipliers.ContainsKey(status) ? currentMultipliers[status] : 1.0f;
        }
    }
}
