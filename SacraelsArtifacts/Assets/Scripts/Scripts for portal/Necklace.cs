using UnityEngine;

public class Necklace : MonoBehaviour
{
    public GameManager gameManagerScript;

    public bool CanCollect = false;

    public GameObject InteractTxt;


    void Start()
    {
        GameObject gameManagerObject = GameObject.FindWithTag("GameManager");

        if (gameManagerObject != null)
        {
            gameManagerScript = gameManagerObject.GetComponent<GameManager>();
        }

        if (gameManagerScript.ColectedNecklace == true)
        {
            Destroy(gameObject);
        }
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && CanCollect == true)
        {
            Collect();
        }
    }

   
            
      

    public void Collect()
    {
        gameManagerScript.ColectedNecklace = true;

        Destroy(gameObject);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CanCollect = true;

            InteractTxt.SetActive(true);
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            CanCollect = false;

            InteractTxt.SetActive(false);
        }
    }
}
