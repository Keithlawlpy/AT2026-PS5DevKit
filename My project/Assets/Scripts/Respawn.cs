using UnityEngine;
using System.Collections;
using StarterAssets;
using System;

public class Respawn : MonoBehaviour
{
    private BoxCollider RespawnBox;
    [SerializeField] private Transform respawnPoint;
    private ThirdPersonController playerController;


    void Start()
    {

    }

    
    void Update()
    {


    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            playerController = other.GetComponent<ThirdPersonController>();
            if (playerController != null)
            {
                playerController.transform.position = respawnPoint.position;
            }

            Debug.Log("Player has entered the respawn area and has been moved to the respawn point.");
        }

    }
}
