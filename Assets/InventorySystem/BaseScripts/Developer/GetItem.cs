using TMPro;
using UnityEngine;

namespace InventorySystem.BaseScripts.Developer
{
    public class GetItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_InputField inputField;
        [SerializeField] private AreaButton submitButton;
    
        [SerializeField] private ItemHolder  itemHolder;
        [SerializeField] private InventoryController  inventoryController;

        private int _maxId;
        private void Start()
        {
            _maxId = itemHolder.allItems.Length;
            titleText.text = $"Введите id предмета (1-{_maxId})";
            
            submitButton.onClick.AddListener(()=> AddItem(inputField.text));
        }

        private void AddItem(string stringIndex)
        {
            var id = int.Parse(stringIndex);
            if (id >= _maxId) id = _maxId;
            if (id <= 1) id = 1;

            InventoryItem item = itemHolder.GetItemByItemID(id);
            Debug.Log($"Выдан {item}");
            inventoryController.AddItem(item);
        }
    }
}
