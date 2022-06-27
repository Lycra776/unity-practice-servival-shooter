using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager01 : MonoBehaviour
{
    public PlayerHealth01 playerHealth01;
    public float restartTime = 5f;

    float Timer = 0;
    Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if(playerHealth01.currentHealth <= 0)
        {
            anim.SetTrigger("GameOver");
            Timer += Time.deltaTime;
        }
        if(Timer > restartTime)
        {
            SceneManager.GetActiveScene();
        }
    }

}
