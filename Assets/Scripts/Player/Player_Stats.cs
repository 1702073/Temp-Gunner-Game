using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class Player_Stats : MonoBehaviour
{
    public event Action OnPlayerDamaged, OnPlayerDeath, OnPlayerHeal;

    public KeyCode healthDown = KeyCode.L, healthUp = KeyCode.P;

    public int playerHealth = 6, playerMaxHealth = 6;
    public float moveSpeed = 5f;
    [SerializeField] private float _speedMin = 2, _speedMax = 10;

    public void StatLimit()
    {
        // Move Speed Limits
        if (moveSpeed < _speedMin)
        {
            return;
        }
        else if (moveSpeed > _speedMax)
        {
            moveSpeed = _speedMax;
        }

        // Health Limits
        if (playerHealth > playerMaxHealth)
        {
            playerHealth = playerMaxHealth;
        }

        if (playerHealth <= 0)
        {
            playerHealth = 0;
            SceneManager.LoadScene("Death");
            Debug.Log("You're Dead");
            OnPlayerDeath?.Invoke();
        }
    }

    // Stat Change Methods
    public void TakeDamage(int amount)
    {
        playerHealth -= amount;
        OnPlayerDamaged?.Invoke();
        Debug.Log($"Damage taken {amount}");
        StatLimit();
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
        if (Input.GetKeyDown(healthUp))
        {
            HealDamage(1);
            Debug.Log("Heal");
        }

        if (Input.GetKeyDown(healthDown))
        {
            TakeDamage(1);
            Debug.Log("Damage");
        }
    }

}
