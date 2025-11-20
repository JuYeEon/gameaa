using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using Unity.VisualScripting;

public class s_ru : MonoBehaviour
{
    private bool seed = false;
    public void S_ru()
    {
        if (Input.GetKey(KeyCode.I) && seed == true)
        {
            Debug.Log("오른쪽 위 I 키 눌림");
            gameObject.SetActive(false);
            seed = false;
        }
        if (Input.GetKey(KeyCode.J))
        {
            Debug.Log("오른쪽 위 J 키 눌림//씨앗 심기");
            Invoke("S_ru_t", 2f);
        }
    }
    void S_ru_t()
    {
        Debug.Log("오른쪽 위 2초 끝");
        gameObject.SetActive(true);
        seed = true;
    }
}
