namespace Systems
{
    public enum GameState
    {
        Title,       // タイトル画面
        Ready,       // ステージ開始前のカウントダウンなど
        Playing,     // プレイ中
        GameOver,    // プレイヤーがやられた
        StageClear   // ステージをクリアした
    }
}
