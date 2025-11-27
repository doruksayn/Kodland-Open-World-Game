using UnityEngine;

public class Weapon : MonoBehaviour
{
    public GameObject ammoPrefab;
    public Transform firePoint;
    public float fireSpeed = 10f;

    public void Fire()
    {
        GameObject ammoInstance = Instantiate(ammoPrefab, firePoint.position, firePoint.rotation);
        Rigidbody rb = ammoInstance.GetComponent<Rigidbody>();

        rb.linearVelocity = firePoint.forward * fireSpeed;

        Destroy(ammoInstance, 3f);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() { }

    // Update is called once per frame
    void Update() { }
}
