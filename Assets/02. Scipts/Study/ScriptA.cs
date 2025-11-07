using UnityEngine;

public class ScriptA : MonoBehaviour
{
    int number1 = 1; // private ¸â¹öº¯¼ö

    private int number2 = 2; // public ¸â¹öº¯¼ö

    public int number3 = 3; // public ¸â¹öº¯¼ö

    [SerializeField] private int number4 = 4; // private ¸â¹öº¯¼ö

    protected int number5 = 5;
    void Start()
    {
        int number6 = 6; // Áö¿ªº¯¼ö
    }

}
