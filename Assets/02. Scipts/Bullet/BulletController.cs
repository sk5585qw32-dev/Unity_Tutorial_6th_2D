using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float bulletSpeed = 50f;
    private void Start()
    {
        Destroy(gameObject, 3f);
    }
    private void Update()
    {
        transform.position += transform.forward * Time.deltaTime;
    }
}
