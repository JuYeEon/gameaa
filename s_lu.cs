using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class s_lu : MonoBehaviour
{
    private bool seed = false;
    
    public void S_lu()
    {
        if (Input.GetKey(KeyCode.I) && seed == true)
        {
            Debug.Log("왼쪽 위 I 키 눌림");
            gameObject.SetActive(false);
            seed = false;
        }
        if (Input.GetKey(KeyCode.J))
        {
            Debug.Log("왼쪽 위 J 키 눌림//씨앗 심기");
            Invoke("S_lu_t", 2f);
        }
    }
    void S_lu_t()
    {
        Debug.Log("왼쪽 위 2초 끝");
        gameObject.SetActive(true);
        seed = true;
    }
}
