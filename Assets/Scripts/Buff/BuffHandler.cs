using Effect;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX; // VisualEffectの操作に必要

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

                    //必要に応じてVFX内のプロパティを上書き設定
                    VisualEffect vfx = vfxObj.GetComponent<VisualEffect>();
                    ApplyVfxParameters(vfx, def);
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
                        // 即座に消すとパーティクルが不自然にブツ切りになる場合は、
                        // vfx.Stop() を呼んでから数秒後にDestroyする形に拡張も可能です
                        Destroy(activeBuffs[i].spawnedVfxInstance);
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

        /// <summary>
        /// BuffDefinition 内のパラメーターを実際の VisualEffect に反映する
        /// </summary>
        public void ApplyVfxParameters(VisualEffect vfx, BuffDefinition buffDefinition)
        {
            if (vfx == null || buffDefinition == null || buffDefinition.parameters == null) return;

            foreach (IVfxParameter param in buffDefinition.parameters)
            {
                if (param == null) continue;

                // 1. リフレクションを使って、現在のクラス（VfxParameter<T>）の情報を取得
                var paramType = param.GetType();

                // 2. フィールド「parameterName」と「value」の値を取得
                var nameField = paramType.GetField("parameterName");
                var valueField = paramType.GetField("value");

                if (nameField == null || valueField == null) continue;

                string pName = (string)nameField.GetValue(param);
                object pValue = valueField.GetValue(param);

                if (string.IsNullOrEmpty(pName) || pValue == null) continue;

                // 3. 値の実際の型（T）に応じて、VFXの適切なSetメソッドを呼び出す
                System.Type valueType = pValue.GetType();

                if (valueType == typeof(float))
                {
                    vfx.SetFloat(pName, (float)pValue);
                }
                else if (valueType == typeof(int))
                {
                    vfx.SetInt(pName, (int)pValue);
                }
                else if (valueType == typeof(bool))
                {
                    vfx.SetBool(pName, (bool)pValue);
                }
                else if (valueType == typeof(Vector3))
                {
                    vfx.SetVector3(pName, (Vector3)pValue);
                }
                else if (valueType == typeof(Color))
                {
                    vfx.SetVector4(pName, (Color)pValue); // VFX GraphのColor属性に対応
                }
                else if (valueType == typeof(Texture) || valueType.IsSubclassOf(typeof(Texture)))
                {
                    vfx.SetTexture(pName, (Texture)pValue);
                }
                else
                {
                    Debug.LogWarning($"[VfxPropertyBinder] サポートされていない型です: {valueType.Name}");
                }
            }
        }
    }
}
