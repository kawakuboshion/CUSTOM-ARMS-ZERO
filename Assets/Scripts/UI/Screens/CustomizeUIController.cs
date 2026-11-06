using Ability;
using Common;
using Pattern;
using System;
using System.Collections;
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

    // 【追加】説明文を表示するためのTextMeshProコンポーネント
    [SerializeField] private TextMeshProUGUI skillDescriptionText;
    [SerializeField] private TextMeshProUGUI ultimateDescriptionText;

    public event Action OnDropdownValueChanged;

    // 非同期ロードしたアセットデータをPresenter側と共有するための一時的な保持リスト
    public List<AbilityData> LoadedSkills { get; private set; } = new();
    public List<AbilityData> LoadedUltimates { get; private set; } = new();

    public void SetOnValueChanged()
    {
        foreach (var dropdown in bulletTypes) dropdown.onValueChanged.AddListener(_ => OnDropdownValueChanged?.Invoke());
        foreach (var dropdown in patterns) dropdown.onValueChanged.AddListener(_ => OnDropdownValueChanged?.Invoke());
        skill.onValueChanged.AddListener(_ => OnDropdownValueChanged?.Invoke());
        ultimate.onValueChanged.AddListener(_ => OnDropdownValueChanged?.Invoke());
    }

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
            LoadedSkills = handle.Result.ToList(); // アセットをキャッシュ
            var options = LoadedSkills.Select(a => new TMP_Dropdown.OptionData { text = a.abilityName }).ToList();
            skill.ClearOptions();
            skill.AddOptions(options);
            onComplete?.Invoke();
        };
    }

    public void SetUpUltimate(Action onComplete)
    {
        Addressables.LoadAssetsAsync<AbilityData>("Ultimate", null, Addressables.MergeMode.Intersection).Completed += handle =>
        {
            LoadedUltimates = handle.Result.ToList(); // アセットをキャッシュ
            var options = LoadedUltimates.Select(a => new TMP_Dropdown.OptionData { text = a.abilityName }).ToList();
            ultimate.ClearOptions();
            ultimate.AddOptions(options);
            onComplete?.Invoke();
        };
    }

    public void ApplySaveDataToUI(Save.GameSaveData data, AbilityData skillData, AbilityData ultimateData)
    {
        for (int i = 0; i < data.EquippedBullets.Count && i < bulletTypes.Count; i++)
        {
            SetDropdownValueByText(bulletTypes[i], data.EquippedBullets[i].ToString());
        }

        for (int i = 0; i < data.PatternAssetNames.Count && i < patterns.Count; i++)
        {
            SetDropdownValueByText(patterns[i], data.PatternAssetNames[i]);
        }

        if (skillData != null) SetDropdownValueByText(skill, skillData.abilityName);
        if (ultimateData != null) SetDropdownValueByText(ultimate, ultimateData.abilityName);

        // 初期表示時の説明文を更新
        UpdateDescriptions();
    }

    public void UpdateDescriptions()
    {
        if (skill.value >= 0 && skill.value < LoadedSkills.Count && skillDescriptionText != null)
        {
            skillDescriptionText.text = LoadedSkills[skill.value].description;
        }

        if (ultimate.value >= 0 && ultimate.value < LoadedUltimates.Count && ultimateDescriptionText != null)
        {
            ultimateDescriptionText.text = LoadedUltimates[ultimate.value].description;
        }
    }

    private void SetDropdownValueByText(TMP_Dropdown dropdown, string text)
    {
        int index = dropdown.options.FindIndex(option => option.text == text);
        if (index >= 0)
        {
            dropdown.value = index;
            dropdown.RefreshShownValue();
        }
    }

    public List<BulletType> GetCurrentBullets() => bulletTypes.Select(b => Enum.Parse<BulletType>(b.options[b.value].text)).ToList();
    public List<string> GetCurrentPatterns() => patterns.Select(p => p.options[p.value].text).ToList();
    public string GetCurrentSkillText() => skill.options[skill.value].text;
    public string GetCurrentUltimateText() => ultimate.options[ultimate.value].text;

    public bool HasConfirmationCanvas => confirmationCanvas != null;
    public void ShowConfirmation() => confirmationCanvas.gameObject.SetActive(true);
}
