using System.Collections;
using System.Collections.Generic;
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
        uiController.ClearOnValueChanged();

        uiController.SetUpBulletTypes();

        bool isPatternLoaded = false;
        bool isSkillLoaded = false;
        bool isUltimateLoaded = false;

        uiController.SetUpPatterns(() => isPatternLoaded = true);
        uiController.SetUpSkill(() => isSkillLoaded = true);
        uiController.SetUpUltimate(() => isUltimateLoaded = true);

        yield return new WaitUntil(() => isPatternLoaded && isSkillLoaded && isUltimateLoaded);

        GameSaveData data = saveManager.LoadRawData();
        yield return coroutineRunner.StartCoroutine(saveManager.LoadAbilityData(data, (skill, ult) =>
        {
            uiController.ApplySaveDataToUI(data, skill, ult);
        }));

        uiController.SetOnValueChanged();
        uiController.OnDropdownValueChanged += OnUIChanged;

        IsChanged = false;
    }

    private void OnUIChanged()
    {
        uiController.UpdateDescriptions();

        coroutineRunner.StartCoroutine(ApplyCustomizeRoutine());
    }

    private IEnumerator ApplyCustomizeRoutine()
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

    public IEnumerator SaveRoutine()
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
            PatternAssetNames = uiController.GetCurrentPatterns()
        };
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
}
