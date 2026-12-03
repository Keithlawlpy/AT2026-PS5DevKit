using UnityEngine;
using System.Collections;
using StarterAssets;
using System;
using Unity.VisualScripting;

public class Respawn : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private float threshold;

    void Start()
    {
        
    }

    
    void Update()
    {


    }

    private void FixedUpdate()
    {
        if (transform.position.y < threshold)
        {
            RespawnPlayer();
        }
    }

    void RespawnPlayer()
    {
        transform.position = respawnPoint.position;

    }

}
