using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHP = 1000;

    public int currentHP;

    void Start()
    {
        currentHP = maxHP;
    }

    public void TakeDamage(int damage)
    {
        currentHP -= damage;

        Debug.Log(
            gameObject.name +
            " HP: " +
            currentHP
        );

        if (currentHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        currentHP = 0;

        gameObject.SetActive(false);
    }
}