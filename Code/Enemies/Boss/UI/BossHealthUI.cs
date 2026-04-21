using Code.Combat;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Code.Enemies.Boss.UI
{
    public class BossHealthUI : MonoBehaviour
    {
        [SerializeField] private Slider healthSlider;
        [SerializeField] private EntityHealth bossHealthCompo;

        public void HealthSliderUpdate()
        {
            float value = bossHealthCompo.CurrentHealth / bossHealthCompo.MaxHealth;

            DOTween.To(v => healthSlider.value = v, healthSlider.value, value, 0.5f);
        }
    }
}