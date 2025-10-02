using System.Linq;
using UnityEditor;
using UnityEngine;

namespace InventorySystem.BaseScripts
{
    public class ItemHolder : MonoBehaviour
    {
        public InventoryItem[] allItems; 
    
        public InventoryItem GetItemByItemID(int itemID)
        {
            if (itemID <= 0)
            {
                Debug.LogWarning("Передан неверный ID предмета: " + itemID);
                return null;
            }
            
            if (allItems == null || allItems.Length == 0)
            {
                Debug.LogError("Список предметов пуст!");
                return null;
            }

            return allItems.FirstOrDefault(item => item != null && item.itemID == itemID);
        }
    }

#if UNITY_EDITOR


    [CustomEditor(typeof(ItemHolder))]
    public class ItemHolderEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
        
            ItemHolder holder = (ItemHolder)target;
        
            if (GUILayout.Button("Собрать все предметы"))
            {
                string[] guids = AssetDatabase.FindAssets("t:InventoryItem");
                holder.allItems = new InventoryItem[guids.Length];
            
                for (int i = 0; i < guids.Length; i++)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                    holder.allItems[i] = AssetDatabase.LoadAssetAtPath<InventoryItem>(path);
                }
            
                EditorUtility.SetDirty(holder);
                Debug.Log($"Найдено и добавлено {holder.allItems.Length} предметов");
           
                CheckForDuplicateIDs(holder.allItems);
            }
        }
    
        private void CheckForDuplicateIDs(InventoryItem[] items)
        {
            var duplicates = items
                .Where(item => item != null)
                .GroupBy(item => item.itemID)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .ToList();
            
            if (duplicates.Count > 0)
            {
                Debug.LogError($"Найдены дубликаты ID: {string.Join(", ", duplicates)}");
            }
        }
    }
#endif
}