using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// ToogleGroupでSelectアニメーションを維持できるToggle拡張クラス
///  最初からSelectアニメーション再生させるために
///  ToogleGroupのStart後にSelect()で選択状態にする必要がある
/// </summary>
public class TebToggle : Toggle
{
    protected override void Awake()
    {
        base.Awake();
        onValueChanged.AddListener((a) => OnValueChange(a));
    }

    public override void OnDeselect(BaseEventData eventData)
    {
        base.OnDeselect(eventData);

        if (isOn)
        {
            DoStateTransition(SelectionState.Selected, false);
        }
        else
        {
            InstantClearState();
        }
    }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        if (isOn){ return; }
        base.OnPointerEnter(eventData);

    }

    public override void OnPointerClick(PointerEventData eventData)
    {
        if (isOn) { return; }
        base.OnPointerClick(eventData);

    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if (isOn) { return; }

        base.OnPointerUp(eventData);

        if (!isOn)
        {
            InstantClearState();
        }
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        if (isOn) { return; }
        base.OnPointerExit(eventData);
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (isOn) { return; }
        base.OnPointerDown(eventData);
    }

    public void OnValueChange(bool flg)
    {
        if (isOn)
        {
            DoStateTransition(SelectionState.Selected, flg);
        }
        else
        {
            InstantClearState();
        }
    }
}