using System.Collections;
using UnityEngine;

public class RoomBehavior : MonoBehaviour
{
    
    public float timer;
    public float spawnInterval;
    public Transform[] spawnPoints;
    public GameObject[] boundaries;
    public GameObject pedestal;
    public int scoreReward;

    public bool isFinal;


    
    float maxTime;
    float maxInterval;
    Coroutine hideTimerCoroutine;
    [SerializeField] bool isSpawn;
    [SerializeField] GameObject[] itemReward;
    [SerializeField] Transform[] rewardPoint;
    [SerializeField] AudioSource encounterFinish;
    float difficultyHealthMultiplier = 1f;
    public enum roomDifficult
    {
        Easy,
        Normal,
        Hard,
    }
    public roomDifficult rD;

    void Start()
    {
        SetDifficulty();
    }
    void Update()
    {
        if (isSpawn)
        {
            timer += Time.deltaTime;
            spawnInterval += Time.deltaTime;
            UIManager.instance.UpdateTimer(timer);
            if (timer <= maxTime)
            {
                if (spawnInterval >= maxInterval)
                {
                    SpawnEnemies();
                }
            }
            else
            {
                isSpawn = false;
                timer = 0f;
                UIManager.instance.timerTxt.text = "Encounter Finished";
                hideTimerCoroutine = StartCoroutine(HideTimerText());
                foreach (GameObject bound in boundaries)
                {
                    bound.SetActive(false);
                }
                ClearEnemies();
                encounterFinish.Play();
                RewardPlayer();
                if (isFinal)
                {
                    UIManager.instance.GameFinish();
                    Character player = FindFirstObjectByType<Character>();
                    if (player != null)
                    {
                        player.gameObject.SetActive(false);
                    }
                    else
                    {
                        Debug.LogWarning("Cannot deactivate the character because none was found.", this);
                    }
                }
            }

        }
    }

    public void RewardPlayer()
    {
        Character player = FindFirstObjectByType<Character>();
        if (player != null)
        {
             player.Heal(15);
        }
        else
        {
            Debug.LogWarning("Cannot heal the player because no Character was found.", this);
        }

        GameManager.instance.AddScore(scoreReward);
        if (itemReward == null || itemReward.Length == 0)
        {
            Debug.LogWarning("No reward prefabs are configured for this room.", this);
            return;
        }

        if (rewardPoint == null || rewardPoint.Length == 0)
        {
            Debug.LogWarning("No reward points are configured for this room.", this);
            return;
        }

        int rewardCount = rD == roomDifficult.Hard
            ? 2
            : rD == roomDifficult.Normal
                ? Random.Range(1, 3)
                : 1;
        GameObject rewardPrefab = itemReward[Random.Range(0, itemReward.Length)];
        if (rewardPrefab == null)
        {
            Debug.LogWarning("The selected reward prefab is not configured.", this);
            return;
        }

        for (int i = 0; i < rewardCount; i++)
        {
            Transform point = rewardPoint[i % rewardPoint.Length];
            if (point == null)
            {
                Debug.LogWarning("A reward point is not configured.", this);
                continue;
            }

            GameObject rewardToSpawn = i == 1
                ? itemReward[Random.Range(0, itemReward.Length)]
                : rewardPrefab;
            if (rewardToSpawn == null)
            {
                Debug.LogWarning("The selected reward prefab is not configured.", this);
                continue;
            }

            Instantiate(rewardToSpawn, point.position, point.rotation);
        }
    }

    public void StartEncounter()
    {
        if (hideTimerCoroutine != null)
        {
            StopCoroutine(hideTimerCoroutine);
            hideTimerCoroutine = null;
        }

        SetDifficulty();
        isSpawn = true;
        timer = 0f;
        spawnInterval = 0f;
        UIManager.instance.timerTxt.gameObject.SetActive(true);
        UIManager.instance.UpdateTimer(timer);
        foreach (GameObject bound in boundaries)
        {
            bound.SetActive(true);
        }
        pedestal.SetActive(false);
    }

    IEnumerator HideTimerText()
    {
        yield return new WaitForSeconds(2f);
        UIManager.instance.timerTxt.gameObject.SetActive(false);
        hideTimerCoroutine = null;
    }

    void SetDifficulty()
    {
       
        switch (rD)
        {
            case roomDifficult.Easy:
            maxTime = 45f;
            maxInterval = 3f;
            difficultyHealthMultiplier = 1f;
            scoreReward = 10;
            break;

            case roomDifficult.Normal:
            maxTime = 60f;
            maxInterval = 2f;
            difficultyHealthMultiplier = 1.2f;
            scoreReward = 25;
            break;

            case roomDifficult.Hard:
            maxTime = 75f;
            maxInterval = 1.5f;
            difficultyHealthMultiplier = 1.5f;
            scoreReward = 50;
            break;

            default:
            Debug.Log("No Difficulty");
            break;
        }

    }

    void SpawnEnemies()
    {
        Debug.Log("Enemy Spawn");
        spawnInterval = 0;
        RoomManager roomManager = RoomManager.instance;
        GameObject enemyPrefab = roomManager.enemies[Random.Range(0, roomManager.enemies.Length)];
        int pointIndex = Random.Range(0,spawnPoints.Length);
        Transform point = spawnPoints[pointIndex];

        for (int i = 0; i < roomManager.enemyPool.Count; i++)
        {
            GameObject pooledEnemy = roomManager.enemyPool[i];
            if (pooledEnemy == null || pooledEnemy.activeSelf)
            {
                continue;
            }

            Enemy enemy = pooledEnemy.GetComponent<Enemy>();
            if (enemy == null || !enemy.IsFromPrefab(enemyPrefab))
            {
                continue;
            }

            pooledEnemy.transform.SetPositionAndRotation(point.position, point.rotation);
            enemy.PrepareForSpawn(difficultyHealthMultiplier);
            pooledEnemy.SetActive(true);
            return;
        }

        GameObject spawnedEnemy = Instantiate(enemyPrefab, point.position, point.rotation);
        Enemy spawnedEnemyComponent = spawnedEnemy.GetComponent<Enemy>();
        if (spawnedEnemyComponent != null)
        {
            spawnedEnemyComponent.SetPoolPrefab(enemyPrefab);
            spawnedEnemyComponent.PrepareForSpawn(difficultyHealthMultiplier);
        }

        roomManager.enemyPool.Add(spawnedEnemy);
    }

    void ClearEnemies()
    {
        foreach (GameObject enemy in RoomManager.instance.enemyPool)
        {
            if (enemy != null)
            {
                enemy.SetActive(false);
            }
        }
    }


    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            RoomManager.instance.EnterRoom(gameObject);

        }
    }

    public void SetEasy()
    {
        rD = roomDifficult.Easy;
        StartEncounter();
    }
    public void SetNormal()
    {
        rD = roomDifficult.Normal;
        StartEncounter();
    }
    public void SetHard()
    {
        rD = roomDifficult.Hard;
        StartEncounter();
    }
}
