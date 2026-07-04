using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    public float maxStamina = 100f;

    public float currentStamina;

    public float recoveryRate = 15f;

    void Start()
    {
        currentStamina = maxStamina;
    }

    void Update()
    {
        RecoverStamina();
    }

    void RecoverStamina()
    {
        if (currentStamina < maxStamina)
        {
            currentStamina += recoveryRate * Time.deltaTime;

            currentStamina = Mathf.Clamp(
                currentStamina,
                0,
                maxStamina
            );
        }
    }

    public bool UseStamina(float amount)
    {
        if (currentStamina < amount)
        {
            return false;
        }

        currentStamina -= amount;

        return true;
    }
}