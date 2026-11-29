using UnityEngine;
using System.Collections;

public class playerHealth : MonoBehaviour
{

    //Script que serao desativados ao morrer(NAO SEI SE È O MELHOR JEITO DE FAZER ISSO MAS FUNCIONA)
    public playerMovement _playerMovement;
    public MeleeAttack meleeAttack;

    [SerializeField] public int health;

    [SerializeField] public int _healthMax = 10;

    [SerializeField] public int InvincibilityFlashes = 4;

    public PauseMenu PauseScript;
    public LifeBar lifeBar;

    private SpriteRenderer spriteRend;
    private Rigidbody2D rb;

    private Animator animator;

    public GameObject canvasDeath;


    void Start()
    {
        spriteRend = GetComponentInChildren<SpriteRenderer>();

        canvasDeath.SetActive(false);

        animator = GetComponentInChildren<Animator>();

        health = _healthMax;

        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection, float knockbackForce)
    {
        health -= damage;
        lifeBar.StartCoroutine(lifeBar.Flash());

        if (health <= 0)
        {
            Debug.Log("morreu de bolas");
            Die();
        }
        else
        {
            
            StartCoroutine(Invincibility());

            rb.linearVelocity = Vector2.zero;

            rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);

        }

    }

    private IEnumerator Invincibility()
    {
        // layer 7 = inimigo e layer 8 = player
        Physics2D.IgnoreLayerCollision(8, 7, true);
        animator.SetBool("GotHit", true);

        for (int i = 0; i < InvincibilityFlashes; i++)
        {
            spriteRend.color = new Color(0.9f, 0, 0, 1);
            yield return new WaitForSeconds(0.1f);
            spriteRend.color = new Color(1, 1, 1, 1);
            yield return new WaitForSeconds(0.1f);
        }

        animator.SetBool("GotHit", false);
        Physics2D.IgnoreLayerCollision(8, 7, false);
    }


    public void Heal(int HealAmount)
    {
        if (health >= _healthMax || health <= 0)
        {
            return;
        }
        else if (health < _healthMax)
        {
            health += HealAmount;
            if (health > _healthMax)
            {
                health = _healthMax;
            }
        }

    }

    private void Die()
    {
       
        _playerMovement.enabled = false;

        rb.linearVelocity = Vector2.zero;

        meleeAttack.enabled = false;

        animator.SetBool("IsDead", true);

        canvasDeath.SetActive(true);

        PauseScript.CanPause = false;
    }

    public void Revive()
    {
        _playerMovement.enabled = true;

        meleeAttack.enabled = true;

        animator.SetBool("IsDead", false);

        canvasDeath.SetActive(false);

        PauseScript.CanPause = true;
    }

}