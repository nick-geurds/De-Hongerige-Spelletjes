using System.Collections.Generic;
using UnityEngine;

public class CharacterBase : MonoBehaviour
{
    public CharacterStats stats;

    private void Start()
    {
        Register();
        Setup();
    }

    void Setup()
    {
       foreach (ICharacterSetup setup in GetComponents<ICharacterSetup>())
       {
            setup.Setup(stats);
       }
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
