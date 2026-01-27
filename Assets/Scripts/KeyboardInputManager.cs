using System;
using UnityEngine;

public class KeyboardInputManager : MonoBehaviour
{
    public static event Action<char> OnCharInput;
    
    void Update()
    {
        if(!UnityEngine.Input.anyKeyDown) return;

        foreach (char c in UnityEngine.Input.inputString)
        {
            if (IsValidChar(c))
            {
                OnCharInput?.Invoke(char.ToLower(c));
            }
        }
    }

    bool IsValidChar(char c)
    {
        return char.IsLetter(c) || c == ' ';
    }
}
