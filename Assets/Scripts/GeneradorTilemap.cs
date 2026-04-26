
using UnityEngine;
using UnityEngine.Tilemaps;

public class GeneradorTilemap : MonoBehaviour
{
    [SerializeField] private Tilemap tilemapDestino;
    [SerializeField] private Tile tileBase;
    [SerializeField] private Tile tileExtra;
    
    [SerializeField] private int ancho=50;
    [SerializeField] private int largo=50;
    [SerializeField][Range(0,100)] private int escala;
    [SerializeField][Range(0,1)] private float proporcion;

    void Start()
    {
        
        GenerarMapa();
    }
    void GenerarMapa()
    {   
        tilemapDestino.ClearAllTiles();
        float StartOffsetX = Random.Range(0,99999f);
        float StartOffsetY = Random.Range(0,99999f);
        int mitadAncho = ancho/2;
        int mitadLargo = largo/2;

        for(int x = -mitadAncho; x<mitadAncho; x++)
        {
            for(int y = -mitadLargo; y<mitadLargo; y++)
            {   
                float distanciaAlCentro = Vector3.Distance(new Vector3(x,y,0),Vector3.zero);
                float xCoord = (float)x/ancho*escala+StartOffsetX;
                float yCoord = (float)y/largo*escala+StartOffsetY;

                float noise = Mathf.PerlinNoise(xCoord,yCoord);
                Tile tileActual = (noise<proporcion)?tileBase:tileExtra;
                Vector3Int PosicionActual = new(x,y,0);
                if (distanciaAlCentro < 10f)
                {
                    tilemapDestino.SetTile(PosicionActual,tileBase);
                }
                // Pon en el tileMapDestino en la posicionActual el tile escogido
                tilemapDestino.SetTile(PosicionActual,tileActual);
                
            }
        }
        
    }




}
