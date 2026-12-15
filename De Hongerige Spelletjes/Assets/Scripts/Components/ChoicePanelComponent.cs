using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChoicePanelComponent : MonoBehaviour
{
    [SerializeField] private Image charIcon;
    [SerializeField] private TMP_Text healthText;
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text attackText;

    public void Setup(CharacterStats stats)
    {
        charIcon.sprite = stats.charSprite;
        healthText.text = stats.maxHealth.ToString();
        speedText.text = stats.moveSpeed.ToString();
        attackText.text = stats.baseAttack.ToString();
    }
}
