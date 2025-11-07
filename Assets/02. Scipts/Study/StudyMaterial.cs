using UnityEngine;

public class StudyMaterial : MonoBehaviour
{
    private void Start()
    {
        //this.GetComponent<MeshRenderer>().material.color = Color.green;//본인의 Material 변경
        //this.GetComponent<MeshRenderer>().sharedMaterial.color = Color.green;
        this.GetComponent<MeshRenderer>().material.color = new Color(1, 1, 1);
    }
}
