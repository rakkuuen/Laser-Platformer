using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics;

public class DeathBox : MonoBehaviour
{
    private PlayerMove player;
    // On collision player death
    void Start()
    {
        player = FindObjectOfType<PlayerMove>();
    }
    private void OnTriggerEnter(Collider col)
    {
        if (col.gameObject == player.gameObject)
        {
            GameManager.Instance.Death();
        }
    }
}
