using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SaludoUImannager : MonoBehaviour
{
   public TextMeshProUGUI txtSaludo;

   
    // Start is called before the first frame update
    void Start()
    {
        txtSaludo.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
