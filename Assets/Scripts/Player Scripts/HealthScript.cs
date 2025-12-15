using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class HealthScript : MonoBehaviour
{

    private EnemyAnimator enemyAnim;
    private NavMeshAgent navAgent;
    private EnemyController enemyController;

    public float health = 100f;

    public bool isPlayer, isBoar, isCannibal;

    private bool isDead;

    private EnemyAudio enemyAudio;

    private PlayerStats playerStats;

    void Awake()
    {
        // If the EnemyAnimator or EnemyController is on a child, try GetComponentInChildren
        if (isBoar || isCannibal)
        {
            enemyAnim = GetComponent<EnemyAnimator>();
            enemyController = GetComponent<EnemyController>();
            navAgent = GetComponent<NavMeshAgent>();

            // get enemy audio
            enemyAudio = GetComponentInChildren<EnemyAudio>();
        }

        if (isPlayer)
        {
            playerStats = GetComponent<PlayerStats>();
        }
    }

    public void ApplyDamage(float damage)
    {
        // if we died don't execute the rest of the code
        if (isDead)
            return;

        health -= damage;

        if (isPlayer)
        {
            // show the stats(display the health UI value)
            if (playerStats != null)
                playerStats.DisplayHealthStats(health);
            else
                Debug.LogWarning("[HealthScript] playerStats is null on " + gameObject.name);
        }

        if (isBoar || isCannibal)
        {
            // guard against null enemyController
            if (enemyController != null)
            {
                if (enemyController.Enemy_State == EnemyState.PATROL)
                {
                    enemyController.chase_Distance = 50f;
                }
            }
        }

        if (health <= 0f)
        {
            PlayerDied();
            isDead = true;
        }
    }

    void PlayerDied()
    {
        if (isCannibal)
        {
            GetComponent<Animator>().enabled = false;
            GetComponent<BoxCollider>().isTrigger = false;
            GetComponent<Rigidbody>().AddTorque(-transform.forward * 5f);

            enemyController.enabled = false;
            navAgent.enabled = false;
            enemyAnim.enabled = false;

            StartCoroutine(DeadSound());

            // EnemyManager spawn more enemies
            // EnemyManager.instance.EnemyDied(true);
        }

        if (isBoar)
        {
            navAgent.velocity = Vector3.zero;
            navAgent.isStopped = true;
            enemyController.enabled = false;

            enemyAnim.Dead();

            StartCoroutine(DeadSound());

            // EnemyManager spawn more enemies
            // EnemyManager.instance.EnemyDied(false);
        }

        if (isPlayer)
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag(Tags.ENEMY_TAG);

            for (int i = 0; i < enemies.Length; i++)
            {
                var ec = enemies[i].GetComponent<EnemyController>();
                if (ec != null)
                    ec.enabled = false;
            }

            // call enemy manager to stop spawning enemies
            // EnemyManager.instance.StopSpawning();

            var pm = GetComponent<PlayerMovement>();
            if (pm != null) pm.enabled = false;

            var pa = GetComponent<PlayerAttack>();
            if (pa != null) pa.enabled = false;

            var wm = GetComponent<WeaponManager>();
            if (wm != null && wm.GetCurrentSelectedWeapon() != null)
                wm.GetCurrentSelectedWeapon().gameObject.SetActive(false);
        }

        if (tag == Tags.PLAYER_TAG)
        {
            Invoke("RestartGame", 3f);
        }
        else
        {
            Invoke("TurnOffGameObject", 3f);
        }
    }

    void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }

    void TurnOffGameObject()
    {
        gameObject.SetActive(false);
    }

    IEnumerator DeadSound()
    {
        yield return new WaitForSeconds(0.3f);

        if (enemyAudio != null)
            enemyAudio.PlayDeadSound();
    }
}
