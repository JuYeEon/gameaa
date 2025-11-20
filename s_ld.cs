using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using Unity.VisualScripting;

public class s_ld : MonoBehaviour
{
    private bool seed = false;
    public void S_ld()
    {
        if (Input.GetKey(KeyCode.I) && seed == true)
        {
            Debug.Log("왼쪽 아래 I 키 눌림");
            gameObject.SetActive(false);
            seed = false;
        }
        if (Input.GetKey(KeyCode.J))
        {
            Debug.Log("왼쪽 아래 J 키 눌림//씨앗 심기");
            Invoke("S_ld_t", 2f);
        }
    }
    void S_ld_t()
    {
        Debug.Log("왼쪽 아래 2초 끝");
        gameObject.SetActive(true);
        seed = true;
    }
}
