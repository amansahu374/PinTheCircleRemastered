using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    [SerializeField] GameObject[] healthBar;
    [SerializeField] Color hitColor;

    private int hitPerHealth = 0;
    private int currentHitPerHealth = 0;
    private int count = 0;

    public void InitHealth(int hIT_PER_HEALTH)
    {
        hitPerHealth = hIT_PER_HEALTH;
        currentHitPerHealth = hIT_PER_HEALTH;
    }

    public bool OnDamageTaken()
    {
        currentHitPerHealth--;
        healthBar[count].GetComponent<Image>().color = hitColor;

        if (currentHitPerHealth <= 0)
        {
            currentHitPerHealth = hitPerHealth;
            healthBar[count].SetActive(false);

            count++;
        }

        if(count >= transform.childCount)
        {
            return true;
        }
        return false;
    }

}
