using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class ScriptB : MonoBehaviour
{
    public int currentLv = 5;
    public int maxLv = 10;

    public bool isEnterLv;

    public float currentHp = 70.3f;
    public float maxHp = 100f;

    public bool isMaxHp;
    void Start()
    {
        isEnterLv = currentLv <= maxLv;

        isMaxHp = currentHp >= maxHp;

        Debug.Log("현재 초보자 사냥터 입장 가능 유무 : " + isEnterLv + "최대 체력 유무 : " + isMaxHp);

    }
    
}
