using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth01 : MonoBehaviour
{
    public Slider healthSlider;
    public Image damageImage;
    public AudioClip deathSound;
    public float currentHealth;
    public Color flashColor = new Color (1f, 0f, 0f,0.3f);
    public bool isDead;

    AudioSource playerAudio;
    Animator anim;
    float startHealth = 100;
    float flashSpeed = 5f;
    bool isDamage;
    PlayerMovement playerMovement;
    PlayerShooting01 playerShooting01;

    private void Awake()
    {
        playerAudio = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();
        currentHealth = startHealth;
        playerMovement = GetComponent<PlayerMovement>();
        playerShooting01 = GetComponentInChildren<PlayerShooting01>();
    }
    private void Update()
    {
        if (isDamage)
        {
            damageImage.color = flashColor;
        }
        else
        {
            damageImage.color = Color.Lerp(damageImage.color, Color.clear, flashSpeed * Time.deltaTime);
        }
        isDamage = false;
    }

    public void TakeDamage(float count)
    {
        isDamage = true;
        currentHealth -= count;
        healthSlider.value = currentHealth;
        playerAudio.Play();
        if( !isDead && currentHealth <= 0)
        {
            Death();
        }
    }

    void Death()
    {
        isDead = true;
        playerMovement.enabled = false;
        playerAudio.clip = deathSound;
        playerAudio.Play();
        anim.SetTrigger("Die");
        playerShooting01.DisableEffects();
        playerShooting01.enabled = false;
    }
}
