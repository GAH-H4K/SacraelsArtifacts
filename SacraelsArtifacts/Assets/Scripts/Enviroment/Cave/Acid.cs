using UnityEngine;
using System.Collections;

public class Acid : MonoBehaviour
{

    public playerHealth player;

    public void Start()
    {
        StartCoroutine(FindPlayer());

    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (player != null)
        {
            Vector2 knockbackDirection = (collision.transform.position - transform.position).normalized;
            float knockbackForce = 5f;
            player.TakeDamage(20, knockbackDirection, knockbackForce);
        }
    }

    IEnumerator FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.GetComponent<playerHealth>();
        }

        yield return null;
    }
}
