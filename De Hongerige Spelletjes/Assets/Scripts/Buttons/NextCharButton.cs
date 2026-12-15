using UnityEngine;
using UnityEngine.UI;

public class NextCharButton : MonoBehaviour
{
    public bool isPrev = false;

    public void GoToNextOrPreviousChar()
    {
        Debug.Log("next char got called : " + isPrev);
        if (isPrev)
        {
            ChoiceUISetup.instance.GoToPreviousStat();
        }
        else
        {
            ChoiceUISetup.instance.GoToNextStat();
        }
    }
}
