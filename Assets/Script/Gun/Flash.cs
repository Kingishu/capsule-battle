using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flash : MonoBehaviour
{
    public GameObject flashHolder;
    public Sprite[] FlashSprites;
    public SpriteRenderer[] SpriteRenderers;

    public float flashTime;

    private void Start()
    {
        Deactivate();
    }

    public void Activate()
    {
        flashHolder.SetActive(true);
        int randomIndex = UnityEngine.Random.Range(0, FlashSprites.Length);
        for (int i = 0; i < SpriteRenderers.Length; i++)
        {
            SpriteRenderers[i].sprite = FlashSprites[randomIndex];
        }
        Invoke("Deactivate",flashTime);
    }

    private void Deactivate()
    {
        flashHolder.SetActive(false);
    }
}
