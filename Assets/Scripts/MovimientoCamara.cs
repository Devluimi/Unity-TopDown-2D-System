
using UnityEngine;
using UnityEngine.Tilemaps;

public class MovimientoCamara : MonoBehaviour
{
    [SerializeField]GameObject objetivo;
    [SerializeField][Range(0,1)]float sensibilidad;
    public Vector3Int min;
    public Vector3Int max;
    
    // Update is called once per frame
    void Start()
    {
        

    }
    void LateUpdate()
    
    {   
        // float xLimitado = Mathf.Clamp(transform.position.x,min.x,max.x);
        // float yLimitado = Mathf.Clamp(transform.position.y,min.y,max.y);
        Vector3 posicion = objetivo.transform.position;
        posicion.z = transform.position.z;
        transform.position = Vector3.Lerp(transform.position,posicion,sensibilidad);
        
    }
    public void AsignarObjetivo(GameObject objetivoNuevo)
    {
        objetivo = objetivoNuevo;
    }
}
