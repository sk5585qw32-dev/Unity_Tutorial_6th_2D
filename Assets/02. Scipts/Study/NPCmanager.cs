using UnityEngine;

class NPC
{
    public string npcName;
    public int npcAge;

    void Walk()
    {

    }
    void Talk()
    {

    }
}
public class NPCmanager : MonoBehaviour
{
    void Start() // 유니티 에디터를 생행했을 때 1번 실행되는 기능
    {
        NPC npc1 = new NPC();
        npc1.npcName = "상인";
        npc1.npcAge = 50;
        Debug.Log(npc1.npcName);
        Debug.Log(npc1.npcAge);

        Debug.Log("_____________");

        NPC npc2 = new NPC();
        npc2.npcName = "경비병";
        npc2.npcAge = 30;
        Debug.Log(npc2.npcName);
        Debug.Log(npc2.npcAge);
    }
}
