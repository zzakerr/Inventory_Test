using System;
using UnityEngine;

namespace InventorySystem.BaseScripts
{
    public class InventoryController : MonoBehaviour
    {
        [SerializeField] private GameObject inventoryPanel;
        [SerializeField] private InventoryHolder inventoryHolder;
        [SerializeField] private ItemHandler itemHandler;
        
        [SerializeField] private ItemHolder itemHolder;
        
        public void ToggleVisual()
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
            if (inventoryPanel.activeSelf) inventoryHolder.ShowAllSlots();
        }

        public void Start()
        {
            inventoryHolder.InitSlots();
            itemHandler.Init(Drop,Use);
            
            inventoryHolder.SubscribeSlotSelect(itemHandler.Open);
            inventoryHolder.onUpdateInventory.AddListener(SaveImmediately);
        
            LoadInventory(Array.Empty<InventorySlotData>());
        }

        private void Drop(int slotId)
        {
           RemoveSlot(slotId,1);
        }
        
        private void Use(int slotId,InventoryItem item)
        {
            RemoveSlot(slotId,1);
        }
        
        public void AddItem(InventoryItem item)=> inventoryHolder.AddItem(item);
        public void RemoveItem(InventoryItem item, int count = 1) => inventoryHolder.RemoveInventoryItem(item, count);
        public void RemoveSlot(int slotID, int count) =>  inventoryHolder.RemoveSlot(slotID, count);
        public void ClearInventory() => inventoryHolder.ClearInventory();
    
        #region LoadSaveLogic
        private void LoadInventory(InventorySlotData[] slots)
        {
            for (var index = 0; index < slots.Length; index++)
            {
                var slot = slots[index];
                var item = itemHolder.GetItemByItemID(slot.id);
                inventoryHolder.LoadSlot(index, item, slot.c);
            }
        }
    
        private void SaveImmediately()
        {
            //Save
            Debug.Log("Saving inventory");
        }

        #endregion
    }
}