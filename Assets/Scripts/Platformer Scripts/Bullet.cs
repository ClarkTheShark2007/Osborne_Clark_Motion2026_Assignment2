using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifespan;
    public int layerInt;
    void Start()
    {
        //After lifespan seconds, this object will be destroyed
        Destroy(gameObject, lifespan);

    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        //Destorys the Bullet if hits specficied layer
        if(collision.collider.gameObject.layer == layerInt)
        {
            Debug.Log("Bullet collided");
            Destroy(gameObject);
        }

        
    }
}
