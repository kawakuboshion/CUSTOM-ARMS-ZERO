using UnityEngine;
using TMPro;
using Enemy; // Spawnerのデータにアクセスするため必須

namespace UI
{
    public class TimelineProgressPresenter : MonoBehaviour
    {
        [Header("UIテキストコンポーネント (TextMeshPro)")]
        [SerializeField] private TMP_Text objectiveText;       // 現在の目標用
        [SerializeField] private TMP_Text completedCountText;  // 達成数用

        private void OnEnable()
        {
            // スポナーの進捗変更イベントを待ち伏せ（購読）
            EnemySpawner.OnTimelineProgressChanged += UpdateProgressUI;
        }

        private void OnDisable()
        {
            // メモリリーク防止の解除
            EnemySpawner.OnTimelineProgressChanged -= UpdateProgressUI;
        }

        // スポナーのタイムラインが動くと自動的に実行される
        private void UpdateProgressUI(TimelineProgressInfo info)
        {
            if (objectiveText != null)
                objectiveText.text = $"Target: {info.currentConditionText}";

            if (completedCountText != null)
                completedCountText.text = $"COMPLETED: {info.completedCount} / {info.remainingCount}";
        }
    }
}
