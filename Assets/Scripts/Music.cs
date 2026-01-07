using UnityEngine;

public class Music : MonoBehaviour 
{
    public static Music Instance { get; private set; }

	void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            Debug.Log("Duplicate Music class singleton destroyed.");
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
}
