using System.Collections.Generic;
using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    public static NoteSpawner Instance { get; private set; }

    [SerializeField] private GameObject notePrefab;

    private List<Transform> spawnPoints = new List<Transform>();
    private Transform lastSpawnPoint;

    private void Awake()
    {
        Instance = this;

        for (int i = 0; i < transform.childCount; i++)
        {
            spawnPoints.Add(transform.GetChild(i));
        }
    }

    private void Start()
    {
        // Oyun baþlar baþlamaz haritaya ilk notu koyar
        SpawnNextNote();
    }

    public void SpawnNextNote()
    {
        if (notePrefab == null || spawnPoints.Count == 0) return;

        List<Transform> validPoints = new List<Transform>(spawnPoints);

        // Havuzda birden fazla nokta varsa, bir önceki notun doðduðu noktayý çýkar
        if (validPoints.Count > 1 && lastSpawnPoint != null)
        {
            validPoints.Remove(lastSpawnPoint);
        }

        Transform chosenPoint = validPoints[Random.Range(0, validPoints.Count)];
        lastSpawnPoint = chosenPoint;

        Instantiate(notePrefab, chosenPoint.position, chosenPoint.rotation);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        for (int i = 0; i < transform.childCount; i++)
        {
            Transform child = transform.GetChild(i);
            Gizmos.DrawSphere(child.position, 0.15f);
            Gizmos.DrawRay(child.position, child.forward * 0.6f);
        }
    }
}