using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    private static readonly int TintColor = Shader.PropertyToID("_TintColor");
    private float speed = 10;
    public float damage = 1;
    private float lifetime = 3;
    public Color TrailColor;
    
    float skinWidth = .2f;
    private void Start()
    {
        Destroy(gameObject,lifetime);
        Collider[] colliders = Physics.OverlapSphere(transform.position, 0.2f);
        if (colliders.Length > 0)
        {
            OnHitObject(colliders[0],transform.position);
        }
        GetComponent<TrailRenderer>().material.SetColor("_TintColor", TrailColor);
    }

    public void SetSpeed(float _speed)
    {
        speed = _speed;
    }

    public void SetDamage(float _damage)
    {
        damage = _damage;
    }

    private void Update()
    {
        float moveDistance = speed * Time.deltaTime;
        //检测是否碰撞到了敌人
        CheckEnemy(moveDistance);
        transform.Translate(Vector3.forward * moveDistance);
    }

    private void CheckEnemy(float moveDistance)
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, moveDistance+skinWidth, 1 << LayerMask.NameToLayer("Enemy"),
                QueryTriggerInteraction.Collide))
        {
            OnHitObject(hit.collider,hit.point);
        }
    }

  
    private void OnHitObject(Collider _collider,Vector3 hitPoint)
    {
        IDamagable damagable = _collider.GetComponent<IDamagable>();
        if (damagable != null)
        {
            print("我被攻击到了");
            damagable.TakeHit(damage,hitPoint,transform.forward);
        }
    }
}