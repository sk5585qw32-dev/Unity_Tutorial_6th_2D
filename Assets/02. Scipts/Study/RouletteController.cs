using UnityEngine;

public class RouletteController : MonoBehaviour
{
    public float rotSpeed = 0f;

    public bool isStop = false;
    public bool isRotate = false;
   
    void Update()
    {
        transform.Rotate(-Vector3.forward * rotSpeed);
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rotSpeed = 5f;

            isRotate = true;
        }
        
        if (Input.GetKeyDown(KeyCode.Return))
        {
            isStop = true;
        }
        if (isStop == true)
        {
            rotSpeed *= 0.98f;
        }
        if (rotSpeed <= 0.01f)
        {
            isStop = false;
            rotSpeed = 0f;
        }

    }
}
