using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    public int Health = 3;
    public GameObject[] spikes;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter(Collision other)
    {
        if(gameObject.CompareTag("nSpike"))
        {
            if(other.gameObject.CompareTag("Player"))
            {
                Health -= 1;
                Debug.Log("Your health is now " + Health + ".");
            }
        }
    }
}
