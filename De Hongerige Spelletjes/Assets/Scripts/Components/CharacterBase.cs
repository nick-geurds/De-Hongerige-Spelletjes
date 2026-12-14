using UnityEngine;

public class CharacterBase : MonoBehaviour
{
    public HealthComponent health;
    public MovementComponent movement;

    private void Start()
    {
        Register();
    }

    public void Register()
    {
        CharacterManager.instance.RegisterCharcater(this);
    }
    public void Unregister()
    {
        CharacterManager.instance.UnregisterCharacter(this);
    }
}
