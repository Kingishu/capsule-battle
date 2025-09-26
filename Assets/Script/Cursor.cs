using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Cursor : MonoBehaviour
{
    public int speed;

    private void Start()
    {
        UnityEngine.Cursor.visible = false;
    }

    private void Update()
    {
        transform.Rotate(Vector3.forward*speed*Time.deltaTime);
    }
}
