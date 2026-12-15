using UnityEngine;

[CreateAssetMenu(fileName = "CharacterStats", menuName = "Character/Stats")]
public class CharacterStats : ScriptableObject
{
    public Sprite charSprite;

    public float maxHealth = 10;

    public float moveSpeed = 3;
    
    public float targetingThreshold = 0.1f;
    public float checkInterval = 2f;

    public float baseAttack = 1f;
}
