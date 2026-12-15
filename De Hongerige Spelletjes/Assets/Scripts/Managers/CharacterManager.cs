using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager instance;

    public List<CharacterBase> activeCharacters;
    public List<CharacterStats> allStats;
    public GameObject characterPrefab;
    public float playerAmount = 8;
    public BoxCollider2D wanderingArea;
    float minX;
    float maxY;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(instance);
        }

        instance = this;

    }

    private void Start()
    {
        minX = (wanderingArea.size.x / 2) - wanderingArea.transform.position.x;
        maxY = (wanderingArea.size.y / 2) + wanderingArea.transform.position.y;

        if(GameManager.instance.chosenCharacterStat != null)
        {
            CharacterBase character = Instantiate(characterPrefab, Vector2.zero, Quaternion.identity).GetComponent<CharacterBase>();
            if (character != null)
            {
                character.stats = GameManager.instance.chosenCharacterStat;
                Debug.Log("Chosen character spawned on : " + character.transform.position);
                GameManager.instance.playerChar = character;
            }
        }

        for (int i = 0; i < playerAmount; i++)
        {
            float randomX = Random.Range(-minX, minX);
            float randomY = Random.Range(-maxY, maxY);

            Vector2 randomPos = new Vector2(randomX, randomY);

            SpawnPlayers(randomPos);
        }

    }

    public void SpawnPlayers(Vector2 spawnPos)
    {
        CharacterBase character = Instantiate(characterPrefab, spawnPos, Quaternion.identity).GetComponent<CharacterBase>();
        if (character != null)
        {
            int randomStat = Random.Range(0, allStats.Count);
            character.stats = allStats[randomStat];
        }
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
