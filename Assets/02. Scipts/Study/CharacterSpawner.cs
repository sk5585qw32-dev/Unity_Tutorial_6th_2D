using UnityEngine;

public class CharacterSpawner : MonoBehaviour
{
    public GameObject prefab;

    void Awake()
    {
        CreateCharacter();
    }

    public void CreateCharacter()
    {
        GameObject obj = Instantiate(prefab);
        obj.name = "어몽어스 캐릭터";
    }
}