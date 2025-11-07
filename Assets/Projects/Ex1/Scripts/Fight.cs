using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fight : MonoBehaviour
{
    [SerializeField] private int increse;
    [SerializeField] private int p1NewScore;
    [SerializeField] private int p2NewScore;
    [SerializeField] private int atkDamage;

    void Start()
    {
        Player p1 = new Player();
        Player p2 = new Player();

        p1.name = "Mark";
        int scoreP1 = p1.GetScore();
        scoreP1 = 10;

        p2.name = "Frank";
        int scoreP2 = p2.GetScore();
        scoreP2 = 20;

        p1.IncreaseScore(scoreP1, increse);
        p2.IncreaseScore(scoreP2, increse);

        Debug.Log($"{p1.name} ha totalizzato {p1.IncreaseScore(scoreP1, increse)} punti dopo l'incremento");
        Debug.Log($"{p2.name} ha totalizzato {p2.IncreaseScore(scoreP2, increse)} punti dopo l'incremento");

        p1.SetScore(p1NewScore);
        p2.SetScore(p2NewScore);

        Debug.Log($"{p1.name} ha totalizzato {p1.SetScore(p1NewScore)} punti dopo aver settato il nuovo punteggio");
        Debug.Log($"{p2.name} ha totalizzato {p2.SetScore(p2NewScore)} punti dopo aver settato il nuovo punteggio");


        Debug.Log($"{p1.name} ha totalizzato {p1.SetScore(p1NewScore)} punti prima dell'incremento");
        Debug.Log($"{p2.name} ha totalizzato {p2.SetScore(p2NewScore)} punti prima dell'incremento");

        p1.IncreaseScore(p1NewScore, increse);
        p2.IncreaseScore(p2NewScore, increse);

        Debug.Log($"{p1.name} ha totalizzato {p1.IncreaseScore(p1NewScore, increse)} punti dopo l'incremento");
        Debug.Log($"{p2.name} ha totalizzato {p2.IncreaseScore(p2NewScore, increse)} punti dopo l'incremento");

        Player.IsWinner(p1NewScore, p2NewScore, p1.name, p2.name);

        //----------------------------------------------------------------------------------------------------------------------------//

        Enemy enemy1 = new Enemy();

        enemy1.name = "White Wolf";
        enemy1.hp = 100;
        enemy1.level = 1;

        p1.AttackEnemy(enemy1, atkDamage);
    }
}
