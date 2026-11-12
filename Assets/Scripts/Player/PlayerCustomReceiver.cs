using Ability;
using Bullet;
using Pattern;
using Save;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Player
{
    public class PlayerCustomReceiver : MonoBehaviour
    {
        [SerializeField] private PlayerStatus playerStatus; // 射撃を制御しているコンポーネント
        [SerializeField] private AbilityExecutor abilityExecutor;

        // 現在ロードしているアセットのハンドルを保持するリスト
        private List<AsyncOperationHandle> loadedHandles = new List<AsyncOperationHandle>();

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
            playerStatus.EquippedBullets = new();
            for (int i = 0; i < data.EquippedBullets.Count; i++)
            {
                var handle = Addressables.LoadAssetAsync<GameObject>($"Prefab/{data.EquippedBullets[i]}");
                yield return handle;
                if(handle.Result.TryGetComponent<BulletBase>(out var bullet))
                {
                    loadedHandles.Add(handle);
                    playerStatus.EquippedBullets.Add(bullet);
                }
                else
                {
                    Debug.LogError($"弾アセットが見つかりません: {data.EquippedBullets[i]}");
                }
            }

            // パターン名からScriptableObjectを探して適用
            playerStatus.CurrentPattern = new();
            for (int i = 0; i < data.PatternAssetNames.Count; i++)
            {
                var handle = Addressables.LoadAssetAsync<BulletPatternBase>("Patterns/" + data.PatternAssetNames[i]);
                yield return handle;
                BulletPatternBase pattern = handle.Result;
                loadedHandles.Add(handle);
                if (pattern != null)
                {
                    playerStatus.CurrentPattern.Add(pattern);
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
            loadedHandles.Add(skillHandle);
            loadedHandles.Add(ultimateHandle);
            abilityExecutor.SetAbility(newEquippedAbility);

            Debug.Log("Apply");
        }

        // セーブファイルから読み込んで適用する
        [ContextMenu("セーブデータから読み込み適用")]
        public void LoadAndApply()
        {
            GameSaveData savedData = SaveManager.Load();
            StartCoroutine(ApplyCustomize(savedData));
        }

        private void ReleasePreviousAssets()
        {
            foreach (var handle in loadedHandles)
            {
                if (handle.IsValid()) // ハンドルが有効かチェック
                {
                    Addressables.Release(handle);
                }
            }
            loadedHandles.Clear(); // リストを空にする
        }

        private void OnDestroy()
        {
            ReleasePreviousAssets();
        }
    }
}
