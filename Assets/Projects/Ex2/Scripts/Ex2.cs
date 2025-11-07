using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex2 : MonoBehaviour
{
    [SerializeField] private string dialogueLine = "(aragorn;left;angry) Che siate attento, non è un gingillo quello che portate!";
    //(gandalf;right) Uno stregone non é mai in ritardo, arriva precisamente quando intende farlo.

    [SerializeField] private int numberOfValuesInRound = 3;

    void Start()
    {
        string[] values = new string[numberOfValuesInRound];
        string phrase = "";

        bool inRound = false;
        int value = 0;

        for (int i = 0; i < dialogueLine.Length; i++)
        {
            char c = dialogueLine[i];

            if (c == '(')
            {
                inRound = true;
                continue;
            }
            else if (c == ')')
            {
                inRound = false;
                continue;
            }
            else if (inRound)
            {
                if (c == ';')
                {
                    value++;
                    continue;
                }
                values[value] += c;
            }
            else
            {
                phrase += c;
            }
        }

        for (int i = 0; i < values.Length; i++)
        {
            Debug.Log(values[i]);
        }
        Debug.Log(phrase);
    }
}

