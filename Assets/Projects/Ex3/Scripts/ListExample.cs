using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ListExample : MonoBehaviour
{
    [SerializeField] private int numMax;

    void Start()
    {
        List<int> listExample = new List<int>();

        for (int i = 0; i <= numMax; i++)
        {
            int position = i % 3;

            switch (position)
            {
                case 0:
                    listExample.Insert(0, i);
                    break;

                case 1:
                    listExample.Add(i);
                    break;

                case 2:
                    listExample.Insert(listExample.Count / 2, i);
                    break;
            }

            string contentList = "";

            for (int j = 0; j < listExample.Count; j++)
            {
                contentList += listExample[j] + " ";
            }
            Debug.Log($"Contenuto lista: {contentList}");
        }
    }
}
