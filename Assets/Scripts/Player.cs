using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;

public class Player : MonoBehaviour
{
    public Transform[] waypoints;
    public Transform currentWaypoint;
    public Transform boss;
    public GameObject gun;

    NavMeshAgent agent;
    Animator playerAnim;

    float speed = 5;
    public Action HasCompletedRunning;
    int lastIndex = 0;
    private bool gameStarted = false;

    public enum PlayerAllState
    {
        idle,
        run,
        aim,
        win,
        lose
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        playerAnim = GetComponent<Animator>();
        StartCoroutine(PlayRandomIdleAnim());
        gun.SetActive(false);
    }
    public void SetWayPoint()
    {
        gameStarted = true;
        playerAnim.SetTrigger("gameStart");
        gun.SetActive(false);

        var index = UnityEngine.Random.Range(0, waypoints.Length);

        while(lastIndex == index)
        {
            index = UnityEngine.Random.Range(0, waypoints.Length);
        }
        currentWaypoint = waypoints[index];

        agent.SetDestination(currentWaypoint.position);
        lastIndex = index;
        SetAnimatorState(PlayerAllState.run);
    }

    IEnumerator PlayRandomIdleAnim()
    {
        while (!gameStarted)
        {
            var index = UnityEngine.Random.Range(1, 3);
            playerAnim.SetTrigger("anim" + index);

            yield return new WaitForSeconds(8f);
        }
    }

    void Update()
    {
        if (agent.hasPath && agent.remainingDistance < 0.5f)
        {
            SetAnimatorState(PlayerAllState.aim);
            var targetRotation = Quaternion.LookRotation(boss.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, speed * Time.deltaTime);
            gun.SetActive(true);
            HasCompletedRunning();
        }
    }


    public void SetAnimatorState(PlayerAllState state)
    {
        playerAnim.SetBool("idle", false);
        playerAnim.SetBool("run", false);
        playerAnim.SetBool("aim", false);
        playerAnim.SetBool("win", false);
        playerAnim.SetBool("lose", false);

        playerAnim.SetBool(state.ToString(), true);
    }
}
