using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttack01 : MonoBehaviour
{
    float attackCount = 10;
    float timeBetweenAttacks = 0.5f;
    float time;
    bool playerInRange;
    Collider triggerCollider;
    PlayerHealth01 playerHealth01;
    GameObject player;
    Animator anim;
    EnemyHealth01 enemyHealth01;


    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        playerHealth01 = player.GetComponent<PlayerHealth01>();
        anim = GetComponent<Animator>();
        enemyHealth01 = GetComponent<EnemyHealth01>();
    }

    private void Update()
    {
        time += Time.deltaTime;
            if(time > timeBetweenAttacks && playerInRange && enemyHealth01.currentHealth >= 0)
            {
                Attack(); 
            }
        if (playerHealth01.isDead)
        {
            anim.SetTrigger("PlayerDead");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject == player)
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if(other.gameObject == player)
        {
            playerInRange = false;
        }
    }

    void Attack()
    {
        if (!playerHealth01.isDead)
        {
            time = 0;
            playerHealth01.TakeDamage(attackCount);
        }
    }
}
