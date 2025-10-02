using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class AreaButton : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image targetImage;
    
    [SerializeField] private Color pressColor = Color.gray;
    [SerializeField] private Color inactiveColor = Color.white;
    [SerializeField] private Color selected = Color.green;
    [Space] 
    public UnityEvent onClick;
    [SerializeField] private bool enableColorHightLight = true;
    
    [Header("Slide Animation Settings")]
    [SerializeField] private bool enableSlideAnimation = false;
    [SerializeField] private float slideDistance = 30f;
    [SerializeField] private float slideDuration = 0.3f;
    [SerializeField] private SlideDirection slideDirection = SlideDirection.Right;

    [Header("Scale Animation Settings")]
    [SerializeField] private bool enableScaleAnimation = true;
    [SerializeField] private float scaleMultiplier = 1.1f;
    [SerializeField] private float scaleDuration = 0.2f;
    
    [Header("Color Animation")]
    [SerializeField] private bool enableColorAnimation = false;
    
    public enum SlideDirection
    {
        Left,
        Right,
        Up,
        Down
    }
    
   
    [HideInInspector][SerializeField]private Color baseColor;
    [HideInInspector][SerializeField] private Vector3 basePosition;
    [HideInInspector][SerializeField] private Vector3 baseScale;
    [HideInInspector][SerializeField]private Vector3 slideTargetPosition;
    [HideInInspector][SerializeField]private RectTransform rectTransform;

    private bool _isRainbowAnimating = false;
    private float _hue = 0f;
    private bool _isMouse;
    protected bool Interactible = true;
    
    
    private void OnValidate()
    {
        if (targetImage == null) targetImage = GetComponent<Image>();
        rectTransform = targetImage.GetComponent<RectTransform>();
        baseColor = targetImage.color;
        basePosition = rectTransform.anchoredPosition;
        baseScale = rectTransform.localScale;
    }
    
    private void Awake()
    {
        CalculateSlidePosition();
    }
    
    private void CalculateSlidePosition()
    {
        Vector2 direction = Vector2.zero;
        
        switch (slideDirection)
        {
            case SlideDirection.Left:
                direction = Vector2.left;
                break;
            case SlideDirection.Right:
                direction = Vector2.right;
                break;
            case SlideDirection.Up:
                direction = Vector2.up;
                break;
            case SlideDirection.Down:
                direction = Vector2.down;
                break;
        }
        
        slideTargetPosition = basePosition + (Vector3)direction * slideDistance;
    }

    public void ChangeInteractivity(bool value,bool changeColor = true)
    {
        Interactible = value;
        
        targetImage.raycastTarget = value;
        
        if (!changeColor) return;
        
        if (value)
        {
            targetImage.color = baseColor;
        }
        else
        {
            targetImage.color = inactiveColor; 
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if(!Interactible || eventData.button != PointerEventData.InputButton.Left) 
            return;
        
        onClick.Invoke();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(!Interactible || eventData.button != PointerEventData.InputButton.Left) 
            return;
        
        if (enableColorHightLight)
        {
            targetImage.color = pressColor;
        }
      
        if (enableScaleAnimation)
        {
            rectTransform.localScale = baseScale * 0.95f;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!Interactible || eventData.button != PointerEventData.InputButton.Left)
            return;
        
        if (enableColorHightLight)
        {
            targetImage.color  = baseColor;
        }

        if (!enableScaleAnimation) return;
        
        if (_isMouse)
        {
            rectTransform.localScale = baseScale * scaleMultiplier;
        }
        else
        {
            rectTransform.localScale = baseScale;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(!Interactible) return;
        
        _isMouse = true;
        
        if (enableSlideAnimation)
        {
            Slide();
        }
        
        if (enableScaleAnimation)
        {
            rectTransform.localScale = baseScale * scaleMultiplier;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(!Interactible) return;
        _isMouse = false;
        
        if (enableSlideAnimation)
        {
            Base();
        }
        
        if (enableScaleAnimation)
        {
            rectTransform.localScale = baseScale;
        }
    }

    private void Slide()
    {
        rectTransform.localScale = slideTargetPosition;
    }

    private void Base()
    {
        rectTransform.localScale = basePosition;
    }
}