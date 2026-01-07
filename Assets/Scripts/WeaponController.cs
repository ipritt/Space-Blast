using UnityEngine;

public class WeaponController : MonoBehaviour 
{
	[SerializeField] GameObject shot;
    [SerializeField] Transform shotSpawn;
    [SerializeField] float fireRate;
    [SerializeField] float delay;

	private AudioSource audioSource;

	void Start () 
	{
		audioSource = GetComponent<AudioSource>();
		InvokeRepeating("Fire", delay, fireRate);
	}

	void Fire()
	{
		Instantiate(shot, shotSpawn.position, shotSpawn.rotation);
		audioSource.Play();
	}
}
