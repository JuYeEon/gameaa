using UnityEngine;

public class s_lm : MonoBehaviour
{
    private bool seed = false;
    public void S_lm()
    {
        if (Input.GetKey(KeyCode.I) && seed == true)
        {
            Debug.Log("왼쪽 중간 I 키 눌림");
            gameObject.SetActive(false);
            seed = false;
        }
        if (Input.GetKey(KeyCode.J))
        {
            Debug.Log("왼쪽 중간 J 키 눌림//씨앗 심기");
            Invoke("S_lm_t", 2f);
        }
    }
    void S_lm_t()
    {
        Debug.Log("왼쪽 중간 2초 끝");
        gameObject.SetActive(true);
        seed = true;
    }

}

