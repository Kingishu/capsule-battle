using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
    public static int Score { get; private set; }

    private float lastGetScoreTime;
    private float comboTimeDuration = 3f;
    public int comboCount;
    public static event Action<int, bool> OnComboChanged;


    private void Start()
    {
        Enemy.OnDeathStatic += OnKillEnemy;
        FindObjectOfType<Player>().OnDeath += OnPlayerDeath;
    }

    public void OnKillEnemy()
    {
        if (Time.time < lastGetScoreTime + comboTimeDuration)
        {
            comboCount++;
        }
        else
        {
            comboCount = 0;
        }
        lastGetScoreTime = Time.time;

        Score += (int)(5 + Mathf.Pow(comboCount, 2));

        bool isPerfect = comboCount > 5 || (comboCount > 0 && comboCount % 10 == 0);
        if (OnComboChanged != null)
        {
            OnComboChanged(comboCount, isPerfect);
        }
    }

    public void OnPlayerDeath()
    {
        Enemy.OnDeathStatic -= OnKillEnemy;
    }
}
