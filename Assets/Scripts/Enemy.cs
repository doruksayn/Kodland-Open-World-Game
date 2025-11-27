using System;
using UnityEngine;
using UnityEngine.XR;

public class Enemy : MonoBehaviour
{
    public int maxHealth = 100;
    public int health;
    public float detectRange = 10.0f;
    public Transform player;
    public Animator animator;
    public soundEffects soundEffects;

    public static int killCount = 0;

    protected bool isDead = false;
    protected bool getHitTriggered = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    public virtual void Update()
    {
        HandleMovement();
    }

    protected virtual void HandleMovement() { }

    public virtual void TakeDamage(int damage)
    {
        if (isDead)
            return;

        health -= damage;

        Debug.Log("Enemy Health: " + health);
        if (health <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("getHit");
            getHitTriggered = true;
        }
    }

    protected virtual void Die()
    {
        isDead = true;
        animator.applyRootMotion = true;
        soundEffects.PlayDeathSound();
        animator.SetBool("isDead", true);
        animator.SetBool("isRunning", false);
        killCount++;
        Debug.Log("Enemy killed. Total kills: " + killCount);
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
