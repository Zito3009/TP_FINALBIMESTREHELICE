using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UiManager : MonoBehaviour
{
    public TextMeshProUGUI Txt_Perdiste;
    
    // Start is called before the first frame update
    void Start()
    {
        Txt_Perdiste.gameObject.SetActive(false);
    }

    
}
