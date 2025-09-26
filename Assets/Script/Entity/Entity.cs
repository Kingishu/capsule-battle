using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : MonoBehaviour, IDamagable
{
    [Header("初始生命值")] public float startHealth;
    public float health;
    public bool isDead;

    public event Action OnDeath;

    protected virtual void Start()
    {
        health = startHealth;
    }

    public virtual void TakeHit(float damage, Vector3 hitPoint, Vector3 hitDirection)
    {
        print("我调用了TakeHit");
        TakeDamage(damage);
    }

    public virtual void TakeDamage(float damage)
    {
        health -= damage;
        if (health <= 0)
        {
            Dead();
        }
    }

    [ContextMenu("Player Death")]
    protected virtual void Dead()
    {
        if (isDead)
        {
            return;
        }
        isDead = true;
        if (OnDeath != null)
        {
            OnDeath();
        }
        GameObject.Destroy(gameObject);
    }
}