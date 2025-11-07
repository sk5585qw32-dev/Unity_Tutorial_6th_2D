using JetBrains.Annotations;
using UnityEngine;

public class AmongusController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 5f;

    private void OnDestroy()
    {
        Debug.Log(this.name + "가 파괴되었습니다.");
    }

    void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 dir = new Vector3(h, 0, v).normalized; // 입력값에 의한 방향 벡터

        Move(dir);

        if (h != 0 || v != 0)
        {
            Turn(dir);
        }
            
    }

    public void Move(Vector3 _dir)
    {
        transform.position += _dir * moveSpeed * Time.deltaTime; // 이동 기능
    }

    public void Turn(Vector3 _dir)
    {

       Quaternion newRotation = Quaternion.LookRotation(_dir); // 방향을 바라보는 회전값

       transform.rotation = Quaternion.Slerp(transform.rotation, newRotation, turnSpeed * Time.deltaTime);
        
    }
}