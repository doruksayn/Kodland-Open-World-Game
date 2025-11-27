using UnityEngine;

public class rangedEnemy : Enemy
{
    public Weapon weapon;

    public float attackCooldown = 5f;
    private float cooldownTimer = 0f;

    private bool isAttacking = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    protected override void Awake()
    {
        base.Awake();
        animator.SetBool("isMelee", false);
        animator.SetBool("isRanged", true);
    }

    // Update is called once per frame
    public override void Update()
    {
        if (getHitTriggered)
        {
            return;
        }

        if (isAttacking)
        {
            return;
        }

        if (isDead)
            return;

        float distanceToPlayer = Vector3.Distance(player.position, transform.position);
        if (distanceToPlayer <= detectRange)
        {
            Vector3 lookDirection = (player.position - transform.position).normalized;
            lookDirection.y = 0;

            transform.rotation = Quaternion.LookRotation(lookDirection);

            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                soundEffects.PlayAttackSound();
                animator.SetTrigger("Attack");
                isAttacking = true;

                cooldownTimer = attackCooldown;
            }
        }
    }

    public void OnAttackShoot()
    {
        weapon.Fire();
    }

    public void OnAttackEnd()
    {
        isAttacking = false;
    }

    public void OnGetHitEnd()
    {
        getHitTriggered = false;
    }
}
