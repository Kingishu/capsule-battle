using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    public Image fade;
    public GameObject gameOver;
    private Button newGameButton;
    private Spawner spawner;

    private Vector2 originPosition;
    private Coroutine waveAnimationCoroutine;
    private Player player;

    
    public Text scoreText;
    public Image healthBar;
    public Text gameOverScore;
    public Text bullets;
    private GunController gunController;
    [Header("波数信息栏")] public RectTransform target; //移动到哪里
    public float moveTime; //单次移动的时间
    public float delayTime; //停止多久
    public RectTransform waveBanner; //我们要移动的banner
    public Text waveIndex; //显示波数信息
    public Text enemyCount; //显示敌人信息

    private void Awake()
    {
        spawner = FindObjectOfType<Spawner>();
        spawner.OnNewWave += OnNewWave;
        originPosition = waveBanner.anchoredPosition;
    }

    private void Update()
    {
        scoreText.text = ScoreKeeper.Score.ToString("D6");
        float percent = 0;
        if (player != null)
        {
            percent = player.health / player.startHealth;
        }
        healthBar.transform.localScale = new Vector3(percent, 1, 1);
        bullets.text = $"子弹数量:{gunController.GetEquipGunCurrentBullets()}/{gunController.GetEquipGunAllBullets()}";
    }

    public void OnNewWave(int index)
    {
        if (waveAnimationCoroutine != null)
        {
            StopCoroutine(waveAnimationCoroutine);
        }

        string[] waves = { "第一波", "第二波", "第三波", "第四波" };
        waveIndex.text = waves[index - 1];
        string count = "敌人数量:" + spawner.waves[index - 1].enemyCount.ToString();
        if (spawner.waves[index - 1].infinite)
        {
            count = "无尽狂潮";
        }

        enemyCount.text = count;

        waveAnimationCoroutine = StartCoroutine(WaveBannerAnimation());
    }

    IEnumerator WaveBannerAnimation()
    {
        //移动元素到目标点
        float percent = 0;
        while (percent < moveTime)
        {
            waveBanner.anchoredPosition = Vector2.Lerp(originPosition, target.anchoredPosition, percent / moveTime);
            percent += Time.deltaTime;
            yield return null;
        }

        //保证目的地准确性
        waveBanner.anchoredPosition = target.anchoredPosition;
        //停止delaytime的事件
        yield return new WaitForSeconds(delayTime);

        //返回
        percent = 0;
        while (percent < moveTime)
        {
            waveBanner.anchoredPosition = Vector2.Lerp(target.anchoredPosition, originPosition, percent / moveTime);
            percent += Time.deltaTime;
            yield return null;
        }

        waveBanner.anchoredPosition = originPosition;
        waveAnimationCoroutine = null;
    }


    private void Start()
    {
        player = FindAnyObjectByType<Player>();
        gunController = player.GetComponent<GunController>();
        player.OnDeath += OnPlayerDeath;
        newGameButton = gameOver.transform.Find("NewGameButton").GetComponent<Button>();
        newGameButton.onClick.AddListener(NewGameButton);
    }

    public void OnPlayerDeath()
    {
        UnityEngine.Cursor.visible = true;
        StartCoroutine(Fade(Color.clear, new Color(0,0,0,0.95f), 1));
        gameOverScore.text = scoreText.text;
        scoreText.gameObject.SetActive(false);
        healthBar.gameObject.SetActive(false);
        bullets.gameObject.SetActive(false);
        bullets.transform.parent.gameObject.SetActive(false);
        gameOver.SetActive(true);
    }

    IEnumerator Fade(Color form, Color to, float _time)
    {
        float speed = 1 / _time;
        float percent = 0f;
        float duration = 1f;
        while (percent < duration)
        {
            Color temp = Color.Lerp(form, to, percent);
            fade.color = temp;
            percent += Time.deltaTime;
            yield return null;
        }
    }

    public void NewGameButton()
    {
        SceneManager.LoadScene("Game");
    }

    public void BackToMenuButton()
    {
        SceneManager.LoadScene("Menu");
    }
}