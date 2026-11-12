using Common;
using Enemy.AI;
using Pattern;
using Systems;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Bullet;

namespace Enemy
{
    [RequireComponent(typeof(EnemyStatus))]
    public class EnemyController : MonoBehaviour, ICircleBoundary
    {
        public EnemyStatus Status { get; private set; }
        private EnemyStateBase currentState;
        private List<AsyncOperationHandle> loadedHandles = new List<AsyncOperationHandle>();

        private void Awake() => Status = GetComponent<EnemyStatus>();

        private void Update()
        {
            currentState?.Update();

            // 毎フレームのAI移動の直後に、敵の座標も円形制限する
            ICircleBoundary circleBoundary = this;
            circleBoundary.ApplyCircleBoundary();
        }

        public void SetupFromMaster(string enemyId)
        {
            if (EnemyMasterManager.Instance == null)
            {
                Debug.LogError("EnemyMasterManager がシーン内に存在しないか、初期化が間に合っていません！");
                return;
            }

            EnemyMasterRow master = EnemyMasterManager.Instance.GetEnemyData(enemyId);

            if (master == null)
            {
                Debug.LogError($"敵ID: [{enemyId}] はマスターデータに登録されていません。");
                return;
            }

            // 基本ステータスの適用
            Status.EnemyId = master.EnemyId;
            Status.EnemyName = master.EnemyName;
            Status.MaxHp = master.MaxHp;
            Status.AttackPower = master.AttackPower;
            Status.MoveSpeed = master.MoveSpeed;
            Status.RotateSpeed = master.RotateSpeed;

            // 弾のタイプ（Enum）の解析
            Status.EquippedBullets.Clear();
            LoadBulletsSequentially(master.BulletTypeName, 0, () =>
            {
                // 弾のロードが「すべて完了した後」にパターンのロードを開始
                Status.CurrentPattern.Clear();
                LoadPatternsSequentially(master.PatternAssetName, 0, () =>
                {
                    // パターンのロードが「すべて完了した後」にAIのJSONをロード
                    LoadAIJson(master.AiJsonName);
                });
            });
        }

        private void LoadBulletsSequentially(string[] assetNames, int index, Action onComplete)
        {
            if (assetNames == null || index >= assetNames.Length)
            {
                onComplete?.Invoke();
                return;
            }

            string address = $"Prefab/{assetNames[index]}";
            // GameObject（プレハブ）としてロードする
            Addressables.LoadAssetAsync<GameObject>(address).Completed += handle =>
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    // ロードしたプレハブから BulletBase コンポーネントを取り出してリストに追加
                    if (handle.Result.TryGetComponent<BulletBase>(out var bulletComponent))
                    {
                        Status.EquippedBullets.Add(bulletComponent);
                        loadedHandles.Add(handle); // 成功したハンドルを保持しておく
                    }
                    else
                    {
                        Debug.LogError($"プレハブ [{address}] に BulletBase がアタッチされていません！");
                    }
                }
                else
                {
                    Debug.LogError($"弾プレハブのロードに失敗しました: {address}");
                }

                LoadBulletsSequentially(assetNames, index + 1, onComplete);
            };
        }

        // パターンアセットを順番に非同期ロードする再帰ヘルパー関数
        private void LoadPatternsSequentially(string[] assetNames, int index, Action onComplete)
        {
            // すべてのロードが終わったら、完了コールバックを実行
            if (assetNames == null || index >= assetNames.Length)
            {
                onComplete?.Invoke();
                return;
            }

            string address = $"Patterns/{assetNames[index]}";
            Addressables.LoadAssetAsync<BulletPatternBase>(address).Completed += handle =>
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    Status.CurrentPattern.Add(handle.Result);
                    loadedHandles.Add(handle); // 成功したハンドルを保持しておく
                    // 次のアセットのロードへ進む
                    LoadPatternsSequentially(assetNames, index + 1, onComplete);
                }
                else
                {
                    Debug.LogError($"パターンアセットのロードに失敗しました: {address}");
                    // 失敗しても止まらないように次に進む
                    LoadPatternsSequentially(assetNames, index + 1, onComplete);
                }
            };
        }

        // AIのJSONファイルをAddressablesから読み込んで組み立てる関数
        private void LoadAIJson(string aiJsonName)
        {
            string address = $"Json/{aiJsonName}";
            Addressables.LoadAssetAsync<TextAsset>(address).Completed += handle =>
            {
                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    // AILoaderに「読み込みに成功したTextAssetのテキスト（handle.Result.text）」をそのまま渡す
                    AILoader.BuildAIFromJson(this, handle.Result.text, out var startState);
                    loadedHandles.Add(handle); // 成功したハンドルを保持しておく

                    if (startState != null)
                    {
                        TransitionTo(startState);
                    }
                    else
                    {
                        Debug.LogError($"AIの組み立て（BuildAIFromJson）に失敗しました。StartステートがNullです。");
                    }
                }
                else
                {
                    Debug.LogError($"AI JSONのロードに失敗しました: {address}");
                }
            };
        }

        public void TransitionTo(EnemyStateBase newState)
        {
            currentState?.Exit();
            currentState = newState;
            currentState?.Enter();
        }

        public void FireWeapon()
        {
            var (enemyBullet, enemyPattern) = Status.GetCurrentBulletAndPattern();
            if (enemyPattern != null)
            {
                enemyPattern.Fire(enemyBullet, HitTarget.Player, transform.position, transform.rotation);
            }
        }

        private void OnDestroy()
        {
            // すべてのロード済みアセットを解放
            foreach (var handle in loadedHandles)
            {
                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                }
            }
            loadedHandles.Clear();
        }
    }
}
