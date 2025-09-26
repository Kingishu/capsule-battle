using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;
using UnityEngine.Serialization;
using Quaternion = UnityEngine.Quaternion;
using Random = UnityEngine.Random;
using Vector2f = UnityEngine.Vector2;
using Vector3 = UnityEngine.Vector3;

public class MapGenerator : MonoBehaviour
{
    public List<Map> maps;
    public int mapIndex;
    
    public Transform tile;
    public Transform obstacle;
    public Transform navmeshFloor;
    public Transform mapFloor;
    public Transform navmeshPrefab;


    [Range(0, 1)] public float OutLinePercent;
    public Vector2f maxMapSize;


    public float tileSize;
    private List<Coord> allTileCoords;
    private Queue<Coord> shuffledTileCoords;
    private Queue<Coord> shuffledOpenTileCoords;
    private Transform[,] tileMap;
    
    private Map currentMap;

    private void Awake()
    {
        FindAnyObjectByType<Spawner>().OnNewWave += OnNewWave;
    }

    private void Start()
    {
    }

    void OnNewWave(int waveNumber)
    {
        mapIndex = waveNumber - 1;
        GeneratorMap();
    }

    [ContextMenu("Generate Map")]
    public void GeneratorMap()
    {
        currentMap=maps[mapIndex];
        tileMap=new Transform[currentMap.mapSize.x,currentMap.mapSize.y];
        System.Random prng = new System.Random(currentMap.seed+Random.Range(1,100000));
        allTileCoords = new List<Coord>();
        for (int x = 0; x < currentMap.mapSize.x; x++)
        {
            for (int y = 0; y < currentMap.mapSize.y; y++)
            {
                allTileCoords.Add(new Coord(x, y));
            }
        }

        shuffledTileCoords = new Queue<Coord>(Untility.Shuffle(allTileCoords.ToArray(),currentMap.seed+Random.Range(1,100000)
        ));

        string holderName = "Generator Map";
        Transform temp = transform.Find(holderName);
        if (temp != null)
        {
            DestroyImmediate(temp.gameObject);
        }

        Transform mapHolder = new GameObject("Generator Map").transform;
        mapHolder.SetParent(transform);

        for (int x = 0; x < currentMap.mapSize.x; x++)
        {
            for (int y = 0; y < currentMap.mapSize.y; y++)
            {
                Vector3 position = CoordToPosition(x, y);
                Transform newTile = Instantiate(tile, position, Quaternion.Euler(Vector3.right * 90), mapHolder);
                newTile.localScale = Vector3.one * (1 - OutLinePercent) * tileSize;
                tileMap[x, y] = newTile;
            }
        }


        bool[,] obstacleMap = new bool[(int)currentMap.mapSize.x, (int)currentMap.mapSize.y];

        int obstacleCount = (int)(currentMap.mapSize.x * currentMap.mapSize.y * currentMap.obstaclePercent);
        int currentObstacleCount = 0;
        
        List<Coord> openTileCoords = new List<Coord>(allTileCoords);
        
        for (int i = 0; i < obstacleCount; i++)
        {
            Coord randormCoord = GetRandomCoord();
            obstacleMap[randormCoord.x, randormCoord.y] = true;
            currentObstacleCount++;
            if (randormCoord != currentMap.MapCenter && mapIsFullyAccessible(obstacleMap, currentObstacleCount))
            {
                float obstacleHeight = Mathf.Lerp(currentMap.minObstacleHeight, currentMap.maxObstacleHeight,
                    (float)prng.NextDouble());
                
                Vector3 ObstaclePosition = CoordToPosition(randormCoord.x, randormCoord.y);
                Transform newObstacle =
                    Instantiate(obstacle, ObstaclePosition + Vector3.up * obstacleHeight/2f, Quaternion.identity,
                        mapHolder) as Transform;
                newObstacle.localScale = new Vector3((1 - OutLinePercent) * tileSize, obstacleHeight,
                    (1 - OutLinePercent) * tileSize);
                
                Renderer obstacleRenderer = newObstacle.GetComponent<Renderer>();
                Material obstacleMaterial = new Material(obstacleRenderer.sharedMaterial);
                
                float colorPencent = randormCoord.y /(float) currentMap.mapSize.y;
                obstacleMaterial.color =
                    Color.Lerp(currentMap.foreGroundColor, currentMap.backGroundColor, colorPencent); 
                obstacleRenderer.sharedMaterial=obstacleMaterial;
                openTileCoords.Remove(randormCoord);


            }
            else
            {
                obstacleMap[randormCoord.x, randormCoord.y] = false;
                currentObstacleCount--;
            }
        }
        
        shuffledOpenTileCoords = new Queue<Coord>(Untility.Shuffle(openTileCoords.ToArray(),currentMap.seed+Random.Range(1,100000)
        ));

        Transform maskLeft = Instantiate(navmeshPrefab, Vector3.left * (currentMap.mapSize.x + maxMapSize.x) / 4f * tileSize,
            Quaternion.identity, mapHolder) as Transform;
        maskLeft.localScale = new Vector3((maxMapSize.x - currentMap.mapSize.x) / 2f, 1, currentMap.mapSize.y) * tileSize;

        Transform maskRight = Instantiate(navmeshPrefab, Vector3.right * (currentMap.mapSize.x + maxMapSize.x) / 4f * tileSize,
            Quaternion.identity, mapHolder) as Transform;
        maskRight.localScale = new Vector3((maxMapSize.x - currentMap.mapSize.x) / 2f, 1, currentMap.mapSize.y) * tileSize;

        Transform maskUp = Instantiate(navmeshPrefab, Vector3.forward * (currentMap.mapSize.y + maxMapSize.y) / 4f * tileSize,
            Quaternion.identity, mapHolder) as Transform;
        maskUp.localScale = new Vector3(maxMapSize.x, 1, (maxMapSize.y - currentMap.mapSize.y) / 2f) * tileSize;

        Transform maskDown = Instantiate(navmeshPrefab, Vector3.back * (currentMap.mapSize.y + maxMapSize.y) / 4f * tileSize,
            Quaternion.identity, mapHolder) as Transform;
        maskDown.localScale = new Vector3(maxMapSize.x, 1, (maxMapSize.y - currentMap.mapSize.y) / 2f) * tileSize;

        navmeshFloor.localScale = new Vector3(maxMapSize.x, maxMapSize.y) * tileSize;
        mapFloor.localScale = new Vector3(currentMap.mapSize.x*tileSize,currentMap.mapSize.y*tileSize);
    }

