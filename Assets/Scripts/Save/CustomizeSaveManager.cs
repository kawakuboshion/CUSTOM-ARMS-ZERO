using Ability;
using Common;
using Save;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class CustomizeSaveManager
{
    private List<AsyncOperationHandle> loadedHandles = new List<AsyncOperationHandle>();

    public GameSaveData LoadRawData()
    {
        return SaveManager.Load();
    }

    public IEnumerator LoadAbilityData(GameSaveData data, Action<AbilityData, AbilityData> onComplete)
    {
        ReleasePreviousAssets();

        var skillHandle = Addressables.LoadAssetAsync<AbilityData>("Ability/Skill/" + data.EquippedSkillName);
        yield return skillHandle;
        loadedHandles.Add(skillHandle);

        var ultimateHandle = Addressables.LoadAssetAsync<AbilityData>("Ability/Ultimate/" + data.EquippedUltimateName);
        yield return ultimateHandle;
        loadedHandles.Add(ultimateHandle);

        onComplete?.Invoke(skillHandle.Result, ultimateHandle.Result);
    }

    public IEnumerator SaveData(List<BulletType> bullets, List<string> patterns, string skillText, string ultimateText)
    {
        GameSaveData saveData = new GameSaveData();
        saveData.EquippedBullets = bullets;
        saveData.PatternAssetNames = patterns;

        var skillHandle = Addressables.LoadAssetAsync<AbilityData>("Ability/Skill/" + skillText);
        yield return skillHandle;
        saveData.EquippedSkillName = skillHandle.Result.name;
        loadedHandles.Add(skillHandle);

        var ultimateHandle = Addressables.LoadAssetAsync<AbilityData>("Ability/Ultimate/" + ultimateText);
        yield return ultimateHandle;
        saveData.EquippedUltimateName = ultimateHandle.Result.name;
        loadedHandles.Add(ultimateHandle);

        SaveManager.Save(saveData);
    }

    public void ReleasePreviousAssets()
    {
        foreach (var handle in loadedHandles)
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
        }
        loadedHandles.Clear();
    }
}
