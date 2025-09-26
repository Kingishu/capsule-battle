using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[RequireComponent(typeof(PlayerController))]
public class Player : Entity
{
    public float moveSpeed=5;
    private PlayerController controller;
    private GunController gunController;
    private Camera camera;
    public Transform cursor;

    private bool deadSure;
    private void Awake()
    {
        controller=GetComponent<PlayerController>();
        gunController = GetComponent<GunController>();
        camera=Camera.main;
        FindObjectOfType<Spawner>().OnNewWave += OnNewWave;
        deadSure=false;
    }

    public void OnNewWave(int waveIndex)
    {
        health = startHealth;
        gunController.EquipGun(waveIndex-1);
    }
    
    private void Update()
    {
        Vector3 moveInput=new Vector3(Input.GetAxisRaw("Horizontal"),0,Input.GetAxisRaw("Vertical"));
        Vector3 moveVelocity=moveInput.normalized*moveSpeed;
        controller.Move(moveVelocity);
        
        Ray ray=camera.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane=new Plane(Vector3.up, Vector3.up*gunController.GetGunHeight);
        float rayDistance;
        
        if (groundPlane.Raycast(ray,out rayDistance))
        {
            Vector3 point=ray.GetPoint(rayDistance);
            Debug.DrawLine(ray.origin,point,Color.red);
            controller.LookAt(point);
            gunController.Aim(point);
            cursor.position=point;
        }
        
        //发射
        if (Input.GetMouseButton(0))
        {
            gunController.OnTriggerHold();
        }
        if (Input.GetMouseButtonUp(0))
        {
            gunController.OnTriggerRelease();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            gunController.Reload();
        }

        if (transform.position.y < -10)
        {
            TakeDamage(health);
        }
    }

    protected override void Dead()
    {
        if (deadSure == false)
        {
            AudioManager.instance.PlaySound("PlayerDeath",transform.position);
            deadSure = true;
            base.Dead();
        }
        
    }
}
