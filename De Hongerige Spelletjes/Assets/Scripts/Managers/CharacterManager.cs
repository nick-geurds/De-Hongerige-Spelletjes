using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager instance;

    public List<CharacterBase> activeCharacters;
    public BoxCollider2D wanderingArea;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(instance);
        }

        instance = this;
    }

    public void RegisterCharcater(CharacterBase cb)
    {
        if (!activeCharacters.Contains(cb))
        {
            activeCharacters.Add(cb);
            Debug.Log("char added : " + cb.name);
        }
    }

    public void UnregisterCharacter(CharacterBase cb)
    {
        if (activeCharacters.Contains(cb))
        {
            activeCharacters.Remove(cb);
        }
    }

    public CharacterBase GetRandomActivePlayer()
    {
        int randomPlayer = Random.Range(0, activeCharacters.Count);
        return activeCharacters[randomPlayer];
    }
}
