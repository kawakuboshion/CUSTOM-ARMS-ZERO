using UnityEngine;
using System;
using Enemy;

namespace Systems
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("現在のゲーム状態")]
        [SerializeField] private GameState currentGameState = GameState.Ready;
        public GameState CurrentGameState => currentGameState;

        [Header("ゲームステータス")]
        private EnemySpawner enemySpawner; // 敵スポナーの参照
        private int currentScore = 0;
        private int activeEnemyCount = 0; // 画面内の敵の数をリアルタイムにカウント

        public int CurrentScore => currentScore;
        public int ActiveEnemyCount => activeEnemyCount;

        // データが更新されたことをUIなどに通知するためのイベント
        public static event Action<int> OnScoreChanged;
        public static event Action<GameState> OnStateChanged;

        private void Awake()
        {
            // シングルトンの初期化ルール
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject); // シーンを切り替えても消えないようにする
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            // ゲーム開始！
            ChangeState(GameState.Playing);
        }

        // ゲームの状態を安全に切り替える関数
        public void ChangeState(GameState newState)
        {
            currentGameState = newState;
            Debug.Log($"ゲーム状態が変更されました: {newState}");

            // 状態が変わったことをUIなどのリスナーに通知
            OnStateChanged?.Invoke(currentGameState);

            if (currentGameState == GameState.GameOver)
            {
                // ここにゲームオーバー時のスロー演出やUI表示の命令を書く
            }
        }

        // スコアを加算する関数（敵が倒された時に呼ばれる）
        public void AddScore(int amount)
        {
            if (currentGameState != GameState.Playing) return;

            currentScore += amount;
            // スコアが変わったことをUIに伝える
            OnScoreChanged?.Invoke(currentScore);
        }

        // 敵がスポーンした時にカウントを増やす関数
        public void RegisterEnemy()
        {
            activeEnemyCount++;
        }

        public void SetEnemySpawner(EnemySpawner spawner)
        {
            enemySpawner = spawner;
        }

        // 敵が倒された（または画面外で消えた）時にカウントを減らす関数
        public void UnregisterEnemy()
        {
            activeEnemyCount = Mathf.Max(0, activeEnemyCount - 1);

            // もし「プレイ中」かつ「スケジュールが空（スポナー終了）」かつ「敵が0」ならステージクリア！
            if (currentGameState == GameState.Playing && 
                enemySpawner?.GetSpawnTimeLineCount() == 0 && 
                activeEnemyCount == 0)
            {
                // ステージクリア時の処理
                ChangeState(GameState.StageClear);
            }
        }
    }
}
