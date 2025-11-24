
using UnityEngine;

public class cronometro : MonoBehaviour
{
    [SerializeField] private float tiempo;
    public bool ESTACORRIENDO = false;
    public bool NOCORRE = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public void Star ()
    {
        ESTACORRIENDO = true;
        NOCORRE=false;
    }

    public void STOP()
    {
        ESTACORRIENDO = false;
        NOCORRE = true;
        tiempo = 0;
    }

    
    // Update is called once per frame
    void Update()
    {
       if(ESTACORRIENDO == true || NOCORRE == false)
        {
            tiempo = Time.time;
            Debug.Log(tiempo);
        }
       
       
    }
}
