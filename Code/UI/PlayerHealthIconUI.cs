using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI
{
    public class PlayerHealthIconUI : MonoBehaviour
    {
        [SerializeField] private Image healthIconImage;
        
        public void Active(bool isActive, float duration = 0.5f)
        {
            if (isActive)
            {
                healthIconImage.rectTransform.DOScale(1, duration).SetEase(Ease.OutBack);
            }
            else
            {
                healthIconImage.rectTransform.DOScale(0, duration).SetEase(Ease.InBack);
            }
        }
    }
}