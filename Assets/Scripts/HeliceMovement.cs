using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeliceMovement : MonoBehaviour
{
    public float speed = 0;
    public UiManager UIMgr;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, speed, 0);
    }

    public void BotonStart()
    {
        speed = 2;
    }

    void OnCollisionEnter (Collision col)
    {
        if (col.gameObject.CompareTag("Player"))
        {
            Destroy(col.gameObject);
            UIMgr.Txt_Perdiste.gameObject.SetActive(true);
        }
    }
}
