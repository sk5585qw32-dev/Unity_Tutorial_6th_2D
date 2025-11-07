using System.IO;
using UnityEngine;

public class StudyCreateObject : MonoBehaviour
{
    public GameObject characterPrefab; // 캐릭터 프리팹 리소스

    void Awake()
    {
        GameObject newObj = Instantiate(characterPrefab);

    }
}
