using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooting01 : MonoBehaviour
{
    public int damagePerShoot = 20;
    public float timeBetweenShoot = 0.2f;
    public float maxDistance = 100f;

    public float timer = 0.2f;
    float effectsDisplayTime = 0.2f;
    Ray gunRay;
    RaycastHit gunHit;
    AudioSource gunSource;
    LineRenderer gunLine;
    Light gunLight;
    ParticleSystem gunParticle;
    EnemyHealth01 enemyHealth01;
    LayerMask shootMask;



    private void Awake()
    {
        shootMask = LayerMask.GetMask("Shootable");
        gunSource = GetComponent<AudioSource>();
        gunLine = GetComponent<LineRenderer>();
        gunLight = GetComponent<Light>();
        gunParticle = GetComponent<ParticleSystem>();
    }

    private void Update()
    {
        timer += Time.deltaTime;
        if(timer >= timeBetweenShoot && Input.GetButton("Fire1"))
        {
            Shoot();
        }
        if(timer > timeBetweenShoot * effectsDisplayTime)
        {
            DisableEffects();
        }
    }

    public void DisableEffects()
    {
        gunLight.enabled = false;
        gunLine.enabled = false;
    }

    void Shoot()
    {
        timer = 0f;

        gunParticle.Stop();
        gunParticle.Play();

        gunSource.Play();
        gunLight.enabled = true;

        gunLine.enabled = true;
        gunLine.SetPosition(0,transform.position);

        gunRay.origin = transform.position;
        gunRay.direction = transform.forward;

        if(Physics.Raycast(gunRay,out gunHit,maxDistance,shootMask))
        {
            enemyHealth01 = gunHit.collider.GetComponent<EnemyHealth01>();
            if(enemyHealth01 != null)
            {
                enemyHealth01.TakeDamage(damagePerShoot,gunHit.point);
            }
            gunLine.SetPosition(1,gunHit.point);
        }
        else
        {
            gunLine.SetPosition(1,transform.position + transform.forward * maxDistance);
        }
    }
}
