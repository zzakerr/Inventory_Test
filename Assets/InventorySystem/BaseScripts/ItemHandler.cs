using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InventorySystem.BaseScripts
{
   public class ItemHandler : MonoBehaviour
   {
      [SerializeField] private RectTransform handlerPanel;
      [SerializeField] private TMP_Text nameText;
      [SerializeField] private TMP_Text typeText;
      [SerializeField] private TMP_Text descriptionText;
      [SerializeField] private Image iconImage;

      [SerializeField] private AreaButton useButton;
      [SerializeField] private AreaButton dropButton;

      private InventoryItem _currentItem;
      private int _slotId;
      
      public void Init(Action<int> onDrop,Action<int,InventoryItem> onUse)
      {
         useButton.onClick.AddListener(() =>
         {
            Debug.Log($"Использовал {_currentItem.itemName}");
            onDrop?.Invoke(_slotId);
            Close();
         });
         
         dropButton.onClick.AddListener(() =>
         {
            Debug.Log($"Выкинул {_currentItem.itemName}");
            onUse?.Invoke(_slotId,_currentItem);
            Close();
         });
      }
      
      private void Awake()
      {
         Close();
      }

      public void Open(InventoryItem inventoryItem,int slotID)
      {
         Close();
         
         _currentItem  = inventoryItem;
         _slotId = slotID;
         nameText.text = _currentItem.itemName;
         typeText.text = _currentItem.objectType.ToString();
         descriptionText.text = _currentItem.itemDescription;
         iconImage.sprite = _currentItem.iconImage;
         
         handlerPanel.gameObject.SetActive(true);
         
         LayoutRebuilder.ForceRebuildLayoutImmediate(handlerPanel);
         LayoutRebuilder.ForceRebuildLayoutImmediate(handlerPanel);
      }
      
      public void Close()
      {
         _currentItem  = null;
         _slotId = 0;
         handlerPanel.gameObject.SetActive(false);
      }
   }
}
