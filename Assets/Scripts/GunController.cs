using UnityEngine;
using System.Collections;

public class GunController : MonoBehaviour
{
    public GameObject primaryShotPrefab;
    float gunCooldown = 0.5f;
    public float bulletForce;
    bool canShoot = true;

    public void Shoot(Vector2 mouseDirection)
    {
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
