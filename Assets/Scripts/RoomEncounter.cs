using System.Collections.Generic;
using UnityEngine;

public class RoomEncounter : MonoBehaviour
{
    //Enemy prefabs that can spawn in this room
    public GameObject[] enemyPrefabs;

    //Possible enemy spawn locations
    public Transform[] spawnPoints;

    //Minimum and maximum number of enemies
    public int minEnemies = 1;
    public int maxEnemies = 5;

    //Blocks the doorway during combat
    public GameObject[] exitBlockers;

    //Prevents the encounter from starting more than once
    private bool encounterStarted = false;
    private bool encounterCleared = false;

    //Tracks the enemies spawned during the encounter
    private List<GameObject> spawnedEnemies = new List<GameObject>();

    //Ensures the doorways are open when the game starts
    private void Start()
    {
        UnlockExits();
    }

    //Checks whether all enemies have been defeated
    private void Update()
    {
        if (!encounterStarted || encounterCleared)
        {
            return;
        }

        //Removes all destroyed enemies from the list
        spawnedEnemies.RemoveAll(enemy => enemy == null);

        //Completes the encoutner when no enemies remain
        if (spawnedEnemies.Count == 0)
        {
            CompleteEncounter();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player") || encounterStarted)
        {
            return;
        }

        StartEncounter();
    }

    //Starts the encounter when the player enteres the room
    private void StartEncounter()
    {
        encounterStarted = true;

        spawnEnemies();

        if (spawnedEnemies.Count > 0)
        {
            LockExits();
        }
        else
        {
            CompleteEncounter();
        }
    }

    //Spawns a random number of enemies in specific locations
    private void spawnEnemies()
    {
        int enemyCount = Random.Range(minEnemies, maxEnemies +1);

        List<Transform> availableSpawnPoints = new List<Transform>(spawnPoints);

        enemyCount = Mathf.Min(enemyCount, availableSpawnPoints.Count);

        for (int i = 0; i < enemyCount; i++)
        {
            //Selects a random spawn point
            int spawnIndex = Random.Range(0, availableSpawnPoints.Count);

            Transform spawnPoint = availableSpawnPoints[spawnIndex];

            //Prevents the same spawn point being used twice
            availableSpawnPoints.RemoveAt(spawnIndex);

            //Selects a random enemy prefab
            int enemyIndex = Random.Range(0, enemyPrefabs.Length);

            GameObject enemy = Instantiate(enemyPrefabs[enemyIndex], spawnPoint.position, Quaternion.identity);

            //Adds the enemy to the enoucnter lsit
            spawnedEnemies.Add(enemy);
        }

        Debug.Log("Room encounter started, enemies spawned:" + enemyCount);
    }

    //Blocks all assigned exits during combat
    private void LockExits()
    {
        foreach (GameObject blocker in exitBlockers)
        {
            blocker.SetActive(true);
        }

        Debug.Log("Room exits locked");
    }

    //Opens all assigned exits
    private void UnlockExits()
    {
        foreach (GameObject blocker in exitBlockers)
        {
            blocker.SetActive(false);
        }
    }

    //Completes the encounter and unlocked the exits
    private void CompleteEncounter()
    {
        encounterCleared = true;

        UnlockExits();

        Debug.Log("Room cleared, exits unlcoked");
    }
}
