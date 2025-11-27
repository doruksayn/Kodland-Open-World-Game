using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;

    private CharacterController characterController;
    private Animator animator;
    private bool isAttacking = false;

    public Weapon weapon;

    public soundEffects soundEffects;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (weapon == null)
            Debug.LogError("WEAPON ASSIGNED DEĞİL!!!");
    }

    // Update is called once per frame
    void Update()
    {
        Move();

        if (Input.GetMouseButtonDown(0) && !isAttacking)
        {
            soundEffects.PlayAttackSound();
            animator.SetTrigger("Attack");
            isAttacking = true;
        }
    }

    void Move()
    {
        if (isAttacking)
        {
            animator.SetBool("isRunning", false);
            return;
        }

        if (
            soundEffects.audioSource.isPlaying
            && soundEffects.audioSource.clip == soundEffects.attackSound
        )
        {
            soundEffects.audioSource.Stop();
        }

        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 input = new Vector3(horizontal, 0, vertical);

        if (input.sqrMagnitude < 0.01f)
        {
            if (animator != null)
                animator.SetBool("isRunning", false);
            return;
        }
        else
        {
            if (animator != null)
                animator.SetBool("isRunning", true);
        }

        Vector3 camForward = Camera.main.transform.forward;
        camForward.y = 0;
        Vector3 camRight = Camera.main.transform.right;
        camRight.y = 0;

        Vector3 moveDir = (
            camForward.normalized * vertical + camRight.normalized * horizontal
        ).normalized;

        Quaternion targetRot = Quaternion.LookRotation(moveDir);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            rotationSpeed * Time.deltaTime
        );

        characterController.Move(moveDir * moveSpeed * Time.deltaTime);
    }

    public void OnAttackEnd()
    {
        isAttacking = false;
    }

    public void OnAttackShoot()
    {
        weapon.Fire();
    }
}
