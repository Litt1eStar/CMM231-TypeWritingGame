using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] private GameplayUI gameplayUI;

    private void OnEnable()
    {
        TypingSystem.OnWordUpdate += HandleWordUpdate;
        TypingSystem.OnWordCompleted += HandleWordCompleted;
        TypingSystem.OnFirstCharMiss += HandleFirstCharMiss;
        TypingSystem.OnMidCharMiss += HandleMidCharMiss;
    }

    private void OnDisable()
    {
        TypingSystem.OnWordUpdate -= HandleWordUpdate;
        TypingSystem.OnWordCompleted -= HandleWordCompleted;
        TypingSystem.OnFirstCharMiss -= HandleFirstCharMiss;
        TypingSystem.OnMidCharMiss -= HandleMidCharMiss;
    }

    private void HandleWordUpdate(string word, int index)
    {
        //gameplayUI.UpdateWordUI(word, index);
    }

    private void HandleWordCompleted()
    {
        //gameplayUI.ShowWordCompleted();
    }

    private void HandleFirstCharMiss()
    {
        //gameplayUI.ShowFirstCharMiss();
    }

    private void HandleMidCharMiss()
    {
        //gameplayUI.ShowMidCharMiss();
    }
}
