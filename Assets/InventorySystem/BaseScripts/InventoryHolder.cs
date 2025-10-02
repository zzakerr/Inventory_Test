using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace InventorySystem.BaseScripts
{
    public class InventoryHolder : MonoBehaviour
    {
        [SerializeField] private int slotsCount = 70;
        [SerializeField] private Transform inventoryContainer;
        [SerializeField] private InventorySlot slotPrefab;
        
        [HideInInspector] public UnityEvent onUpdateInventory;
      
        private InventorySlot[] _inventorySlots;

        public void InitSlots()
        {
            ClearContent();
            
            List<InventorySlot> ar = new List<InventorySlot>();
        
            for (int id = 0; id < slotsCount; id++)
            {
                InventorySlot inventorySlot = Instantiate(slotPrefab, inventoryContainer);
                inventorySlot.Init(id);
                ar.Add(inventorySlot);
                inventorySlot.name = "InventorySlot_" + (id);
            }
            
            _inventorySlots = ar.ToArray();
            
            ClearInventory();
            
            InventorySlot.OnUpdate.AddListener(() => onUpdateInventory.Invoke());
        }

        public void SubscribeSlotSelect(Action<InventoryItem,int> onSelect)
        {
            foreach (var slot in _inventorySlots)
            {
                slot.OnSelect.AddListener(onSelect.Invoke);
            }
        }
        
        public void SortedByType(int sortIndex)
        {
            ShowAllSlots();
        
            foreach (var slot in _inventorySlots)
            {
                if (slot.ObjectType != (InventoryObjectType)sortIndex)
                {
                    slot.gameObject.SetActive(false);
                }
            }
        }
    
        public void ShowAllSlots()
        {
            foreach (var slot in _inventorySlots)
            {
                slot.gameObject.SetActive(true);
            }
        }
    
        public void LoadSlot(int slotId,InventoryItem inventoryItem, float weight = 0, int count = 1)
        {
            _inventorySlots[slotId].SetObject(inventoryItem, count, weight);
        }
        
        public void AddItem(InventoryItem inventoryItem, float weight = 0, int count = 1)
        {
            List<InventorySlot> fillSlots = _inventorySlots.Where(slot => slot.isEmpty == false).ToList();
            
            var targetSlots = fillSlots.Where(slot => slot.Item.itemID == inventoryItem.itemID);

            foreach (var slot in targetSlots)
            {
                if (!inventoryItem.isStack || slot.Count >= inventoryItem.stackSize) continue;
                slot.AddCount(count);
                return;
            }
            
            var emptySlot = _inventorySlots.FirstOrDefault(slot => slot.isEmpty);
        
            if (emptySlot != null)   emptySlot.SetObject(inventoryItem, count, weight);
        }
        
        public void RemoveInventoryItem(InventoryItem inventoryItem,int count)
        {
            var targetSlot = _inventorySlots.FirstOrDefault(slot => slot.Item.itemID == inventoryItem.itemID);
        
            if (targetSlot != null)  targetSlot.RemoveCount(count);
        }
    
        public void RemoveSlot(int slotID,int count)
        {
            var targetSlot = _inventorySlots.FirstOrDefault(slot => slot.SlotID == slotID);
            
            if (targetSlot != null)  targetSlot.RemoveCount(count);
        }
        
        public void ClearInventory()
        {
            foreach (var slot in _inventorySlots) slot.RemoveObject();
        }
        
        private void ClearContent()
        {
            for (int i = 0; i <inventoryContainer.childCount ; i++)
            {
                Destroy(inventoryContainer.GetChild(i).gameObject);
            }
        }
        
        [Serializable]
        public class SlotData
        {
            public InventoryItem inventoryItem;
            public int count;
            public float weight;
            public int slotID;
        }
    }
}