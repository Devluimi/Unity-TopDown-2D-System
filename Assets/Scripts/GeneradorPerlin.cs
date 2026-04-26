using UnityEngine;

[RequireComponent(typeof(CaminoProcedimental))]
public class GeneradorPerlin : MonoBehaviour
{
    [SerializeField] private GameObject prefab0;
    [SerializeField] private GameObject prefab1;
    [SerializeField] private Transform padre;
    [SerializeField] private int ancho=50;
    [SerializeField] private int largo=50;
    [SerializeField][Range(0,100)] private int escala;
    
    void Start()
    {
        GenerarMapaNatural();
        
    }
    void GenerarMapaNatural()
    {   
        int mitadAncho = ancho/2;
        int mitadLargo = largo/2;
        float OffsetStartX = Random.Range(0,9999f);
        float OffsetStartY = Random.Range(0,9999f);
        for(int x=-mitadAncho; x< mitadAncho; x++)
        {
            for(int y = -mitadLargo; y < mitadLargo; y++)
            {
                float xCoord =(float)x/ancho*escala+OffsetStartX;
                float yCoord =(float)y/largo*escala+OffsetStartY;
                float noise = Mathf.PerlinNoise(xCoord,yCoord);
                GameObject prefabActual =(noise<0.5f) ? prefab0:prefab1;
                
                Instantiate(prefabActual,new(x,y,0),Quaternion.identity,padre);
            }
        }
    }
}
