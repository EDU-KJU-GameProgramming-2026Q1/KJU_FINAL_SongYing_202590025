using UnityEngine;
using System.Collections.Generic;

public class ItemBehavior : MonoBehaviour
{
    [Header("References")]
    Transform holdingHand;
    public Transform FirePoint;

    private InterfaceBase_IItem itemBase = null;
    public bool IsEquipped => itemBase != null;

    [Header("Inventory Settings")]
    public List<InterfaceBase_IItem> inventory = new List<InterfaceBase_IItem>();
    public int maxInventorySlot = 5;
    private int currentSlotIndex = 0;

    void Start()
    {
        holdingHand = PlayerManager.Instance.GetItemHolder();

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.UpdateCurrentItem("Empty");
    }

    public void TryAddItem()
    {
        Debug.Log($"<color=cyan>[ItemBehavior]</color> TryAddItem");

        if (TryGetComponent<GrabBehavior>(out var grab) && grab.IsGrabbing)
        {
            GameObject target = grab.GrabbingObject;

            if (target.TryGetComponent<InterfaceBase_IItem>(out var item) && target.GetComponent<IInteractable>() != null)
            {
                if (!inventory.Contains(item))
                {
                    grab.GrabbingObject = null;
                    AddItem(item);
                }
            }
        }
    }

    private void AddItem(InterfaceBase_IItem item)
    {
        if (item == null) return;

        string itemName = (item.itemData != null) ? item.itemData.Name : item.gameObject.name;
        Debug.Log("当前拾取物品名称 = " + itemName);

        if (item is Actor_HealthPack)
        {
            item.OnAdd();

            if (PlayerManager.Instance != null)
            {
                PlayerManager.Instance.SetInteractionState(PlayerInteractionState.Idle);
                PlayerManager.Instance.CurrentObject = null;
            }

            return;
        }

        if (inventory.Count >= maxInventorySlot) return;

        inventory.Add(item);
        item.gameObject.SetActive(false);
        item.transform.SetParent(transform);

        if (!IsEquipped)
        {
            PlayerManager.Instance.SetInteractionState(PlayerInteractionState.Idle);
            PlayerManager.Instance.CurrentObject = null;
        }

        Debug.Log($"<color=cyan>[ItemBehavior]</color> AddItem: {itemName} 추가됨. 현재 개수: {inventory.Count}");
    }

    public void SwitchNextItem()
    {
        if (inventory.Count == 0) return;

        if (inventory.Count == 1)
        {
            currentSlotIndex = 0;
            EquipFromInventory(currentSlotIndex);
            return;
        }

        currentSlotIndex = (currentSlotIndex + 1) % inventory.Count;
        EquipFromInventory(currentSlotIndex);
    }

    public void SwitchPreviousItem()
    {
        if (inventory.Count == 0) return;

        if (inventory.Count == 1)
        {
            currentSlotIndex = 0;
            EquipFromInventory(currentSlotIndex);
            return;
        }

        currentSlotIndex = (currentSlotIndex - 1 + inventory.Count) % inventory.Count;
        EquipFromInventory(currentSlotIndex);
    }

    public void EquipFromInventory(int index)
    {
        if (inventory.Count == 0 || index < 0 || index >= inventory.Count) return;

        if (itemBase != null)
        {
            itemBase.gameObject.SetActive(false);
            itemBase.transform.SetParent(transform);
            itemBase = null;
        }

        InterfaceBase_IItem nextItem = inventory[index];
        if (nextItem == null) return;

        currentSlotIndex = index;
        Equip(nextItem);
    }

    public void TryEquip()
    {
        if (PlayerManager.Instance.GetInteractionState() == PlayerInteractionState.Grabing ||
            PlayerManager.Instance.CurrentObject != null)
        {
            Debug.Log("<color=yellow>[ItemBehavior]</color> 무언가를 잡고 있는 상태에서는 아이템을 꺼낼 수 없습니다.");
            return;
        }

        if (IsEquipped && itemBase != null) return;

        if (inventory.Count > 0)
        {
            currentSlotIndex = Mathf.Clamp(currentSlotIndex, 0, inventory.Count - 1);
            EquipFromInventory(currentSlotIndex);
        }
    }

    public void ToggleEquip()
    {
        if (IsEquipped)
        {
            UnEquip();
        }
        else
        {
            if (PlayerManager.Instance.GetInteractionState() == PlayerInteractionState.Grabing ||
                PlayerManager.Instance.CurrentObject != null)
            {
                Debug.Log("<color=yellow>[ItemBehavior]</color> 무언가를 잡고 있는 상태에서는 아이템을 꺼낼 수 없습니다.");
                return;
            }

            if (inventory.Count > 0)
            {
                currentSlotIndex = Mathf.Clamp(currentSlotIndex, 0, inventory.Count - 1);
                EquipFromInventory(currentSlotIndex);
            }
        }
    }

    public void Equip(InterfaceBase_IItem newItem)
    {
        if (newItem == null) return;

        itemBase = newItem;

        itemBase.transform.SetParent(holdingHand);
        itemBase.transform.localPosition = Vector3.zero;
        itemBase.transform.localRotation = Quaternion.identity;
        itemBase.gameObject.SetActive(true);

        itemBase.OnEquip(holdingHand.gameObject);

        PlayerManager.Instance.CurrentObject = itemBase.gameObject;
        PlayerManager.Instance.SetInteractionState(PlayerInteractionState.Looting);

        string itemName = "Unknown";
        string objectName = itemBase.gameObject.name.ToLower();

        if (objectName.Contains("rifle"))
        {
            itemName = "Rifle";
        }
        else if (objectName.Contains("flash"))
        {
            itemName = "Flashlight";
        }
        else if (objectName.Contains("shotgun"))
        {
            itemName = "Shotgun";
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.UpdateCurrentItem(itemName);
        }

        Debug.Log($"当前装备物体名称 = {objectName}");
        Debug.Log($"<color=cyan>[ItemBehavior]</color> Equip: {itemName} 완료.");
    }

    public void UnEquip()
    {
        if (itemBase == null) return;

        itemBase.OnUnEquip(holdingHand.gameObject);
        itemBase.gameObject.SetActive(false);
        itemBase = null;

        if (PlayerManager.Instance != null)
        {
            PlayerManager.Instance.SetInteractionState(PlayerInteractionState.Idle);
            PlayerManager.Instance.CurrentObject = null;
        }

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.UpdateCurrentItem("Empty");
    }

    public void TryDrop()
    {
        if (!IsEquipped) return;
        DropFromInventory();
    }

    public void Drop()
    {
        if (itemBase == null) return;

        itemBase.OnDrop(holdingHand.gameObject);

        itemBase = null;

        PlayerManager.Instance.SetInteractionState(PlayerInteractionState.Idle);
        PlayerManager.Instance.CurrentObject = null;

        if (ScoreManager.Instance != null)
            ScoreManager.Instance.UpdateCurrentItem("Empty");
    }

    public void DropFromInventory()
    {
        if (!IsEquipped || itemBase == null) return;

        InterfaceBase_IItem itemToDrop = itemBase;
        inventory.Remove(itemToDrop);

        Drop();

        if (inventory.Count > 0)
            currentSlotIndex %= inventory.Count;
        else
            currentSlotIndex = 0;
    }

    public void Use() => itemBase?.OnUse();

    public void StopUse() => itemBase?.OnStopUse();
}