    private bool mapIsFullyAccessible(bool[,] _obstacleMap, int _obstacleCount)
    {
        bool[,] mapFlags = new bool[_obstacleMap.GetLength(0), _obstacleMap.GetLength(1)];
        Queue<Coord> queue = new Queue<Coord>();
        queue.Enqueue(currentMap.MapCenter);
        mapFlags[currentMap.MapCenter.x, currentMap.MapCenter.y] = true;

        int accesssibleTileCount = 1;

        while (queue.Count > 0)
        {
            Coord tile = queue.Dequeue();
            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    int neighbourX = tile.x + x;
                    int neighbourY = tile.y + y;
                    if (x == 0 || y == 0)
                    {
                        if (neighbourX >= 0 && neighbourX < _obstacleMap.GetLength(0) && neighbourY >= 0 &&
                            neighbourY < _obstacleMap.GetLength(1))
                        {
                            if (!mapFlags[neighbourX, neighbourY] && !_obstacleMap[neighbourX, neighbourY])
                            {
                                mapFlags[neighbourX, neighbourY] = true;
                                accesssibleTileCount++;
                                queue.Enqueue(new Coord(neighbourX, neighbourY));
                            }
                        }
                    }
                }
            }
        }

        int targetAccessibleTileCount = ((int)currentMap.mapSize.x * (int)currentMap.mapSize.y) - _obstacleCount;
        return targetAccessibleTileCount == accesssibleTileCount;
    }

    public Vector3 CoordToPosition(int x, int y)
    {
        return new Vector3(-currentMap.mapSize.x / 2f + 0.5f + x, 0, -currentMap.mapSize.y / 2f + 0.5f + y) * tileSize;
    }

    public Transform GetTileFromPosition(Vector3 position)
    {
        int x=Mathf.RoundToInt(position.x/tileSize+(currentMap.mapSize.x-1)/2f);
        int y=Mathf.RoundToInt(position.z/tileSize+(currentMap.mapSize.y-1)/2f);
        x = Mathf.Clamp(x, 0, tileMap.GetLength(0)-1);
        y = Mathf.Clamp(y, 0, tileMap.GetLength(1)-1);
        
        return tileMap[x,y];
    }
    
    public Coord GetRandomCoord()
    {
        Coord randomCoord = shuffledTileCoords.Dequeue();
        shuffledTileCoords.Enqueue(randomCoord);
        return randomCoord;
    }

    public Transform GetRandomOpenTile()
    {
        Coord randomCoord = shuffledOpenTileCoords.Dequeue();
        shuffledOpenTileCoords.Enqueue(randomCoord);
        return tileMap[randomCoord.x, randomCoord.y];
    }

    [System.Serializable]
    public struct Coord
    {
        public int x;
        public int y;

        public Coord(int _x, int _y)
        {
            x = _x;
            y = _y;
        }

        public static bool operator ==(Coord a, Coord b)
        {
            return a.x == b.x && a.y == b.y;
        }

        public static bool operator !=(Coord a, Coord b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (!(obj is Coord))
            {
                return false;
            }
            Coord coord = (Coord)obj;
            return coord.x == this.x && coord.y == this.y;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(x, y);
        }
    }
    [System.Serializable]
    public class Map
    {
        public Coord mapSize;
        [Range(0, 1)] public float obstaclePercent;
        public int seed;
        public float minObstacleHeight;
        public float maxObstacleHeight;
        public Color foreGroundColor;
        public Color backGroundColor;

        public Coord MapCenter => new Coord(mapSize.x / 2, mapSize.y / 2);
    }
}