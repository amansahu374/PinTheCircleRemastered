using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss : MonoBehaviour
{
    [SerializeField]float timeToRotate = 4f;
    [SerializeField]float rotationAngle = 180;
    
    [SerializeField]Health m_health;
    [SerializeField]ParticleSystem bossHitEffect;
    [SerializeField]ParticleSystem bossExplosionEffect;

    Vector3 toRotation = Vector3.zero;


    IEnumerator Start()
    {
        while (true)
        {
            toRotation = Random.rotation.eulerAngles;
            yield return new WaitForSeconds(timeToRotate);
        }
    }

    private void Update()
    {
        transform.Rotate(toRotation, rotationAngle * Time.deltaTime);
    }

    public bool OnDamageTaken(Vector3 other)
    {
        rotationAngle += 25;
        timeToRotate -= 0.25f;

        if (m_health.OnDamageTaken())
        {
            bossExplosionEffect.Play();
            gameObject.SetActive(false);
            return false;
        }
        else
        {
            bossHitEffect.transform.position = other;
            bossHitEffect.Play();
        }
        return true;
    }
}
