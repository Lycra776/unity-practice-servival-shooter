using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyHealth01 : MonoBehaviour
{
    public float startHealth = 100;
    public float currentHealth;
    public AudioClip deathClip;
    public float sinkSpeed = 2.5f;
    public int scoreValue = 10;

    ParticleSystem hitParticles;
    Animator anim;
    CapsuleCollider capsuleCollider;
    AudioSource enemySource;
    bool isDead;
    bool isSinking;

    private void Awake()
    {
        anim = GetComponent<Animator>(); 
        capsuleCollider = GetComponent<CapsuleCollider>();
        enemySource = GetComponent<AudioSource>();
        hitParticles = GetComponentInChildren<ParticleSystem>();
        currentHealth = startHealth;
    }

    private void Update()
    {
        if (isSinking)
        {
            transform.Translate(-Vector3.up * sinkSpeed * Time.deltaTime);
        }
    }

    public void TakeDamage(float count,Vector3 hitPoint)
    {
        if (!isDead)
        {
            enemySource.Play();
            currentHealth -= count;
            hitParticles.transform.position = hitPoint;
            hitParticles.Play();
            if (currentHealth <= 0)
            {
                Death();
            }
        }
    }

    void Death()
    {
        isDead = true;
        capsuleCollider.isTrigger = true;
        anim.SetTrigger("Dead");
        enemySource.clip = deathClip;
        enemySource.Play();
    }

    public void StartSink()
    {
        GetComponent<NavMeshAgent>().enabled = false;
        GetComponent<Rigidbody>().isKinematic = true;
        isSinking = true;
        ScoreManager01.score += scoreValue;
        Destroy(gameObject,2f);
    }
}
