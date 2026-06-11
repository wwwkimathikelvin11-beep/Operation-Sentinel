using UnityEngine;

public class Weapon : MonoBehaviour
{
    public Camera fpsCamera;
    public float range = 100f;
    public int damage = 25;
    public float fireRate = 0.15f;

    private float nextFire;

    void Update()
    {
        if (Input.GetButton("Fire1") &&
            Time.time >= nextFire)
        {
            nextFire = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        RaycastHit hit;

        if (Physics.Raycast(
            fpsCamera.transform.position,
            fpsCamera.transform.forward,
            out hit,
            range))
        {
            EnemyHealth enemy =
                hit.transform.GetComponent<EnemyHealth>();

            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
    }
}
