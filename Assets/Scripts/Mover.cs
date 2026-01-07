using UnityEngine;

public class Mover : MonoBehaviour 
{
	public float speed;

	void Start()
	{
		Rigidbody rigidBody = GetComponent<Rigidbody>();
		rigidBody.linearVelocity = transform.forward * speed;
	}
}
