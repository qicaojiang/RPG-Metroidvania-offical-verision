using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_HealthBar : MonoBehaviour
{
    private Entity entity;
    private CharacterStats mystats;
    private RectTransform myTransform;
    private Slider slider;


    private void Start()
    {
        entity = GetComponentInParent<Entity>();
        myTransform = GetComponent<RectTransform>();
        slider = GetComponentInChildren<Slider>();
        mystats = GetComponentInParent<CharacterStats>();

        entity.OnFlipped += FlipUI;
        mystats.OnHealthChanged += UpdateHealthUI;

        UpdateHealthUI();
    }


    private void UpdateHealthUI()
    {
        slider.maxValue = mystats.GetMaxHealthValue();
        slider.value = mystats.currentHealth;
    }

    private void FlipUI() => transform.Rotate(0, 180, 0);

    private void OnDisable() 
    {
        entity.OnFlipped -= FlipUI;
        mystats.OnHealthChanged -= UpdateHealthUI;
    } 
    
}
