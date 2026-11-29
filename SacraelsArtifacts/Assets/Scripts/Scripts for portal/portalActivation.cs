using System.Collections;
using UnityEngine;

public class portalActivation : MonoBehaviour
{
    public GameManager gameManagerScript;

    public bool CanCollect = false;

    public bool AlredyOpened = false;

    public GameObject InteractTxt;

    public GameObject CanvasWhenYouHave;

    public GameObject CanvasWhenYouDoNotHave;

    public GameObject Portal;

    public GameObject PortalCrying;

    public GameObject PortalDefault;


    void Start()
    {
        Portal.SetActive(false);

        PortalCrying.SetActive(false);

        PortalDefault.SetActive(true);

        GameObject gameManagerObject = GameObject.FindWithTag("GameManager");

        if (gameManagerObject != null)
        {
            gameManagerScript = gameManagerObject.GetComponent<GameManager>();
        }

    }
    void Update()
    {
        if (CanCollect == true)
        {
            VerifyCollect();
        }
    }

    public void VerifyCollect()
    {
        if (Input.GetKeyDown(KeyCode.E) & AlredyOpened == false)
        {
            if(gameManagerScript.ColectedNecklace == true)
            {
                StartCoroutine(OpenPortal());
            
            }
            else
            {
                Fail();
            }
                
        }
    }

    

    public IEnumerator OpenPortal()
    {
        AlredyOpened = true;

        PortalCrying.SetActive(true);

        PortalDefault.SetActive(false);

        yield return new WaitForSeconds(2f);

        Portal.SetActive(true);

        yield return new WaitForSeconds(3f);

        CanvasWhenYouHave.SetActive(true);
    }

    public void Fail()
    {
        CanvasWhenYouDoNotHave.SetActive(true);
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

            CanvasWhenYouDoNotHave.SetActive(false);

            CanvasWhenYouHave.SetActive(false);
        }
    }
}
