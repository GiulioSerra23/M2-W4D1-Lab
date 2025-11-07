

using UnityEngine;

public class Enemy
{
    public string name;
    public int hp;
    public int level;

    public void takeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0 )
        {
            hp = 0;
            Debug.Log($"{name} è morto");
            return;
        }

        Debug.Log($"{name} ha {hp} hp rimanenti");

    }
}