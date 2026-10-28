using Ability;
using Common;
using Pattern;
using Player;
using Save;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

public class CustomizeScreenManager : MonoBehaviour
{
    [SerializeField] private PlayerCustomReceiver playerCustomReceiver;
    [SerializeField] private List<TMP_Dropdown> bulletTypes;
    [SerializeField] private List<TMP_Dropdown> patterns;
    [SerializeField] private TMP_Dropdown skill;
    [SerializeField] private TMP_Dropdown ultimate;
    [SerializeField] private Canvas confirmationCanvas;
    private bool isChanged;

    private void Start()
    {
        SetUpbulletTypesTMP_Dropdown();
        SetUpPatternTMP_Dropdown();
        SetUpSkillDropDown();
        SetUpUltimateDropDown();
        StartCoroutine(LoadSaveData());
        SetOnValueChanged();
    }

    private void SetOnValueChanged()
    {
        for (int i = 0; i < bulletTypes.Count; i++)
        {
            bulletTypes[i].onValueChanged.AddListener(_ => 
            { 
                isChanged = true;
                playerCustomReceiver.LoadAndApply();
            });
        }

        for (int i = 0; i < patterns.Count; i++)
        {
            patterns[i].onValueChanged.AddListener(_ =>
            {
                isChanged = true;
                playerCustomReceiver.LoadAndApply();
            });
        }

        skill.onValueChanged.AddListener(_ =>
        {
            isChanged = true;
            playerCustomReceiver.LoadAndApply();
        });
        ultimate.onValueChanged.AddListener(_ =>
        {
            isChanged = true;
            playerCustomReceiver.LoadAndApply();
        });
    }

    private void SetUpbulletTypesTMP_Dropdown()
    {
        List<TMP_Dropdown.OptionData> options = new();
        for (int i = 0; i < Enum.GetValues(typeof(BulletType)).Length; i++)
        {
            TMP_Dropdown.OptionData option = new()
            {
                text = ((BulletType)i).ToString()
            };
            options.Add(option);
        }

        foreach (TMP_Dropdown dropdown in bulletTypes)
        {
            dropdown.ClearOptions();
            dropdown.AddOptions(options);
        }
    }

    private void SetUpPatternTMP_Dropdown()
    {
        Addressables.LoadAssetsAsync<BulletPatternBase>("Patterns", null, Addressables.MergeMode.Intersection).Completed += handle =>
        {
            List<TMP_Dropdown.OptionData> options = new();
            BulletPatternBase[] patterns = handle.Result.ToArray();

            foreach (BulletPatternBase pattern in patterns)
            {
                TMP_Dropdown.OptionData option = new()
                {
                    text = pattern.name
                };
                options.Add(option);
            }

            foreach (TMP_Dropdown dropdown in this.patterns)
            {
                dropdown.ClearOptions();
                dropdown.AddOptions(options);
            }
        };
    }

    private void SetUpSkillDropDown()
    {
        Addressables.LoadAssetsAsync<AbilityData>("Skill", null, Addressables.MergeMode.Intersection).Completed += handle =>
        {
            List<TMP_Dropdown.OptionData> options = new();
            AbilityData[] abilities = handle.Result.ToArray();

            foreach(AbilityData ability in abilities)
            {
                TMP_Dropdown.OptionData option = new()
                {
                    text = ability.abilityName
                };
                options.Add(option);
            }

            skill.ClearOptions();
            skill.AddOptions(options);
        };
    }

    private void SetUpUltimateDropDown()
    {
        Addressables.LoadAssetsAsync<AbilityData>("Ultimate", null, Addressables.MergeMode.Intersection).Completed += handle =>
        {
            List<TMP_Dropdown.OptionData> options = new();
            AbilityData[] abilities = handle.Result.ToArray();

            foreach (AbilityData ability in abilities)
            {
                TMP_Dropdown.OptionData option = new()
                {
                    text = ability.abilityName
                };
                options.Add(option);
            }

            ultimate.ClearOptions();
            ultimate.AddOptions(options);
        };
    }

    private IEnumerator LoadSaveData()
    {
        GameSaveData data = SaveManager.Load();
        for(int i = 0; i < data.EquippedBullets.Count; i++)
        {
            if(i < bulletTypes.Count)
            {
                bulletTypes[i].captionText.text = data.EquippedBullets[i].ToString();
            }
        }

        for (int i = 0; i < data.PatternAssetNames.Count; i++)
        {
            if (i < patterns.Count)
            {
                patterns[i].captionText.text = data.PatternAssetNames[i];
            }
        }

        var skillHandle = Addressables.LoadAssetAsync<AbilityData>("Ability/Skill/" + data.EquippedSkillName);
        yield return skillHandle;
        AbilityData skill = skillHandle.Result;
        if(skill != null)
        {
            this.skill.captionText.text = skill.abilityName;
        }

        var ultimateHandle = Addressables.LoadAssetAsync<AbilityData>("Ability/Ultimate/" + data.EquippedUltimateName);
        yield return ultimateHandle;
        AbilityData ultimate = ultimateHandle.Result;
        if(ultimate != null)
        {
            this.ultimate.captionText.text = ultimate.abilityName;
        }
    }

    public void Save()
    {
        StartCoroutine(SaveCoroutine());
    }

    private IEnumerator SaveCoroutine()
    {
        GameSaveData saveData = new();
        List<BulletType> bulletTypes = new();
        foreach(TMP_Dropdown bulletType in this.bulletTypes)
        {
            bulletTypes.Add(Enum.Parse<BulletType>(bulletType.captionText.text));
        }
        saveData.EquippedBullets = bulletTypes;

        List<string> patterns = new();
        foreach (TMP_Dropdown pattern in this.patterns)
        {
            patterns.Add(pattern.captionText.text);
        }
        saveData.PatternAssetNames = patterns;

        var skillHandle = Addressables.LoadAssetAsync<AbilityData>("Ability/Skill/" + skill.captionText.text);
        yield return skillHandle;
        saveData.EquippedSkillName = skillHandle.Result.name;

        var ultimateHandle = Addressables.LoadAssetAsync<AbilityData>("Ability/Ultimate/" + ultimate.captionText.text);
        yield return ultimateHandle;
        saveData.EquippedUltimateName = ultimateHandle.Result.name;

        SaveManager.Save(saveData);
        isChanged = false;
    }

    public void TryQuit(string sceneName)
    {
        if (isChanged && confirmationCanvas != null)
        {
            confirmationCanvas.gameObject.SetActive(true);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
