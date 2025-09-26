using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 velocity;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Move(Vector3 moveVelocity)
    {
        velocity=moveVelocity;
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position+velocity*Time.fixedDeltaTime);
    }

    public void LookAt(Vector3 point)
    {
        Vector3 newPoint=new Vector3(point.x,transform.position.y,point.z);
        transform.LookAt(newPoint);
    }
}
