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

    [SerializeField] private TextMeshProUGUI skillDescriptionText;
    [SerializeField] private TextMeshProUGUI ultimateDescriptionText;

    public event Action OnDropdownValueChanged;

    // 解放済みのアセットだけを保持するリスト（ドロップダウンのインデックスと完全一致させるため）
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

    // 1. 弾の種類（Enum）のアンロック適用
    public void SetUpBulletTypes()
    {
        List<TMP_Dropdown.OptionData> options = Enum.GetValues(typeof(BulletType))
            .Cast<BulletType>()
            .Where(b => IsStageUnlocked(GetBulletUnlockStage(b))) // 解放済みの弾だけを抽出
            .Select(b => new TMP_Dropdown.OptionData { text = b.ToString() })
            .ToList();

        foreach (var dropdown in bulletTypes)
        {
            dropdown.ClearOptions();
            dropdown.AddOptions(options);
        }
    }

    // BulletType ごとの解放ステージ番号を定義（ステージ進行に合わせて自由に書き換え可能）
    private int GetBulletUnlockStage(BulletType type)
    {
        return type switch
        {
            BulletType.NormalBullet => 1,     // 初期装備
            BulletType.HomingBullet => 6,     // Stage 5 ボス撃破後（6面到達）で解放
            BulletType.PiercingBullet => 11,  // Stage 10 ボス撃破後（11面到達）で解放
            BulletType.SplitBullet_Normal => 16,     // Stage 15 ボス撃破後（16面到達）で解放
            BulletType.SplitBullet_Homing => 17,
            BulletType.SplitBullet_Piercing => 18,
            BulletType.SplitBullet_Split => 19,
            _ => 1
        };
    }

    // 2. パターンのアンロック適用
    public void SetUpPatterns(Action onComplete)
    {
        Addressables.LoadAssetsAsync<BulletPatternBase>("Patterns", null, Addressables.MergeMode.Intersection).Completed += handle =>
        {
            // IUnlockableItem を実装しているパターンを解放ステージで絞り込む
            var unlockedPatterns = FilterUnlockedObjects(handle.Result);
            var options = unlockedPatterns.Select(p => new TMP_Dropdown.OptionData { text = p.name }).ToList();

            foreach (var dropdown in patterns)
            {
                dropdown.ClearOptions();
                dropdown.AddOptions(options);
            }
            onComplete?.Invoke();
        };
    }

    // 3. スキルのアンロック適用
    public void SetUpSkill(Action onComplete)
    {
        Addressables.LoadAssetsAsync<AbilityData>("Skill", null, Addressables.MergeMode.Intersection).Completed += handle =>
        {
            // 解放済みのスキルだけをキャッシュに保存（説明文のインデックスと一致させる）
            LoadedSkills = FilterUnlockedObjects(handle.Result);
            var options = LoadedSkills.Select(a => new TMP_Dropdown.OptionData { text = a.abilityName }).ToList();

            skill.ClearOptions();
            skill.AddOptions(options);
            onComplete?.Invoke();
        };
    }

    // 4. 必殺技のアンロック適用
    public void SetUpUltimate(Action onComplete)
    {
        Addressables.LoadAssetsAsync<AbilityData>("Ultimate", null, Addressables.MergeMode.Intersection).Completed += handle =>
        {
            // 解放済みの必殺技だけをキャッシュに保存
            LoadedUltimates = FilterUnlockedObjects(handle.Result);
            var options = LoadedUltimates.Select(a => new TMP_Dropdown.OptionData { text = a.abilityName }).ToList();

            ultimate.ClearOptions();
            ultimate.AddOptions(options);
            onComplete?.Invoke();
        };
    }

    // 共通のアンロック判定ヘルパー（オブジェクト自体を絞り込んで返す）
    private List<T> FilterUnlockedObjects<T>(IEnumerable<T> allItems) where T : IUnlockableItem
    {
        List<T> unlockedList = new List<T>();
        if (allItems == null) return unlockedList;

        foreach (var item in allItems)
        {
            if (item == null) continue;

            if (IsStageUnlocked(item.UnlockStage))
            {
                unlockedList.Add(item);
            }
        }
        return unlockedList;
    }

    // StageProgressManager と連携したステージ到達判定
    private bool IsStageUnlocked(int requiredStage)
    {
        if (Systems.StageProgressManager.Instance != null)
        {
            return Systems.StageProgressManager.Instance.IsItemUnlocked(requiredStage);
        }
        return requiredStage <= 1;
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
    public string GetCurrentSkillText() => skill.options.Count > 0 ? skill.options[skill.value].text : string.Empty;
    public string GetCurrentUltimateText() => ultimate.options.Count > 0 ? ultimate.options[ultimate.value].text : string.Empty;

    public bool HasConfirmationCanvas => confirmationCanvas != null;
    public void ShowConfirmation() => confirmationCanvas.gameObject.SetActive(true);
}
