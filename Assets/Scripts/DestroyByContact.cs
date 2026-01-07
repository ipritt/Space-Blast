using UnityEngine;

public class DestroyByContact : MonoBehaviour 
{
	public GameObject explosion;
	public GameObject playerExplosion;
	public int scoreValue;

	private GameController gameController;
	private PlayerController playerController;

	void Start()
    {
        gameController = FindFirstObjectByType<GameController>();
        playerController = FindFirstObjectByType<PlayerController>();
    }

	void OnTriggerEnter(Collider other)
	{
		if(other.CompareTag("Enemy") || other.CompareTag("Boundary")) return;

		if (other.CompareTag("Player Bolt"))
		{
			Destroy(other.gameObject);

            if (this.CompareTag("Bonus Pickup")) return;
        }

        if (explosion != null)
        {
            Instantiate(explosion, transform.position, transform.rotation);
        }

        if (other.CompareTag("Player"))
        {
            if (this.CompareTag("Bonus Pickup"))
            {
                playerController.ApplyBonus(this.gameObject.name);
                gameController.HasBonusThisLevel = true;
                return;
            }
            else
            {
                playerController.DamageShip();

                if (playerController.CurrentShipHealth <= 0)
                {
                    Instantiate(playerExplosion, other.transform.position, other.transform.rotation);

                    if (GameController.remainingShips > 0)
                    {
                        gameController.ShipDestroyed();
                    }
                    else
                    {
                        gameController.GameOver();
                    }

                    Destroy(other.gameObject);
                }
            }
        }
		else
        {
            gameController.UpdateScore(scoreValue);
        }

		Destroy(gameObject);
	}
}
