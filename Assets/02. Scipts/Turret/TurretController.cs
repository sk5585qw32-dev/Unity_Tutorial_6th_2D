using UnityEngine;

public class TurretController : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform shootTf;

    private Transform targetTf;
    public Transform turretHead;

    private float rotSpeed = 30f;

    private float targetHeight = 0.5f;

    private float timer;
    public float shootCooldown = 3f;
    private bool isRange;
    void Start()
    {
        targetTf = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        Turn();
        Shoot();
    }

    public void Turn() // 터렛의 회전 기능
    {
        float distance = Vector3.Distance(this.transform.position, targetTf.position);

        if (distance <= 10f)
        {
            turretHead.LookAt(targetTf.position + Vector3.up * targetHeight);
            isRange = true;
        }

        if (distance > 10f)
        {
            turretHead.Rotate(Vector3.up * rotSpeed * Time.deltaTime);
            isRange = false;
        }
    }

    public void Shoot() // 터렛의 발사 기능
    {
        timer += Time.deltaTime; // 타이머 기능

        if (timer >= shootCooldown && isRange == true) // 만약 타이머가 3초보다 크다면
        {
            timer = 0f; // 초기화 필수
            Instantiate(bulletPrefab, shootTf.position, shootTf.rotation);
        }
    }
}

