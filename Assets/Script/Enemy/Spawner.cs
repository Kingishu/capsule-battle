using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Wave[] waves;
    public Enemy enemy;

    private Wave currentWave;
    private int currentWaveNumber;

    private int spawnerAliveEnemies;
    private int spawnerRemainingEnemies;

    private float nextSpawnTime;
    private MapGenerator map;

    private Entity playerEntity;
    private Transform player;

    float timeBetweenCampingCheck = 2;
    private float campThresholdDistance = 1.5f;
    private float nextCampCheckTime;
    private Vector3 campPositionOld;
    bool isCamping;

    private bool isDisable;
    public event Action<int> OnNewWave; 
    
    private void Start()
    {
        playerEntity = FindObjectOfType<Player>();
        player = playerEntity.transform;

        nextCampCheckTime = timeBetweenCampingCheck + Time.time;
        campPositionOld = player.position;
        playerEntity.OnDeath += OnPlayerDead;
        map = FindObjectOfType<MapGenerator>();
        NextWave();
    }

    private void Update()
    {
        if (!isDisable)
        {
            if (Time.time > nextCampCheckTime)
            {
                nextCampCheckTime = Time.time + timeBetweenCampingCheck;
                isCamping = Vector3.Distance(player.position, campPositionOld) < campThresholdDistance;
                campPositionOld = player.position;
            }

            if ((spawnerRemainingEnemies > 0|| currentWave.infinite )&& Time.time > nextSpawnTime)
            {
                spawnerRemainingEnemies--;
                nextSpawnTime = Time.time + currentWave.timeBetweenSpawns;

                StartCoroutine(SpawnEnemy());
            }
        }
    }

    IEnumerator SpawnEnemy()
    {
        float spawnDelay = 1f;
        float tileFlashSpeed = 4f;
        Transform spawnTile = map.GetRandomOpenTile();
        if (isCamping)
        {
            spawnTile = map.GetTileFromPosition(player.position);
        }

        Material tileMaterial = spawnTile.GetComponent<Renderer>().material;
        Color initColor = Color.white;
        Color flashColor = Color.red;
        float spawnTimer = 0;
        while (spawnTimer < spawnDelay)
        {
            tileMaterial.color = Color.Lerp(initColor, flashColor, Mathf.PingPong(spawnTimer * tileFlashSpeed, 1f));
            spawnTimer += Time.deltaTime;
            yield return null;
        }


        Enemy spawnedEnemy = Instantiate(enemy, Vector3.up + spawnTile.position, Quaternion.identity) as Enemy;
        spawnedEnemy.OnDeath += OnEnemyDeath;
        spawnedEnemy.SetCharacter(currentWave.enemyHealth, currentWave.enemySpeed, currentWave.killPlayerCount,
            currentWave.SkinColor);
    }

    void ResetPlayerPosition()
    {
        player.position = map.GetTileFromPosition(Vector3.zero).position + Vector3.up * 3;
    }
    
    
    private void NextWave()
    {
        if (currentWaveNumber>0)
        {
            AudioManager.instance.PlaySound2D("LevelCompleted");
        }
        
        currentWaveNumber++;
        if (currentWaveNumber - 1 < waves.Length)
        {
            currentWave = waves[currentWaveNumber - 1];
            spawnerRemainingEnemies = currentWave.enemyCount;
            spawnerAliveEnemies = spawnerRemainingEnemies;
        }

        if (OnNewWave!=null)
        {
            OnNewWave.Invoke(currentWaveNumber);
        }
        ResetPlayerPosition();
    }

    public void OnPlayerDead()
    {
        isDisable = true;
    }

    public void OnEnemyDeath()
    {
        spawnerAliveEnemies--;
        if (spawnerAliveEnemies == 0)
        {
            NextWave();
        }
    }

    [System.Serializable]
    public class Wave
    {
        public bool infinite;
        public int enemyCount;
        public float timeBetweenSpawns;

        public float enemySpeed;
        public int killPlayerCount;
        public int enemyHealth;
        public Color SkinColor;
    }
}