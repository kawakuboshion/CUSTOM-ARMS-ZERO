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
        public string StageJsonName;
        private int currentScore = 0;
        private int activeEnemyCount = 0; // 画面内の敵の数をリアルタイムにカウント

        public int CurrentScore => currentScore;
        public int ActiveEnemyCount => activeEnemyCount;
        public static int MapRadius = 40; // 円形マップの半径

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

        // ゲームの状態を安全に切り替える関数
        public void ChangeState(GameState newState)
        {
            currentGameState = newState;
            Debug.Log($"ゲーム状態が変更されました: {newState}");

            // 状態が変わったことをUIなどのリスナーに通知
            OnStateChanged?.Invoke(currentGameState);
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

            // 新しいスポナーが登録された＝ステージ開始なので、前プレイの残骸をすべてリセット
            activeEnemyCount = 0; // ※生存敵数や統計カウンターがある場合は0に初期化
            currentScore = 0;     // スコアをステージ開始時にリセットする場合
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
                CompleteStage();
            }
        }
        public void CompleteStage()
        {
            if (CurrentGameState == GameState.StageClear) return;
            ChangeState(GameState.StageClear);

            // タイムスローやポーズ状態を確実に通常速度へリセット
            Ability.TimeSlowManager.SetPaused(false);
            if (Ability.TimeSlowManager.Instance != null)
            {
                Ability.TimeSlowManager.Instance.ResetTimeScale();
            }

            int clearedStage = 1;
            // リザルト画面へ引き継ぐデータをセットし、次ステージをアンロック＆セーブ
            if (StageProgressManager.Instance != null)
            {
                clearedStage = StageProgressManager.Instance.CurrentPlayingStageNum;
                StageProgressManager.Instance.LastResultScore = CurrentScore;
                StageProgressManager.Instance.IsLastStageCleared = true;
                StageProgressManager.Instance.ClearCurrentStage(); // アンロック保存
            }

            currentScore = 0;
            // 最終ステージ（20面）クリアならエンディングシーンへ、それ以外は通常のリザルトシーンへ
            if (clearedStage >= StageProgressManager.MaxStageCount)
            {
                StartCoroutine(LoadSceneWithDelayRoutine("Ending", 2.0f)); // ラスボス撃破の余韻を2秒残して遷移
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("Result");
            }
        }

        private System.Collections.IEnumerator LoadSceneWithDelayRoutine(string sceneName, float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }

        public void TriggerGameOver()
        {
            if (CurrentGameState == GameState.GameOver) return;
            ChangeState(GameState.GameOver);

            // タイムスローやポーズ状態を確実に通常速度へリセット（次シーンでの操作不能防止）
            Ability.TimeSlowManager.SetPaused(false);
            if (Ability.TimeSlowManager.Instance != null)
            {
                Ability.TimeSlowManager.Instance.ResetTimeScale();
            }

            // ゲームオーバー画面へ引き継ぐデータをセット（アンロック保存は行わない）
            if (StageProgressManager.Instance != null)
            {
                StageProgressManager.Instance.LastResultScore = CurrentScore;
                StageProgressManager.Instance.IsLastStageCleared = false;
            }

            // 撃破エフェクトの余韻を少し（1.5秒）見せてからゲームオーバーシーンへ遷移
            StartCoroutine(LoadGameOverSceneRoutine(1.5f));
        }

        private System.Collections.IEnumerator LoadGameOverSceneRoutine(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameOver");
        }
    }
}
