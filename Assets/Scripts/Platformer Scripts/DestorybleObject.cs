using UnityEngine;

public class DestorybleObject : MonoBehaviour
{
    public float timeAddForDestruction;
    void OnCollisionEnter2D(Collision2D collision)
    {
        //Destorys this object if the player collides with the object and is bashing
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

    void OnCollisionStay2D(Collision2D collision)
    {
        //Destorys this object if the player has already collided with and then decides to bash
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
