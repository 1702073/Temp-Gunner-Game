using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class HealthHeartBar : MonoBehaviour
{
    Player_Stats playerStats;
    List<HealthHeart> hearts = new List<HealthHeart>();

    public GameObject heartPrefab;


    private void OnEnable()
    {
        playerStats.OnPlayerDamaged += DrawHearts;
        playerStats.OnPlayerHeal += DrawHearts;
    }

    private void OnDisable()
    {
        playerStats.OnPlayerDamaged -= DrawHearts;
        playerStats.OnPlayerHeal -= DrawHearts;
    }

    private void Awake()
    {
        playerStats = GetComponentInParent<Player_Stats>();
        heartPrefab = Resources.Load<GameObject>("Prefabs/Heart");
    }

    private void Start()
    {
        DrawHearts();
    }

    private void Update()
    {
        
    }

    public void DrawHearts()
    {
        ClearHearts();

        //Determine how many hearts to make total Based on max health        
        float maxHealthRemainder = playerStats.playerMaxHealth % 2;
        int heartsToMake = (int)((playerStats.playerMaxHealth / 2) + maxHealthRemainder); //make 5 hearts (2)(2)(1)        

        for (int i = 0; i < heartsToMake; i++)
        {
            CreateEmptyHearts();
        }

        for (int i = 0; i < hearts.Count; i++)
        {
            int heartStatusRemainder = (int)Mathf.Clamp(playerStats.playerHealth - (i * 2), 0, 2);
            hearts[i].SetHeartImage((HealthHeart.HeartStatus)(heartStatusRemainder));
        }
    }

    public void CreateEmptyHearts()
    {
        GameObject newHeart = Instantiate(heartPrefab);
        newHeart.transform.SetParent(transform);

        HealthHeart heartComponent = newHeart.GetComponent<HealthHeart>();
        heartComponent.SetHeartImage(HealthHeart.HeartStatus.Empty);
        hearts.Add(heartComponent);
    }

    public void ClearHearts()
    {
        foreach (Transform t in transform)
        {
            Destroy(t.gameObject);
        }
        hearts = new List<HealthHeart>();
    }
}