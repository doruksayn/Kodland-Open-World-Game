using UnityEngine;

public class meleeEnemy : Enemy
{
    public float movementSpeed = 3.0f;
    public float attackRange = 1.5f;

    private bool isAttacking = false;

    protected override void Awake()
    {
        base.Awake();
        animator.SetBool("isMelee", true);
        animator.SetBool("isRanged", false);
    }

    protected override void HandleMovement()
    {
        if (getHitTriggered)
        {
            return;
        }

        if (isAttacking)
        {
            animator.SetBool("isRunning", false);
            return;
        }

        if (isDead)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectRange)
        {
            Vector3 direction = player.position - transform.position;
            direction.y = 0;

            transform.rotation = Quaternion.LookRotation(direction);
            if (distance > attackRange)
            {
                transform.position += direction.normalized * movementSpeed * Time.deltaTime;
                animator.applyRootMotion = false;
                animator.SetBool("isRunning", true);
            }
            else
            {
                animator.SetBool("isRunning", false);
                animator.applyRootMotion = true;
                soundEffects.PlayAttackSoundDelayed(1.5f);
                animator.SetTrigger("Attack");
                isAttacking = true;
            }
        }
        else
        {
            animator.SetBool("isRunning", false);
        }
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
