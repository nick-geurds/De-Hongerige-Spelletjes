using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChoiceUISetup : MonoBehaviour
{
    public static ChoiceUISetup instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(instance);
        }

        instance = this;
    }

    public CharacterStats currentSelectedStat = null;
    public List<CharacterStats> allCharacterStats;
    public string gameplayScene;
    public ChoicePanelComponent choicePanelComponent;
    private int startingIndex = 0;

    private void Start()
    {
        currentSelectedStat = allCharacterStats[startingIndex];
        SetupChoiceContainer();
    }

    public void SetupChoiceContainer()
    {
        Debug.Log("setup container called");
        choicePanelComponent.Setup(currentSelectedStat);
    }

    public void GoToNextStat()
    {
        Debug.Log("got to next called");
        int nextIndex = startingIndex + 1;
        //if (nextIndex > allCharacterStats.Count)
        //{
        //    nextIndex = 0;
        //}
        Debug.Log("next index : " + nextIndex);
        currentSelectedStat = allCharacterStats[nextIndex];
        startingIndex = nextIndex;

        SetupChoiceContainer();
    }

    public void GoToPreviousStat()
    {
        Debug.Log("got to prev called");
        int nextIndex = startingIndex - 1;
        //if (nextIndex < 0)
        //{
        //    nextIndex = allCharacterStats.Count;
        //}
        Debug.Log("next index : " + nextIndex);
        currentSelectedStat = allCharacterStats[nextIndex];
        startingIndex = nextIndex;

        SetupChoiceContainer();
    }

    public void SelectCharacter()
    {
        Debug.Log("selectCalled");
        GameManager.instance.chosenCharacterStat = currentSelectedStat;
        GameManager.instance.ChangeSceneTo(gameplayScene);
    }
}
