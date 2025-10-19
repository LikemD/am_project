using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[System.Serializable]
public struct Answer
{
    public string Text { get; set; }
    public bool IsCorrect { get; set; }
}

public class QuestionSO : ScriptableObject
{
    public string Question { get; set; }
    public List<Answer> Answers { get; set; }


    public int GetCorrectAnswer()
    {
        int correctAnswerIndex = -1;

        for (int i = 0; i < Answers.Count; i++)
        {
            if (Answers[i].IsCorrect) correctAnswerIndex = i;
        }

        return correctAnswerIndex;
    }
}