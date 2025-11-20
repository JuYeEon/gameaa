using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using Unity.VisualScripting;

public class s_rd : MonoBehaviour
{
    private bool seed = false;
    public void S_rd()
    {
        if (Input.GetKey(KeyCode.I) && seed == true)
        {
            Debug.Log("오른쪽 아래 I 키 눌림");
            gameObject.SetActive(false);
            seed = false;
        }
        if (Input.GetKey(KeyCode.J))
        {
            Debug.Log("오른쪽 아래 J 키 눌림//씨앗 심기");
            Invoke("S_rd_t", 2f);
        }
    }
    void S_rd_t()
    {
        Debug.Log("오른쪽 아래 2초 끝");
        gameObject.SetActive(true);
        seed = true;
    }
}
