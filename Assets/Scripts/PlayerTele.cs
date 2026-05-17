using UnityEngine;

public class PlayerTele : MonoBehaviour
{
    private GameObject currentTeleport;


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (currentTeleport != null)
            {
                transform.position = currentTeleport.GetComponent<Teleport>().GetDistination().position;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Teleporter"))
        {
            currentTeleport = collision.gameObject; 
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Teleporter"))
        {
            if (collision.gameObject == currentTeleport)
            {
                currentTeleport = null;
            }
        }
    }
}
