using System.Collections;
using Player;
using Save;
using UnityEngine;

public class CustomizePresenter
{
    private readonly CustomizeUIController uiController;
    private readonly CustomizeSaveManager saveManager;
    private readonly PlayerCustomReceiver playerReceiver;
    private readonly MonoBehaviour coroutineRunner;

    public bool IsChanged { get; private set; }

    public CustomizePresenter(CustomizeUIController uiController, CustomizeSaveManager saveManager, PlayerCustomReceiver playerReceiver, MonoBehaviour coroutineRunner)
    {
        this.uiController = uiController;
        this.saveManager = saveManager;
        this.playerReceiver = playerReceiver;
        this.coroutineRunner = coroutineRunner;
    }

    public IEnumerator Initialize()
    {
        // 初期化中のvalue変更によるイベント発火を防ぐため、一度リスナーをクリア
        uiController.ClearOnValueChanged();

        // 1. 同期的に処理できるBulletTypeを生成
        uiController.SetUpBulletTypes();

        // 2. 非同期ロード（Patterns, Skill, Ultimate）の完了を待つフラグ
        bool isPatternLoaded = false;
        bool isSkillLoaded = false;
        bool isUltimateLoaded = false;

        uiController.SetUpPatterns(() => isPatternLoaded = true);
        uiController.SetUpSkill(() => isSkillLoaded = true);
        uiController.SetUpUltimate(() => isUltimateLoaded = true);

        // すべてのDropdownのオプション生成（非同期）が完了するまで待機
        yield return new WaitUntil(() => isPatternLoaded && isSkillLoaded && isUltimateLoaded);

        // 3. セーブデータとアセットの読み込み
        GameSaveData data = saveManager.LoadRawData();
        yield return coroutineRunner.StartCoroutine(saveManager.LoadAbilityData(data, (skill, ult) =>
        {
            // オプションが存在する状態なので、安全に .value への代入が走る
            uiController.ApplySaveDataToUI(data, skill, ult);
        }));

        // 4. 初期化完了後に変更監視イベントを登録
        uiController.SetOnValueChanged();
        uiController.OnDropdownValueChanged += OnUIChanged;

        IsChanged = false;
    }

    private void OnUIChanged()
    {
        coroutineRunner.StartCoroutine(ApplyCustomizeCoroutine());
    }

    private IEnumerator ApplyCustomizeCoroutine()
    {
        IsChanged = true;
        GameSaveData currentData = CreateCurrentDataSnapshot();

        yield return coroutineRunner.StartCoroutine(saveManager.LoadAbilityData(currentData, (skill, ult) =>
        {
            if (skill != null) currentData.EquippedSkillName = skill.name;
            if (ult != null) currentData.EquippedUltimateName = ult.name;
        }));

        yield return coroutineRunner.StartCoroutine(playerReceiver.ApplyCustomize(currentData));
    }

    public IEnumerator SaveCoroutine()
    {
        yield return coroutineRunner.StartCoroutine(saveManager.SaveData(
            uiController.GetCurrentBullets(),
            uiController.GetCurrentPatterns(),
            uiController.GetCurrentSkillText(),
            uiController.GetCurrentUltimateText()
        ));
        IsChanged = false;
    }

    private GameSaveData CreateCurrentDataSnapshot()
    {
        return new GameSaveData
        {
            EquippedBullets = uiController.GetCurrentBullets(),
            PatternAssetNames = uiController.GetCurrentPatterns(),
            EquippedSkillName = uiController.GetCurrentSkillText(),
            EquippedUltimateName = uiController.GetCurrentUltimateText()
        };
    }
}
