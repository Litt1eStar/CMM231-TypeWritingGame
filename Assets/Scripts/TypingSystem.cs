using System;
using UnityEngine;

public class TypingSystem : MonoBehaviour 
{
    private string currentWord;
    private int currentIndex;
    private string currentWordProgression;

    private void Start() {
        currentWord = "hello";
        currentWordProgression = "";
        currentIndex = 0;   
        Debug.Log(currentWord);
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
            HandleTypeCorrect(input);
        }
        else
        {

        }
    }

    private void HandleTypeCorrect(char c)
    {
        currentIndex++;
        currentWordProgression += c;
        Debug.Log(currentWordProgression);
        if(currentIndex == currentWord.Length)
        {
            currentIndex = 0;
            currentWordProgression = "";
            Debug.Log("Completed Word");
        }
    }

    private void HandleTypeIncorrect()
    {
        
    }
}