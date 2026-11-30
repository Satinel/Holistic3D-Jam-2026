using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class InventoryItemUI : MonoBehaviour, ISelectHandler, IPointerEnterHandler, IPointerExitHandler
{
    public static event Action<InventoryItemUI> OnAnyItemButtonPressed;
    public static event Action<InventoryItemUI> OnAnyItemButtonSelected;
    public static event Action<Item, bool> OnAnyItemButtonPointedTo;

    [field:SerializeField] public Button Button { get; private set; }

    [SerializeField] Image _icon, _lockedImage, _selectedImage;
    [SerializeField] TextMeshProUGUI _nameText, _costText;
    [SerializeField] Color _trapColor, _baseColor;

    Item _item;

    public Item Item => _item;

    void OnDestroy()
    {
        if(_item)
        {
            _item.OnItemUsed -= Item_OnItemUsed;
            _item.OnItemSlotSet -= Item_OnItemSlotSet;
        }
    }

    public void ToggleItem()
    {
        OnAnyItemButtonPressed?.Invoke(this);
    }

    public void ToggleSelectedImage(bool isSelected)
    {
        _selectedImage.enabled = isSelected;
    }

    public void Initialize(Item item, int index)
    {
        _item = item;
        _item.SetItemSlot(index);
        _icon.sprite = _item.Icon;
        _nameText.text = _item.ItemName;
        _costText.text = _item.Cost <= 0 ? string.Empty : _item.Cost.ToString();
        _costText.color = _item.IsTrap ? _trapColor : _baseColor;
        _item.OnItemUsed += Item_OnItemUsed;
        _item.OnItemSlotSet += Item_OnItemSlotSet;
    }

    void Item_OnItemUsed()
    {
        if(_lockedImage)
        {
            _lockedImage.enabled = true;
        }
    }

    void Item_OnItemSlotSet()
    {
        ToggleSelectedImage(true);
    }

    public void SetButtonNavigation(Button up, Button down, Button left, Button right)
    {
        Navigation rebindNavigation = Button.navigation;
        rebindNavigation.mode = Navigation.Mode.Explicit;
        rebindNavigation.selectOnUp = up;
        rebindNavigation.selectOnDown = down;
        rebindNavigation.selectOnLeft = left;
        rebindNavigation.selectOnRight = right;

        Button.navigation = rebindNavigation;
    }

    public void OnSelect(BaseEventData _)  // EventSystems ISelectHandler Interface
    {
        OnAnyItemButtonSelected?.Invoke(this);
    }

    public void OnPointerEnter(PointerEventData _)
    {
        OnAnyItemButtonPointedTo?.Invoke(_item, true);
    }

    public void OnPointerExit(PointerEventData _)
    {
        OnAnyItemButtonPointedTo?.Invoke(_item, false);
    }
}
