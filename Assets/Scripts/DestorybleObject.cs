using UnityEngine;

public class DestorybleObject : MonoBehaviour
{
    public float timeAddForDestruction;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            PlayerController playerController = collision.gameObject.GetComponent<PlayerController>();
            if(playerController.isBashing)
            {
                playerController.bashChargeTime += timeAddForDestruction;
                Destroy(gameObject);
            }
        }
    }
}
