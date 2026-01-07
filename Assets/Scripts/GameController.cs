using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [SerializeField] int bonusWaveMultiplier;
    [SerializeField] int enemyShipWaveMultiplier;
    [SerializeField] int hazardCount;
    [SerializeField] int hazardCountIncreasePerLevel;
    [SerializeField] int maxHazards;
    [SerializeField] float minSpawnWait;
    [SerializeField] float spawnWait;
    [SerializeField] float spawnWaitDecreasePerLevel;
    [SerializeField] float startWait;
    [SerializeField] float waveWait;
    [SerializeField] GameObject player;
    [SerializeField] GameObject spawnContainer;
    [SerializeField] GameObject[] asteroids;
    [SerializeField] GameObject[] bonusPickups;
    [SerializeField] GameObject[] enemyShips;
    [SerializeField] GameObject[] playerShips;
    [SerializeField] PlayerController playerController;
    [SerializeField] Text levelText;
    [SerializeField] Text gameOverText;
    [SerializeField] Text scoreText;
    [SerializeField] Text shipDestroyedText;
    [SerializeField] Vector3 spawnLocation;

    public static int level;
    public static int remainingShips;
    public static int score;
    public static bool shipDestroyed = false;

    private bool gameOver = false;
    private Quaternion playerSpawnRot;
    private Vector3 playerSpawnPos;

    public bool HasBonusThisLevel { get; set; } = false;

    void Start()
    {
        gameOverText.text = string.Empty;
        shipDestroyedText.text = string.Empty;
        levelText.text = level.ToString();
		score = 0;
        level = 0;
        remainingShips = 2;
        playerSpawnPos = new Vector3();
        playerSpawnRot = Quaternion.identity;
		UpdateScore(0);
        UpdateLevel();
        Instantiate(player, playerSpawnPos, playerSpawnRot);
		StartCoroutine(SpawnWaves());
	}

	IEnumerator SpawnWaves()
	{
		yield return new WaitForSeconds (startWait);

		while (true)
        {
            // spawn bonuses
            if (level % bonusWaveMultiplier == 0)
            {
                if (!HasBonusThisLevel)
                {
                    SpawnBonusPickup();
                }
            }
            else if (level % bonusWaveMultiplier != 0)
            {
                HasBonusThisLevel = false;
            }

            //  spawn hazards
            for (int i = 0; i < hazardCount; i++)
            {
                SpawnHazard();

                if (shipDestroyed || gameOver) break;

                yield return new WaitForSeconds(spawnWait);
            }

            yield return new WaitForSeconds(waveWait / 2 + 1);

            // update level, re-instantiate ship, or end game
            if (gameOver)
            {
                DestroyRemainingSpawns();

                yield return new WaitForSeconds(waveWait);

                SceneManager.LoadScene("High Scores");
                break;
            }
            else
            {
                DestroyRemainingSpawns();

                yield return new WaitForSeconds(waveWait / 2);

                if (!shipDestroyed)
                {
                    UpdateLevel();
                }
                else
                {
                    InstantiateNewShip();
                }
            }
        }
    }

    public void UpdateScore(int newScoreValue)
    {
        score += newScoreValue;
        scoreText.text = "Score: " + score;
    }

    public void ShipDestroyed()
    {
        remainingShips--;
        shipDestroyed = true;
        HasBonusThisLevel = false;
        shipDestroyedText.text = "You have " + (remainingShips + 1) + " ship" + ((remainingShips + 1 == 1) ? string.Empty : "s") + " remaining!";
    }

    public void GameOver()
    {
        gameOverText.text = "You are TOAST!!!";
        gameOver = true;
    }

    public void UpdateLevel()
    {
        level++;
        levelText.text = "Wave: " + level;

        // increase enemy spawn rate and count
        if (level != 1)
        {
            if (spawnWait >= minSpawnWait)
            {
                spawnWait -= spawnWaitDecreasePerLevel;
            }

            if (hazardCount <= maxHazards)
            {
                hazardCount += hazardCountIncreasePerLevel;
            }
        }
    }

    void SpawnHazard()
    {
        int enemyShipCount = level / enemyShipWaveMultiplier;
        int currentEnemyShipCount = 0;

        List<GameObject> hazards = new();

        for (int i = 0; i < hazardCount; i++)
        {
            hazards.Add(asteroids[Random.Range(0, asteroids.Length)]);

            if (currentEnemyShipCount < enemyShipCount)
            {
                hazards.Add(enemyShips[Random.Range(0, enemyShips.Length)]);
                currentEnemyShipCount++;
                i++;
            }
        }

        Vector3 hazardSpawnPosition = new(Random.Range(-spawnLocation.x, spawnLocation.x), spawnLocation.y, spawnLocation.z);
        Instantiate(hazards[Random.Range(0, hazards.Count - 1)], hazardSpawnPosition, Quaternion.identity, spawnContainer.transform);
    }

    void SpawnBonusPickup()
    {
        playerController = FindFirstObjectByType<PlayerController>();

        if (playerController.HasFireRateBonus && playerController.HasGunsBonus && playerController.HasShieldBonus)
        {
            HasBonusThisLevel = true;
            return;
        }

        if (!playerController.HasGunsBonus)
        {
            if (Random.Range(0, 2) == 0)
            {
                InstantiateBonus("Extra Guns Pickup");
                return;
            }
        }

        if (!playerController.HasFireRateBonus)
        {
            if (Random.Range(0, 2) == 0)
            {
                InstantiateBonus("Fire Rate Pickup");
                return;
            }
        }

        if (!playerController.HasShieldBonus)
        {
            if (Random.Range(0, 2) == 0)
            {
                InstantiateBonus("Shield Pickup");
                return;
            }
        }
    }

    void InstantiateNewShip()
    {
        shipDestroyedText.text = string.Empty;
        Instantiate(player, playerSpawnPos, playerSpawnRot);
        playerShips[remainingShips].SetActive(false);
        shipDestroyed = false;
    }

    void InstantiateBonus(string bonusType)
    {
        GameObject bonusPickup = new();

        foreach (GameObject pickup in bonusPickups)
        {
            if (pickup.name == bonusType)
            {
                bonusPickup = pickup;
            }
        }

        Vector3 spawnPosition = new(Random.Range(-spawnLocation.x, spawnLocation.x), spawnLocation.y, spawnLocation.z);
        Instantiate(bonusPickup, spawnPosition, Quaternion.identity, spawnContainer.transform);
    }

    void DestroyRemainingSpawns()
    {
        foreach (Transform child in spawnContainer.transform)
        {
            Destroy(child.gameObject);
        }
    }
}
