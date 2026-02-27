using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class Player_Stats : MonoBehaviour
{
    public int playerHealth = 6, playerMaxHealth = 6;
    public float moveSpeed = 5f;

    public InputAction healthUp, healthDown;
    public event Action OnPlayerDamaged, OnPlayerDeath, OnPlayerHeal;

    public void StatLimit()
    {
        //Move Speed Limits
        if (moveSpeed > 11)
        {
            return;
        }
        else if (moveSpeed < 2)
        {
            return;
        }

        //Health Limits
        if (playerHealth > playerMaxHealth)
        {
            playerHealth = playerMaxHealth;
        }

        if (playerHealth <= 0)
        {
            playerHealth = 0;
            SceneManager.LoadScene("You Died");
            Debug.Log("You're Dead");
            OnPlayerDeath?.Invoke();
        }
    }

    //Stat Change Methods

    public void TakeDamage(int amount)
    {
        playerHealth -= amount;
        OnPlayerDamaged?.Invoke();
        Debug.Log($"Damage taken {amount}");
    }

    public void HealDamage(int amount)
    {
        playerHealth += amount;
        OnPlayerHeal?.Invoke();
        Debug.Log($"Damage taken {amount}");
        StatLimit();
    }

    public void SpeedChange(float speedChange)
    {
        moveSpeed += speedChange;
        StatLimit();
    }

    private void Update()
    {
        if (healthUp.WasPerformedThisFrame())
        {
            HealDamage(1);
        }

        if (healthDown.WasPerformedThisFrame())
        {
            TakeDamage(1);
        }
    }

}
