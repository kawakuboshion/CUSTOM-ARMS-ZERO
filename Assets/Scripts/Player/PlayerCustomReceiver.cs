using Ability;
using Pattern;
using Save;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Player
{
    public class PlayerCustomReceiver : MonoBehaviour
    {
        [SerializeField] private PlayerStatus playerStatus; // 射撃を制御しているコンポーネント
        [SerializeField] private AbilityExecutor abilityExecutor;

        private void Start()
        {
            // ゲーム起動時に保存されたデータを読み込んで自動適用する例
            LoadAndApply();
        }

        // データを適用する核心の処理
        public IEnumerator ApplyCustomize(GameSaveData data)
        {
            if (playerStatus == null) yield return null;

            // 弾の種類を適用
            playerStatus.EquippedBullets = data.EquippedBullets;

            // パターン名からScriptableObjectを探して適用
            // (注: パターンのSOアセットを 'Assets/Resources/Patterns/' 内に配置しておく必要があります)
            for(int i = 0; i < data.PatternAssetNames.Count; i++)
            {
                var handle = Addressables.LoadAssetAsync<BulletPatternBase>("Patterns/" + data.PatternAssetNames[i]);
                yield return handle;
                BulletPatternBase patternSO = handle.Result;
                if (patternSO != null)
                {
                    playerStatus.CurrentPattern.Add(patternSO);
                }
                else
                {
                    Debug.LogError($"パターンアセットが見つかりません: {data.PatternAssetNames[i]}");
                }
            }

            var skillHandle = Addressables.LoadAssetAsync<AbilityData>("Ability/Skill/" + data.EquippedSkillName);
            var ultimateHandle = Addressables.LoadAssetAsync<AbilityData>("Ability/Ultimate/" + data.EquippedUltimateName);
            yield return skillHandle;
            yield return ultimateHandle;
            List<AbilityData> newEquippedAbility = new()
            {
                skillHandle.Result,
                ultimateHandle.Result
            };
            abilityExecutor.SetAbility(newEquippedAbility);
        }

        // セーブファイルから読み込んで適用する
        [ContextMenu("セーブデータから読み込み適用")]
        public void LoadAndApply()
        {
            GameSaveData savedData = SaveManager.Load();
            StartCoroutine(ApplyCustomize(savedData));
        }
    }

}
