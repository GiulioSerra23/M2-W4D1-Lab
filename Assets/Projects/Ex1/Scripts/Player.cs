

using UnityEngine;

public class Player
{
    public string name;
    private int score;
    public int atkDamage;

    public int GetScore()
    {
        return score;
    }

    public int IncreaseScore(int oldScore, int increase)
    {
        score = oldScore + increase;
        return score;
    }

    public int SetScore(int newScore)
    {
        if (score < 0)
        {
            score = 0;
        }
        score = newScore;
        return score;
    } 

    public static bool IsWinner(int scoreP1, int scoreP2, string nameP1, string nameP2)
    {
        if(scoreP1 >= 100 && scoreP1 > scoreP2)
        {
            Debug.Log($"con {scoreP1} punti {nameP1} ha vinto!");
            return true;
        }
        else if(scoreP2 >= 100 && scoreP2 > scoreP1)
        {
            Debug.Log($"con {scoreP2} punti {nameP2} ha vinto!");
            return true;
        }
        else if(scoreP1 >= 100 && scoreP1 == scoreP2)
        {
            Debug.Log($"Con {scoreP1} punti {nameP1} e {nameP2} sono parimerito");
            return true;
        }

        Debug.Log("Nessuno ha vinto!");
        return false;
    }

    //----------------------------------------------------------------------------------------------------------------------------//

    public void AttackEnemy(Enemy enemy, int atkDamage)
    {
        Debug.Log($"{name} ha fatto {atkDamage} danni a {enemy.name}");
        enemy.takeDamage(atkDamage);
    }
   
}
