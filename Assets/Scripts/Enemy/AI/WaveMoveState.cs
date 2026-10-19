using UnityEngine;

namespace Enemy.AI
{
    public class WaveMoveState : EnemyStateBase
    {
        private float waveFrequency = 5.0f; // 揺れる速さ（周期：数値が大きいほど激しく往復する）
        private float waveMagnitude = 10.0f; // 揺れる幅（振幅：数値が大きいほど横に広く動く）

        private float localTimer = 0f;

        public WaveMoveState(EnemyController enemy) : base(enemy) { }

        public override void Enter()
        {
            base.Enter(); // 親クラスの遷移リセット処理を実行
            localTimer = 0f;
        }

        public override void Update()
        {
            base.Update();
            localTimer += Time.deltaTime * waveFrequency;

            // 1. 縦方向（下へ進むベース移動）の計算
            // 敵のマスターデータからロードされた MoveSpeed を参照します
            float yOffset = enemy.Status.MoveSpeed * Time.deltaTime;

            // 2. 横方向（サイン波による左右の揺れ）の計算
            float xOffset = Mathf.Sin(localTimer) * waveMagnitude * Time.deltaTime;

            // 3. 計算結果を現在の座標に適用（基準の縦位置 ＋ 横の波のズレ）
            enemy.transform.position -= new Vector3(-xOffset, yOffset, enemy.transform.position.z);
        }

        public override void Exit(){}
    }
}
