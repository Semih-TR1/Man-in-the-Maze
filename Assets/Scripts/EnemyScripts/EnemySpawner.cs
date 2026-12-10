using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy & Spawn Limits")]
    [SerializeField] private GameObject[] enemyPrefabs; // Melee, Ranged, Stalker prefablarý
    [SerializeField] private int baseMaxEnemies = 5;    // Oyun baþýndaki maksimum düþman sayýsý
    [SerializeField] private int extraEnemiesPerNote = 1; // Toplanan her not baþýna eklenecek düþman limiti

    [Header("Timing & Distance")]
    [SerializeField] private float spawnInterval = 4f;    // Kaç saniyede bir yeni düþman doðsun
    [SerializeField] private float minSafeDistance = 12f; // Oyuncuya en az kaç birim uzakta doðsun

    private Transform[] spawnPoints;
    private Transform player;
    private List<GameObject> activeEnemies = new List<GameObject>();
    private float spawnTimer;

    private void Awake()
    {
        // Alt objelerdeki tüm spawn noktalarýný otomatik alýr
        spawnPoints = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            spawnPoints[i] = transform.GetChild(i);
        }
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        // Ýlk düþmanýn oyun baþlar baþlamaz beklemeden doðmasý için sayacý dolu baþlatýyoruz
        spawnTimer = spawnInterval;
    }

    private void Update()
    {

        if (GameManager.IsGameOver || player == null || GameManager.isGamePaused) return;
        if (spawnPoints.Length == 0 || enemyPrefabs.Length == 0) return;

        // Sahne içinde ölen/silinen düþmanlarý listeden temizle
        activeEnemies.RemoveAll(enemy => enemy == null);

        // Not sayýsýna göre güncel düþman kapasitesini hesapla (Örn: 5 + 2 not = 7 düþman)
        int currentMaxEnemies = baseMaxEnemies + (GameManager.CollectedNotes * extraEnemiesPerNote);

        // Haritada kapasitenin altýnda düþman varsa sayacý çalýþtýr
        if (activeEnemies.Count < currentMaxEnemies)
        {
            spawnTimer += Time.deltaTime;

            if (spawnTimer >= spawnInterval)
            {
                spawnTimer = 0f;
                SpawnSingleEnemy();
            }
        }
    }

    private void SpawnSingleEnemy()
    {
        Transform chosenPoint = GetValidSpawnPoint();
        if (chosenPoint == null) return;

        // Diziden rastgele bir düþman tipi seç
        GameObject randomPrefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        GameObject spawnedEnemy = Instantiate(randomPrefab, chosenPoint.position, chosenPoint.rotation);

        NavMeshAgent agent = spawnedEnemy.GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.Warp(chosenPoint.position);
        }

        activeEnemies.Add(spawnedEnemy);
    }

    private Transform GetValidSpawnPoint()
    {
        List<Transform> safeFromPlayer = new List<Transform>();
        List<Transform> completelyClear = new List<Transform>();

        foreach (Transform point in spawnPoints)
        {
            // 1. Kural: Oyuncunun dibinde olmasýn
            if (Vector3.Distance(point.position, player.position) >= minSafeDistance)
            {
                safeFromPlayer.Add(point);

                // 2. Kural: O noktada halihazýrda baþka bir düþman beklemiyor olsun
                if (!IsEnemyNearPoint(point.position, 3f))
                {
                    completelyClear.Add(point);
                }
            }
        }

        // Öncelik hem oyuncuya uzak hem de boþ olan noktalarda
        if (completelyClear.Count > 0)
        {
            return completelyClear[Random.Range(0, completelyClear.Count)];
        }

        // Tüm uzak noktalarda düþman varsa, sadece oyuncuya uzak olanlardan birini seç
        if (safeFromPlayer.Count > 0)
        {
            return safeFromPlayer[Random.Range(0, safeFromPlayer.Count)];
        }

        return null;
    }

    private bool IsEnemyNearPoint(Vector3 pointPos, float checkRadius)
    {
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null && Vector3.Distance(enemy.transform.position, pointPos) < checkRadius)
            {
                return true;
            }
        }
        return false;
    }
}