using System.IO.Compression;
using Unity.Mathematics;
using UnityEngine;


[RequireComponent(typeof(Animator))]

public class Mirar : MonoBehaviour
{   
    Animator anim;
    public Transform centro;
    float angulo;
    public Vector3 mirada;
    public bool canRotate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim =  GetComponent<Animator>();
        
    }

    // Update is called once per frame
    void Update()
    {   
        if(canRotate)
        {
            // Calcula la pos del mouse
            mirada = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3 direccion = (mirada-centro.position).normalized;

            // Metodo de direccion 
            Observacion(direccion);
            angulo = Mathf.Atan2(direccion.y,direccion.x)*Mathf.Rad2Deg; 
        }
        
        
    }
    void Observacion(Vector3 direccion)
    {   
        
        if (direccion.y > 0)
        {
            anim.SetBool("EstaDeEspalda",true);
            
        }
        else  anim.SetBool("EstaDeEspalda",false);
        if (direccion.x<0)// Cambia la escala si la direccion es menor de x
        {
            transform.localScale = new(-1,1);
            angulo = Mathf.Atan2(-direccion.y,-direccion.x)*Mathf.Rad2Deg; 
            if(centro != null)centro.rotation=Quaternion.Euler(0,0,angulo);
            
            
        }
        else
        {
           
            transform.localScale = new(1,1);
            if(centro != null)centro.rotation=Quaternion.Euler(0,0,angulo);
             angulo = Mathf.Atan2(direccion.y,direccion.x)*Mathf.Rad2Deg; 
        }
    }
    public void LockRotation()=>canRotate = false;
    public void UnlockRotation()=>canRotate = true;
    
}
