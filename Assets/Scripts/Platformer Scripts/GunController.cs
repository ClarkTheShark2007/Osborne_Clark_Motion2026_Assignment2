using UnityEngine;
using System.Collections;

public class GunController : MonoBehaviour
{
    public GameObject primaryShotPrefab;
    public float gunCooldown;
    public float bulletForce;
    bool canShoot = true;

    public void Shoot(Vector2 mouseDirection)
    {
        //Called from OnShoot in PlayerController. Instantiates a Prefab based on the current mouse direction and starts a cooldown.
        if (canShoot)
        {
            GameObject bulletGB = Instantiate(primaryShotPrefab, transform.position, transform.rotation);
            Rigidbody2D bulletRB = bulletGB.GetComponent<Rigidbody2D>();

            bulletRB.AddForce(mouseDirection.normalized * bulletForce, ForceMode2D.Impulse);

            canShoot = false;
            StartCoroutine(Cooldown(gunCooldown));
        }
    }

    IEnumerator Cooldown(float cooldownTime)
    {
        yield return new WaitForSeconds(cooldownTime);
        canShoot = true;
    }
}
