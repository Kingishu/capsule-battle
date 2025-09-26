using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public enum State
{
    Idle,
    Chasing,
    Attacking
}

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : Entity
{
    private NavMeshAgent pathFinder;
    private Transform target; //玩家
    private Entity targetEntity;

    public ParticleSystem deathEffect;

    
    private State currentState;

    [Header("敌人更新路径的时间间隔")] public float updatePathTime = 1f;

    public float attackRadius = 0.5f;
    public float attackBetweenTime;
    public float damage;
    private float nextAttackTime;


    private float myselfRadius;
    private float targetRadius;

    private Material material;
    Color originalColor;

    private Entity livingEntity;
    private bool hasTarget;

    public static event Action OnDeathStatic;
    
    private void Awake()
    {
        pathFinder = GetComponent<NavMeshAgent>();

        myselfRadius = GetComponent<CapsuleCollider>().radius;
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            target = GameObject.FindGameObjectWithTag("Player").transform;
            targetEntity = GameObject.FindGameObjectWithTag("Player").GetComponent<Entity>();
            livingEntity = target.GetComponent<Entity>();
            targetRadius = target.GetComponent<CapsuleCollider>().radius;
        }
    }

    protected override void Start()
    {
        base.Start();
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            livingEntity.OnDeath += OnTargetDeath;
            StartCoroutine(UpdatePath());
        }

        hasTarget = true;
        currentState = State.Chasing;
    }

    private void OnTargetDeath()
    {
        hasTarget = false;
        currentState = State.Idle;
    }

    private void Update()
    {
        if (hasTarget && target != null)
        {
            if (Time.time >= nextAttackTime && currentState == State.Chasing)
            {
                float sqrDistance = (target.position - transform.position).sqrMagnitude;
                if (sqrDistance <= Mathf.Pow(attackRadius + myselfRadius + targetRadius, 2))
                {
                    nextAttackTime = Time.time + attackBetweenTime;
                    AudioManager.instance.PlaySound("EnemyAttack", transform.position);
                    StartCoroutine(Attack());
                }
            }
        }
    }

    IEnumerator Attack()
    {
        pathFinder.enabled = false;
        currentState = State.Attacking;
        Vector3 originPosition = transform.position;
        Vector3 dirTarget = (target.position - transform.position).normalized;
        Vector3 targetPosition = target.position - dirTarget * (myselfRadius);

        material.color = Color.red;
        bool hasAppliedDamage = false;


        float attackSpeed = 1f;
        float percent = 0;
        while (percent <= 1)
        {
            if (hasAppliedDamage == false && percent >= .5f)
            {
                hasAppliedDamage = true;
                targetEntity.TakeDamage(damage);
            }

            percent += Time.deltaTime * attackSpeed;
            float interpolation = (-Mathf.Pow(percent, 2) + percent) * 4;
            transform.position = Vector3.Lerp(originPosition, targetPosition, interpolation);
            yield return null;
        }

        pathFinder.enabled = true;
        currentState = State.Chasing;
        material.color = originalColor;
    }

    IEnumerator UpdatePath()
    {
        while (target != null)
        {
            if (currentState == State.Chasing)
            {
                Vector3 dirTarget = (target.position - transform.position).normalized;
                Vector3 newPosition = target.position - dirTarget * (myselfRadius + targetRadius + attackRadius / 2);

                if (!isDead)
                {
                    pathFinder.SetDestination(newPosition);
                }
            }

            yield return new WaitForSeconds(updatePathTime);
        }
    }

    public override void TakeHit(float damage, Vector3 hitPoint, Vector3 hitDirection)
    {
        print("我进入了敌人的takehit函数");
        AudioManager.instance.PlaySound("Impacts",transform.position);
        if (damage >= health)
        {
            OnDeathStatic.Invoke();
            AudioManager.instance.PlaySound("EnemyDeath",transform.position);
            Destroy(Instantiate(deathEffect.gameObject, hitPoint, Quaternion.FromToRotation(transform.forward, hitDirection)) as GameObject, deathEffect.main.startLifetime.constant);
        }

        base.TakeHit(damage, hitPoint, hitDirection);
    }

    public void SetCharacter(int currentWaveEnemyHealth, float currentWaveEnemySpeed, int currentWaveKillPlayerCount,
        Color currentWaveSkinColor)
    {
        startHealth = currentWaveEnemyHealth;
        pathFinder.speed = currentWaveEnemySpeed;
        if (targetEntity != null)
        {
            damage = Mathf.Ceil(targetEntity.health / currentWaveKillPlayerCount);
            print("当前攻击力是:"+damage);
            
        }

        Resources.Load<Material>("Material/EnemyDeath").color = new Color(currentWaveSkinColor.r, currentWaveSkinColor.g, currentWaveSkinColor.b, 1);
        material = GetComponent<Renderer>().material;
        material.color = currentWaveSkinColor;
        originalColor = material.color;
    }
}