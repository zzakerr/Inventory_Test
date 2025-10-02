using UnityEngine;

namespace InventorySystem.BaseScripts
{
    public enum InventoryObjectType
    {
        Null = 0,
        Other = 1,
        Weapon = 2,
        Armor = 3,
        Medicine = 4,
    }
    [CreateAssetMenu(fileName = "InventoryItem", menuName = "Inventory System/Inventory Item")]
    public class InventoryItem : ScriptableObject
    {
        [Header("Main Settings")] 
        public int itemID;
        public GameObject itemPrefab;
    
        [Header("UI Settings")]
        public string itemName;
        public Sprite iconImage;
        [TextArea(1, 5)] public string itemDescription;
    
        [Header("Stack Settings")]
        public bool isStack;
        public int stackSize;

        public InventoryObjectType objectType;
    }
}