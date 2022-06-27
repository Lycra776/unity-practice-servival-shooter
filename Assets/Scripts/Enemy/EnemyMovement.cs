using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;


public class EnemyMovement : MonoBehaviour
{
    Transform player;
    PlayerHealth01 playerHealth01;
    EnemyHealth01 enemyHealth01;
    NavMeshAgent nav;


    void Awake ()
    {
        player = GameObject.FindGameObjectWithTag ("Player").transform;
        playerHealth01 = player.GetComponent <PlayerHealth01> ();
        enemyHealth01 = GetComponent <EnemyHealth01> ();
        nav = GetComponent <NavMeshAgent> ();
    }


    void Update ()
    {
        if(enemyHealth01.currentHealth > 0 && playerHealth01.currentHealth > 0)
        {
            nav.SetDestination (player.position);
        }
        else
        {
            nav.enabled = false;
        }
    }
}
