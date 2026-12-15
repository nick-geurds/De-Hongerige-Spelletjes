using UnityEngine;
using UnityEngine.UI;

public class SelectButton : MonoBehaviour
{
    public void SelectChar()
    {
        Debug.Log("select clicked");
        ChoiceUISetup.instance.SelectCharacter();
    }
}
