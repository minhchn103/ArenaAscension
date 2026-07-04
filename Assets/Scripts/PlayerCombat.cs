using UnityEngine;
using System.Collections;

public class PlayerCombat : MonoBehaviour
{
    public Transform attackPoint;

    public float attackRange = 0.8f;

    public int damage = 50;

    public KeyCode attackKey = KeyCode.J;

    public float attackCooldown = 0.4f;

    private Animator anim;

    private bool canAttack = true;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(attackKey) && canAttack)
        {
            Attack();
        }
    }

    void Attack()
    {
        Debug.Log(gameObject.name + " Attack");

        if (attackPoint == null)
        {
            Debug.LogError("AttackPoint NULL");
            return;
        }

        anim.SetTrigger("Attack");

        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                attackPoint.position,
                attackRange
            );

        Debug.Log("Hits Found: " + hits.Length);

        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject == gameObject)
                continue;

            PlayerHealth hp =
                hit.GetComponent<PlayerHealth>();

            if (hp == null)
                continue;

            if (hp.currentHP <= 0)
                continue;

            hp.TakeDamage(damage);

            Debug.Log(
                gameObject.name +
                " hit " +
                hit.gameObject.name
            );
        }

        StartCoroutine(AttackCooldown());
    }

    IEnumerator AttackCooldown()
    {
        canAttack = false;

        yield return new WaitForSeconds(
            attackCooldown
        );

        canAttack = true;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            attackPoint.position,
            attackRange
        );
    }
}