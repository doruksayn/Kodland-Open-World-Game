using System.Collections;
using UnityEditor.Timeline.Actions;
using UnityEngine;

public class soundEffects : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public AudioSource audioSource;

    public AudioClip footstepSound;
    public AudioClip attackSound;
    public AudioClip deathSound;

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        HandleFootstepSound();
    }

    void HandleFootstepSound()
    {
        bool isRunning = animator.GetBool("isRunning");
        bool isDead = animator.GetBool("isDead");

        if (isRunning)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.volume = 1f;
                audioSource.clip = footstepSound;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource.isPlaying && (audioSource.clip == footstepSound))
            {
                audioSource.Stop();
            }
        }
    }

    public void PlayAttackSound()
    {
        audioSource.loop = false;
        audioSource.clip = attackSound;
        audioSource.volume = 0.3f;
        audioSource.Play();
    }

    public void PlayDeathSound()
    {
        audioSource.loop = false;
        audioSource.clip = deathSound;
        audioSource.volume = 0.3f;
        audioSource.Play();
    }

    public void PlayAttackSoundDelayed(float delay)
    {
        StartCoroutine(PlayAttackDelayedCoroutine(delay));
    }

    private IEnumerator PlayAttackDelayedCoroutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        PlayAttackSound();
    }
}
