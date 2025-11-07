using UnityEngine;

public class StudyMethod : MonoBehaviour
{
    //private void OnMouseDown()
    //{
    //    Debug.Log("MouseDown");
    //}

    //private void OnMouseUp()
    //{
    //    Debug.Log("Mouse Up");
    //}

    //private void OnMouseEnter()
    //{
    //    Debug.Log("Mouse Enter");
    //}

    //private void OnMouseExit()
    //{
    //    Debug.Log("Mouse Exit");
    //}// 마우스로 누를때 1번 실행

    void OnMouseOver()
    {
        Debug.Log("OnMouseOver"); //마우스가 오브젝트 위에 있을때
    }

    void OnMouseDrag()
    {
        Debug.Log("OnMouseDrag"); //마우스를 누르고 드래그 했을때
    }

    void OnMouseUpAsButton()
    {
        Debug.Log("OnMouseUpAsButton"); //오브젝트 범위내에서 마우스 뗐을 때
    }
}
