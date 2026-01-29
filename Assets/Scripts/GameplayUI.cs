using TMPro;
using UnityEngine;

public class GameplayUI : MonoBehaviour
{
    [SerializeField] private TMP_Text wordText;

    public void UpdateWordUI(string word, int index)
    {
        string typed = word.Substring(0, index);
        string remaining = word.Substring(index);

        wordText.text =
            $"<color=green>{typed}</color>{remaining}";
    }

    public void ShowWordCompleted()
    {
        Debug.Log("WORD COMPLETE UI FX");
    }

    public void ShowFirstCharMiss()
    {
        Debug.Log("FIRST CHAR MISS UI FX");
    }

    public void ShowMidCharMiss()
    {
        Debug.Log("MID WORD MISS UI FX");
    }
}
