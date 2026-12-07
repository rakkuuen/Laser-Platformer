using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    // On collision with player go to death 
    void OnTriggerEnter(Collider collider)
    {
        GameManager.Instance.Death();
    }
}
