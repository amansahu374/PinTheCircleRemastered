using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject bullet;
    public GameObject health;
    public Camera mainCam;
    public Transform spawnPoint;
    public ParticleSystem playerExplosionEffect;
    public GameObject playerUI;
    public GameObject menuUI;
    public GameObject pauseUI;
    public GameObject[] playerHealth;
    public TextMeshProUGUI[] score;

    [SerializeField] Boss m_boss;
    [SerializeField] Player m_player;

    private GameObject bulletObj;
    private int playerhealth = 0;
    private int[] playerScore = { 0,0};

    private bool canShoot = false;
    private bool hasCompletedRunning = false;
    private bool hasGameEnded = false;

    private const int HIT_PER_HEALTH = 1;
    private const int PLAYER_MAX_HEALTH = 3;

    void Start()
    {
        health.GetComponent<Health>().InitHealth(HIT_PER_HEALTH);
        AudioManager.instance.PlayMenuSound();
    }

    public void StartGame()
    {
        StartCoroutine(GameLoop());
        mainCam.GetComponent<Effects>().enabled = false;
        playerUI.SetActive(true);
        AudioManager.instance.PlayBGSound();
    }

    IEnumerator GameLoop()
    {
        canShoot = true;
        while (true)
        {
            yield return new WaitUntil(() => canShoot == true);

            if (hasGameEnded)
                yield break;

            playerUI.SetActive(true);
            //make the player run
            mainCam.enabled = true;
            m_player.SetWayPoint();
            AudioManager.instance.PlayWalkSound();
            m_player.HasCompletedRunning = HasCompletedRunning;
            yield return new WaitUntil(() => hasCompletedRunning == true);

            AudioManager.instance.StopWalkSound();
            //gun animation
            yield return new WaitForSeconds(2f);
            playerUI.SetActive(false);
            AudioManager.instance.PlayFireSound();
            InitBullet();

            canShoot = false;
            hasCompletedRunning = false;
        }
    }

    void HasCompletedRunning()
    {
        hasCompletedRunning = true;
    }

    void InitBullet()
    {
        mainCam.enabled = false;
        m_player.SetAnimatorState(Player.PlayerAllState.idle);

        bulletObj = Instantiate(bullet);

        bulletObj.transform.position = spawnPoint.position;
        bulletObj.GetComponent<Bullet>().act_method = BulletHit;
    }

    public void BulletHit(Vector3 other)
    {
        //walls
        if(other == Vector3.forward)
        {
            Destroy(bulletObj);
        }
        //self and boss body
        else if (other == Vector3.zero || other == Vector3.one)
        {
            bulletObj.transform.SetParent(m_boss.transform);
            bulletObj.GetComponent<Bullet>().enabled = false;
            bulletObj.GetComponentInChildren<Camera>().enabled = false;

            //self
            if (other == Vector3.zero)
            {
                Destroy(bulletObj);
                playerHealth[playerhealth].SetActive(false);
                playerhealth++;
                if (playerhealth >= PLAYER_MAX_HEALTH)
                {
                    playerExplosionEffect.transform.position = bulletObj.transform.position;
                    playerExplosionEffect.Play();
                    mainCam.enabled = true;
                    m_player.SetAnimatorState(Player.PlayerAllState.lose);
                    return;
                }
            }

            playerScore[0]++;
            if (playerScore[0] > 9)
            {
                playerScore[0] = 0;
                playerScore[1]++;
            }
            score[0].text = playerScore[0].ToString();
            score[1].text = playerScore[1].ToString();
        }
        //walls
        else if(other == Vector3.zero)
        {
            Destroy(bulletObj);
        }
        //boss face
        else
        {
            if (!m_boss.OnDamageTaken(other))
            {
                mainCam.enabled = true;
                m_player.SetAnimatorState(Player.PlayerAllState.win);
                StartCoroutine(GameEnded());
            }
        }
        canShoot = true;
    }

    IEnumerator GameEnded()
    {
        hasGameEnded = true;
        
        yield return null;
    }

    void Update()
    {
        if (bulletObj)
        {
            health.transform.LookAt(bulletObj.transform);
        }
        else
        {
            health.transform.LookAt(mainCam.transform);
        }

        if (Input.GetKeyDown(KeyCode.Escape) && !menuUI.activeInHierarchy)
        {
            pauseUI.SetActive(true);
            mainCam.GetComponent<Effects>().enabled = true;
            Time.timeScale = 0;
            AudioManager.instance.StopWalkSound();
        }
    }

    public void ResumeGame()
    {
        Time.timeScale = 1;
        mainCam.GetComponent<Effects>().enabled = false;
        
        if(!hasCompletedRunning)
            AudioManager.instance.PlayWalkSound();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
