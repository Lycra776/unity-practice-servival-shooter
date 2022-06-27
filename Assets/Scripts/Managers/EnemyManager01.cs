using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager01 : MonoBehaviour
{
    public GameObject enemy;
    public Transform[] enemyCreatePos;
    public PlayerHealth01 playerHealth01;
    public float repeatTime = 3f;


    private void Start()
    {
        InvokeRepeating("EnemyCreate", repeatTime, repeatTime);
    }

    void EnemyCreate()
    {
        if (playerHealth01.currentHealth <= 0)
        {
            return;
        }
        int enemyPosIndex = Random.Range(0, enemyCreatePos.Length);
        Instantiate(enemy, enemyCreatePos[enemyPosIndex].position, enemyCreatePos[enemyPosIndex].rotation);
    }
}
