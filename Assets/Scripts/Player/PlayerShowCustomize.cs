using Ability;
using System.Collections.Generic;
using UnityEngine;

namespace Player
{
    public class PlayerShowCustomize : MonoBehaviour
    {
        [SerializeField] private List<TebToggle> tebToggles = new();
        [SerializeField] private PlayerShot shot;
        [SerializeField] private AbilityExecutor abilityExecutor;
        private TabState state;
        
        private enum TabState
        {
            Bullet,
            Pattern,
            Skill,
            Ultimate
        }

        void Start()
        {
            for (int i = 0; i < tebToggles.Count; i++)
            {
                tebToggles[i].onValueChanged.AddListener(ChangeTab);
            }
            ChangeTab();
        }

        private void Update()
        {
            switch (state)
            {
                case TabState.Bullet or TabState.Pattern:
                    shot.Fire();
                    break;
                case TabState.Skill:
                    abilityExecutor.TryExecuteAbility((int)AbilityType.Skill);
                    break;
                case TabState.Ultimate:
                    abilityExecutor.TryExecuteAbility((int)AbilityType.Ultimate);
                    break;
            }
        }

        private void ChangeTab(bool isOn = true)
        {
            for(int i = 0; i < tebToggles.Count; i++)
            {
                if (tebToggles[i].isOn)
                {
                    state = (TabState)i;
                }
            }
        }
    }
}
