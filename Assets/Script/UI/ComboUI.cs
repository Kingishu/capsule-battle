using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ComboUI : MonoBehaviour
{
    public Text comboText;
    public float displayDuration = 1.2f;
    private float hideTime;

    private void Awake()
    {
        if (comboText != null)
        {
            comboText.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        ScoreKeeper.OnComboChanged += HandleComboChanged;
    }

    private void OnDisable()
    {
        ScoreKeeper.OnComboChanged -= HandleComboChanged;
    }

    private void Update()
    {
        if (comboText != null && comboText.gameObject.activeSelf && Time.time >= hideTime)
        {
            comboText.gameObject.SetActive(false);
        }
    }

    private void HandleComboChanged(int comboCount, bool isPerfect)
    {
        if (comboText == null)
        {
            return;
        }

        if (IsInSpecialSequence(comboCount))
        {
            // 始终显示当前连击
            string message = "CONBO:" + comboCount;
            comboText.text = message;
            comboText.gameObject.SetActive(true);
            StartCoroutine(ScaleConboText());
            hideTime = Time.time + displayDuration;
        }
    }

    IEnumerator ScaleConboText()
    {
        //将scale从0.5 到1.5 再到0.5
        float percent = 0;
        while (percent < 1)
        {
            float interpolation = (-Mathf.Pow(percent, 2) + percent) * 4;
            comboText.rectTransform.localScale = Vector3.Lerp(new Vector3(0.5f, 0.5f, 0.5f),
                new Vector3(1.25f, 1.25f, 1.25f), interpolation);
            percent += Time.deltaTime;
            yield return null;
        }
    }

    public bool IsInSpecialSequence(int number)
    {
        // 1. 首先，这个数列最小是5，所以任何小于5的数都不可能符合。这是一个关键的边界条件。
        if (number < 5)
        {
            return false;
        }

        // 2. 其次，我观察到所有数字的个位数都是5。
        //    在数学上，检查个位数最快的方法就是用这个数对10取模（取余数）。
        //    如果余数是5，那就说明它的个位数是5。
        return (number % 5) == 0;
    }
}