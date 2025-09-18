using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    GameObject player;
    Vector3 offset;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        if(player != null)
        {
            offset = transform.position - player.transform.position;
        } else {
            Debug.LogError("Player not found!");
        }
    }
    void Update()
    {
        if(!LevelManager.isGameOver && player != null)
        {
            transform.position = player.transform.position + offset;
        }
    }
}
