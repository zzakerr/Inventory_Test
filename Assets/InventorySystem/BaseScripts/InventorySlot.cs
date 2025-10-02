using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InventorySystem.BaseScripts
{
    public class InventorySlot : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public bool isEmpty = true;
    
        [SerializeField] private TMP_Text objectNameText;
        [SerializeField] private TMP_Text countText;
        [SerializeField] private Image dragImage;
        [SerializeField] private Image iconImage;
    
        public int Count { get; set; }
        public int SlotID { get; private set; }
        public InventoryObjectType ObjectType { get; private set; }
        public InventoryItem Item { get; private set; }
    
        public static readonly UnityEvent OnUpdate = new UnityEvent();
        public readonly UnityEvent<InventoryItem,int> OnSelect = new UnityEvent<InventoryItem,int>();
    
        
        private static InventorySlot _draggedSlot;
        private static bool _isDragging;
        
        private Vector3 _dragImageOriginalPosition;
        private Color _dragImageOriginalColor;
        private Transform _dragImageOriginalParent;
        public void Init(int slotId)
        {
            SlotID = slotId;
            _dragImageOriginalPosition = dragImage.transform.localPosition;
            _dragImageOriginalColor =  dragImage.color;
            _dragImageOriginalParent = dragImage.transform.parent; 
        }
    
        public void SetObject(InventoryItem inventoryItem, int count, float weight)
        {
            if(inventoryItem ==null) return;
        
            try
            {
                Item = inventoryItem;
                ObjectType = inventoryItem.objectType;
                Count = count;
                isEmpty = false;
                
                SetImage();
                UpdateText();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public void AddCount(int count)
        {
            Count += count;
            UpdateText();
        }
    
        public void RemoveCount(int count)
        {
            if (Count - count > 0)
            {
                Count -= count;
                UpdateText();
            }
            else RemoveObject();
        }

        public void RemoveObject()
        {
            SetDefaultValues();
            OnUpdate?.Invoke();
        }
        
        private void SetDefaultValues()
        {
            isEmpty = true;
            ObjectType = InventoryObjectType.Null;
            Count = 0;
            objectNameText.text = "";
            countText.text = "";
            SetImage();
        }
        
        private void UpdateText()
        {
            if (!isEmpty)
            {
                objectNameText.text = Item.itemName;
                countText.text = Count > 1 ? Count.ToString() : "";
            }
            else
            {
                SetDefaultValues();
            }
            
            OnUpdate?.Invoke();
        }
    
        public InventorySlotData GetSaveData()
        {
            InventorySlotData slotData = new InventorySlotData()
            {
                c = Count,
                id = Item.itemID
            };
            return slotData;
        }
    
        public void OnPointerClick(PointerEventData eventData)
        {
            if(_isDragging || eventData.button != PointerEventData.InputButton.Left) 
                return;
            
            if(!isEmpty) OnSelect?.Invoke(Item,SlotID);
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            // Проверяем левую кнопку мыши и непустой слот
            if (isEmpty || eventData.button != PointerEventData.InputButton.Left) 
                return;
    
            _draggedSlot = this;
            _isDragging = true;
    
            dragImage.transform.SetParent(GetTopmostCanvas(dragImage.transform).transform);
            dragImage.transform.SetAsLastSibling();
            
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                dragImage.transform.parent as RectTransform, 
                eventData.position, 
                eventData.pressEventCamera, 
                out Vector2 localPoint);
            dragImage.transform.localPosition = localPoint;
            dragImage.color = _dragImageOriginalColor;
        }

        public void OnDrag(PointerEventData eventData)
        {
            // Проверяем левую кнопку мыши и активное перетаскивание
            if (!_isDragging || _draggedSlot != this || isEmpty || eventData.button != PointerEventData.InputButton.Left) 
                return;
    
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                dragImage.transform.parent as RectTransform, 
                eventData.position, 
                eventData.pressEventCamera, 
                out Vector2 localPoint);
            dragImage.transform.localPosition = localPoint;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            // Проверяем левую кнопку мыши и активное перетаскивание
            if (!_isDragging || _draggedSlot != this || isEmpty || eventData.button != PointerEventData.InputButton.Left) 
                return;
    
            // Возвращаем изображение в исходное состояние
            dragImage.transform.SetParent(_dragImageOriginalParent);
            dragImage.transform.localPosition = _dragImageOriginalPosition;
            dragImage.transform.localScale = Vector3.one;
            
            // Проверяем, был ли сброс на другой слот
            GameObject droppedObject = eventData.pointerCurrentRaycast.gameObject;
            if (droppedObject != null)
            {
                InventorySlot targetSlot = droppedObject.GetComponent<InventorySlot>();
                if (targetSlot != null && targetSlot != this)
                {
                    SwapSlots(this, targetSlot);
                    targetSlot.dragImage.color = Color.yellow;
                }
            }
    
            _isDragging = false;
            _draggedSlot = null;
        }
    
        private Canvas GetTopmostCanvas(Transform transform)
        {
            Canvas[] parentCanvases = transform.GetComponentsInParent<Canvas>();
        
            if (parentCanvases != null && parentCanvases.Length > 0)
            {
                return parentCanvases[parentCanvases.Length - 1];
            }
            return null;
        }

        private void SwapSlots(InventorySlot source, InventorySlot target)
        {
            // Сохраняем данные из исходного слота
            InventoryItem tempItem = source.Item;
            int tempCount = source.Count;
            InventoryObjectType tempType = source.ObjectType;
            bool tempIsEmpty = source.isEmpty;

            // Переносим данные из целевого слота в исходный
            source.Item = target.Item;
            source.Count = target.Count;
            source.ObjectType = target.ObjectType;
            source.isEmpty = target.isEmpty;
            
            // Переносим сохраненные данные в целевой слот
            target.Item = tempItem;
            target.Count = tempCount;
            target.ObjectType = tempType;
            target.isEmpty = tempIsEmpty;
            
            // Обновляем изображение 
            target.SetImage();
            source.SetImage();
        
            // Обновляем отображение обоих слотов
            source.UpdateText();
            target.UpdateText();
        }

        private void SetImage()
        {
            iconImage.sprite = !isEmpty ? Item.iconImage : null;
            
            Color color = iconImage.color;
            color.a = !isEmpty ? 1f : 0f;
            iconImage.color = color;
        }
    
        public void OnPointerEnter(PointerEventData eventData)
        {
            if(isEmpty || _isDragging) return;
            dragImage.color = Color.yellow;
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            dragImage.color = _dragImageOriginalColor;
        }
    }

    public class InventorySlotData
    {
        public int c;
        public int id;
    }
}