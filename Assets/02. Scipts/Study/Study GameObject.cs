using UnityEngine;

public class StudyGameObject : MonoBehaviour
{
    //public GameObject findObj;
    public GameObject[] findObjs;
    //public GameObject childObj;

    //public Transform childTf;

    public string findName = "Amongus";


    void Start()
    {
        // 오브젝트 이름으로 찾기
        //findObj = GameObject.Find(findObj.name);
        //childObj = findObj.transform.GetChild(0).gameObject;

        //childTf = findObj.transform.GetChild(0);



        // 오브젝트 Tag로 찾기
        //findObj = GameObject.FindGameObjectWithTag("Character");
        findObjs = GameObject.FindGameObjectsWithTag("Character");


        //StudyComponent findScript = GameObject.FindFirstObjectByType<StudyComponent>();

        // 오브젝트 Type로 찾기
        //findObj = GameObject.FindFirstObjectByType<StudyComponent>().gameObject;

    }

}
