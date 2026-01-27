using System;
using UnityEngine;

public class TypingSystem : MonoBehaviour 
{
    private string currentWord;
    private int currentIndex;


    private void Start() {
        currentWord = "hello";
        currentIndex = 0;   
    }
    private void OnEnable() {
        KeyboardInputManager.OnCharInput += HandleChar;
    }   

    private void OnDisable() {
        KeyboardInputManager.OnCharInput -= HandleChar;
    } 

    private void HandleChar(char input)
    {
        if(input == currentWord[currentIndex])
        {
            Debug.Log("First index is correct");
        }
        else
        {
            Debug.Log(input);
            Debug.LogError("First index is incorrect");
        }
    }
}