using Ability;
using Common;
using Pattern;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class CustomizeUIController : MonoBehaviour
{
    [SerializeField] private List<TMP_Dropdown> bulletTypes;
    [SerializeField] private List<TMP_Dropdown> patterns;
    [SerializeField] private TMP_Dropdown skill;
    [SerializeField] private TMP_Dropdown ultimate;
    [SerializeField] private Canvas confirmationCanvas;

    public event Action OnDropdownValueChanged;

    // 選択イベントのリスナー登録
    public void SetOnValueChanged()
    {
        foreach (var dropdown in bulletTypes) dropdown.onValueChanged.AddListener(_ => OnDropdownValueChanged?.Invoke());
        foreach (var dropdown in patterns) dropdown.onValueChanged.AddListener(_ => OnDropdownValueChanged?.Invoke());
        skill.onValueChanged.AddListener(_ => OnDropdownValueChanged?.Invoke());
        ultimate.onValueChanged.AddListener(_ => OnDropdownValueChanged?.Invoke());
    }

    // 選択イベントのリスナーを一時的に解除する（初期化時のループ発火を防ぐため）
    public void ClearOnValueChanged()
    {
        foreach (var dropdown in bulletTypes) dropdown.onValueChanged.RemoveAllListeners();
        foreach (var dropdown in patterns) dropdown.onValueChanged.RemoveAllListeners();
        skill.onValueChanged.RemoveAllListeners();
        ultimate.onValueChanged.RemoveAllListeners();
    }

    public void SetUpBulletTypes()
    {
        List<TMP_Dropdown.OptionData> options = Enum.GetValues(typeof(BulletType))
            .Cast<BulletType>()
            .Select(b => new TMP_Dropdown.OptionData { text = b.ToString() })
            .ToList();

        foreach (var dropdown in bulletTypes)
        {
            dropdown.ClearOptions();
            dropdown.AddOptions(options);
        }
    }

    // 各SetUpメソッドを、完了通知（コールバック）を受け取れるように変更（非同期ロード完了後に初期値をセットするため）
    public void SetUpPatterns(Action onComplete)
    {
        Addressables.LoadAssetsAsync<BulletPatternBase>("Patterns", null, Addressables.MergeMode.Intersection).Completed += handle =>
        {
            var options = handle.Result.Select(p => new TMP_Dropdown.OptionData { text = p.name }).ToList();
            foreach (var dropdown in patterns)
            {
                dropdown.ClearOptions();
                dropdown.AddOptions(options);
            }
            onComplete?.Invoke();
        };
    }

    public void SetUpSkill(Action onComplete)
    {
        Addressables.LoadAssetsAsync<AbilityData>("Skill", null, Addressables.MergeMode.Intersection).Completed += handle =>
        {
            var options = handle.Result.Select(a => new TMP_Dropdown.OptionData { text = a.abilityName }).ToList();
            skill.ClearOptions();
            skill.AddOptions(options);
            onComplete?.Invoke();
        };
    }

    public void SetUpUltimate(Action onComplete)
    {
        Addressables.LoadAssetsAsync<AbilityData>("Ultimate", null, Addressables.MergeMode.Intersection).Completed += handle =>
        {
            var options = handle.Result.Select(a => new TMP_Dropdown.OptionData { text = a.abilityName }).ToList();
            ultimate.ClearOptions();
            ultimate.AddOptions(options);
            onComplete?.Invoke();
        };
    }

    // .value と RefreshShownValue() を使用した初期値設定ルーチン
    public void ApplySaveDataToUI(Save.GameSaveData data, AbilityData skillData, AbilityData ultimateData)
    {
        // 1. BulletTypesの初期化
        for (int i = 0; i < data.EquippedBullets.Count && i < bulletTypes.Count; i++)
        {
            string targetText = data.EquippedBullets[i].ToString();
            SetDropdownValueByText(bulletTypes[i], targetText);
        }

        // 2. Patternsの初期化
        for (int i = 0; i < data.PatternAssetNames.Count && i < patterns.Count; i++)
        {
            SetDropdownValueByText(patterns[i], data.PatternAssetNames[i]);
        }

        // 3. Skill / Ultimateの初期化
        if (skillData != null) SetDropdownValueByText(skill, skillData.abilityName);
        if (ultimateData != null) SetDropdownValueByText(ultimate, ultimateData.abilityName);
    }

    // 文字列からインデックスを検索してDropdownに適用するヘルパーメソッド
    private void SetDropdownValueByText(TMP_Dropdown dropdown, string text)
    {
        int index = dropdown.options.FindIndex(option => option.text == text);
        if (index >= 0)
        {
            dropdown.value = index;
            dropdown.RefreshShownValue();
        }
    }

    // 選択された文字列の取得（TMP_Dropdown.value を基準に安全に取得）
    public List<BulletType> GetCurrentBullets() => bulletTypes.Select(b => Enum.Parse<BulletType>(b.options[b.value].text)).ToList();
    public List<string> GetCurrentPatterns() => patterns.Select(p => p.options[p.value].text).ToList();
    public string GetCurrentSkillText() => skill.options[skill.value].text;
    public string GetCurrentUltimateText() => ultimate.options[ultimate.value].text;

    public void ShowConfirmation() => confirmationCanvas.gameObject.SetActive(true);
    public bool HasConfirmationCanvas => confirmationCanvas != null;
}
