using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Random = System.Random;

public class Sheel : MonoBehaviour
{
   public Rigidbody rb;
   public int forceMin;
   public int forceMax;

   private float lifeTime=2;
   private float fadeTime=1;
   private void Start()
   {
      float force = UnityEngine.Random.Range(forceMin, forceMax);
      rb.AddForce(force*transform.right);
      rb.AddTorque(UnityEngine.Random.insideUnitSphere*force);

      StartCoroutine(Fade());
   }

   IEnumerator Fade()
   {
      yield return new WaitForSeconds(lifeTime);
      Material material = GetComponent<Renderer>().material;
      Color initColor = material.color;
      float percent=0;
      float fadeSpeed = 1 / fadeTime;
      while (percent<=1)
      {
         percent += Time.deltaTime*fadeSpeed;
         material.color=Color.Lerp(initColor, Color.clear, percent);
         yield return null;
      }
      Destroy(gameObject);
   }
}
