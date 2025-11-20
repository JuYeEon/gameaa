using UnityEngine;

public class playercontrol : MonoBehaviour
{
    public static Vector3 savedPlayerPosition;
    float speed = 0.003f;

    public GameObject S_ru;
    public GameObject S_rm;
    public GameObject S_rd;
    public GameObject S_lu;
    public GameObject S_lm;
    public GameObject S_ld;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(-speed, 0, 0);
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(speed, 0, 0);
        }

        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(0, speed, 0);
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(0, -speed, 0);
        }
        if (this.transform.position.x >= 0.8f && this.transform.position.x <= 1.2f && this.transform.position.y >= 0.8f && this.transform.position.y <= 1.2f)
        {
            S_ru.GetComponent<s_ru>().S_ru();
        }
        if (this.transform.position.x >= 0.8f && this.transform.position.x <= 1.2f && this.transform.position.y >= -0.2f && this.transform.position.y <= 0.2f)
        {
            S_rm.GetComponent<s_rm>().S_rm();
        }
        if (this.transform.position.x >= 0.8f && this.transform.position.x <= 1.2f && this.transform.position.y >= -1.2f && this.transform.position.y <= -0.8f)
        {
            S_rd.GetComponent<s_rd>().S_rd();
        }
        if (this.transform.position.x >= -1.2f && this.transform.position.x <= -0.8f && this.transform.position.y >= 0.8f && this.transform.position.y <= 1.2f)
        {
             S_lu.GetComponent<s_lu>().S_lu();
        }
        if (this.transform.position.x >= -1.2f && this.transform.position.x <= -0.8f && this.transform.position.y >= -0.2f && this.transform.position.y <= 0.2f)
        {
            S_lm.GetComponent<s_lm>().S_lm();
        }
        if (this.transform.position.x >= -1.2f && this.transform.position.x <= -0.8f && this.transform.position.y >= -1.2f && this.transform.position.y <= -0.8f)
        {
            S_ld.GetComponent<s_ld>().S_ld();
        }
    
    }
    
}
