using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Code.UI
{
    public class ButtonUI : MonoBehaviour
    {
        public UnityEvent OnClickEvent;
        
        [SerializeField] private float HoverSize;
        [SerializeField] private float duration;

        private float _defaultSize;
        
        private Tween _hoverTween;
        private RectTransform _rectTransform;
        private EventTrigger _eventTrigger;

        private void Awake()
        {
            _eventTrigger = GetComponent<EventTrigger>();
            
            _rectTransform = transform as RectTransform;
            _defaultSize = _rectTransform.localScale.x;
            
            EventTrigger.Entry enterEntry = new EventTrigger.Entry();
            enterEntry.eventID = EventTriggerType.PointerEnter;
            enterEntry.callback.AddListener((eventData) => MouseEnterEvent());
            
            EventTrigger.Entry exitEntry = new EventTrigger.Entry();
            exitEntry.eventID = EventTriggerType.PointerExit;
            exitEntry.callback.AddListener((eventData) => MouseExitEvent());
            
            EventTrigger.Entry clickEntry = new EventTrigger.Entry();
            clickEntry.eventID = EventTriggerType.PointerClick;
            clickEntry.callback.AddListener((eventData) => MouseClickEvent());
            
            _eventTrigger.triggers.Add(enterEntry);
            _eventTrigger.triggers.Add(exitEntry);
            _eventTrigger.triggers.Add(clickEntry);
        }

        public void MouseEnterEvent()
        {
            if (_hoverTween.IsActive())
                _hoverTween.Complete();
            
            _hoverTween =_rectTransform.DOScale(HoverSize, duration).SetUpdate(true);
        }

        public void MouseExitEvent()
        {
            if (_hoverTween.IsActive())
                _hoverTween.Complete();
            
            _hoverTween = _rectTransform.DOScale(_defaultSize, duration).SetUpdate(true);
        }

        public void MouseClickEvent()
        {
            OnClickEvent?.Invoke();
        }
    }
}