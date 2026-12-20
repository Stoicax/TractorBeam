using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerEquipment : MonoBehaviour
{
    [SerializeField] private Inventory inventory = new();

    private int activeIndex = -1;
    private EquipmentData activeEquipment;
    [SerializeField] private ToolData startingTool;
    public Inventory Inventory => inventory;
    public int ActiveIndex => activeIndex;
    public EquipmentData ActiveEquipment => activeEquipment;

    public event Action OnActiveEquipmentChanged;

    private void Awake()
    {
        inventory.Initialize();
    }
    private void Start()
    {
        if (startingTool == null)
            return;

        if (Inventory.GetItemAmount(startingTool) > 0)
            return;

        Inventory.AddItem(startingTool, 1);
    }
    private void OnEnable()
    {
        inventory.OnInventoryChanged += RefreshActiveEquipment;
        RefreshActiveEquipment();
    }

    private void OnDisable()
    {
        inventory.OnInventoryChanged -= RefreshActiveEquipment;
    }

    public bool SelectSlot(int index)
    {
        if (index < 0 || index >= inventory.Slots.Count)
            return false;

        var slot = inventory.Slots[index];

        if (slot.IsEmpty || slot.ItemData is not EquipmentData equipment)
            return false;

        SetActiveEquipment(index, equipment);

        return true;
    }

    public void CycleEquipment(int direction)
    {
        int count = inventory.Slots.Count;

        if (count == 0 || direction == 0)
            return;

        int step = direction > 0 ? 1 : -1;
        int index = activeIndex;

        if (index == -1)
            index = step > 0 ? -1 : 0;

        for (int i = 0; i < count; i++)
        {
            index = (index + step + count) % count;

            if (SelectSlot(index))
                return;
        }
    }

    private void RefreshActiveEquipment()
    {
        if (SelectSlot(activeIndex))
            return;

        for (int i = 0; i < inventory.Slots.Count; i++)
        {
            if (SelectSlot(i))
                return;
        }

        SetActiveEquipment(-1, null);
    }

    private void SetActiveEquipment(int index, EquipmentData equipment)
    {
        if (activeIndex == index && activeEquipment == equipment)
            return;

        activeIndex = index;
        activeEquipment = equipment;

        OnActiveEquipmentChanged?.Invoke();
        Debug.Log($"Active Index: {activeIndex} | Equipment: {activeEquipment?.name}");
    }


    public void OnNextEquipment(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        CycleEquipment(1);
    }

    public void OnPreviousEquipment(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        CycleEquipment(-1);
    }
}