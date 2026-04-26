
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class GneradorTilemaps2 : MonoBehaviour
{   
    // NOTA: "static" vuelve invocable desde cualquier script el contenido de la variable
    // Solo con: "ScriptQueSeEncuentra.Variable" ya la tienes
    public static GneradorTilemaps2 Instance; 
    [Header("Configs")]
    [Header("Generation Size")]
    [SerializeField] int ancho=50; 
    [SerializeField] int largo=50;
    [SerializeField][Range(0,100)] int escala;
    [SerializeField] [Range(0,1)] float densidad=0.3f;
    
    [Header("Generation Content")]
    // Nota: Lo que se va a crear
    [SerializeField] Tilemap Muros;
    [SerializeField] Tilemap murosVisuales;
    [SerializeField] Tile tierra;
    [SerializeField] Tile muroCollider;
    [SerializeField] RuleTile muroVisual;
    public Tilemap Suelo;
    int mitadAncho;
    int mitadLargo;
    

   
    public HashSet<Vector3Int>sueloLimpio = new();
    [SerializeField]private GameObject cosa;
    void Awake()
    {
        if(Instance !=null&& Instance!= this)
        {
            Destroy(this);
            return;
        }  
        Instance = this;

        
        
       
    }
    void Start()
    {
        
        GenerarMapa();
        LimpiarMapa();
        RevisarMapa();
        GenerarPlayer();
        
    }

    void GenerarMapa()
    {   // Paso1: Borrar todo 
        Muros.ClearAllTiles();    
        Suelo.ClearAllTiles();
        sueloLimpio.Clear();
        
        
        // ValoresRandom X y Y
        float StartOffsetX = Random.Range(0,99999f);
        float StartOffsetY = Random.Range(0,99999f);

        // Se hace de esta forma para que el punto 0,0 sea el centro
        mitadAncho = ancho/2;
        mitadLargo = largo/2;

        for(int x = -mitadAncho; x < mitadAncho; x++)
        {
            for(int y = -mitadLargo; y < mitadLargo; y++)
            {   
                Vector3Int pos = new(x,y,0);
                
                // Paso 2: Colocar Muro si es borde
                if (EsBorde(x,y))
                {
                    ColocarMuro(pos,muroVisual);
                    
                }
                else
                {      // Paso 3: Calcular el Perlin Noise
                    float xCoord = (float)x/ancho*escala+StartOffsetX;
                    float yCoord = (float)y/largo*escala+StartOffsetY;
                    float noise = Mathf.PerlinNoise(xCoord,yCoord);
                    
                    
                    if (noise > densidad)
                    {
                        ColocarMuro(pos,muroVisual);    
                    }
                    else if(!Muros.HasTile(pos))
                    {
                        sueloLimpio.Add(pos);
                    }
                    Suelo.SetTile(pos,tierra);
                }
            }
        }
    }
    bool EsBorde(int x, int y)
    {
         if (x == -mitadAncho || x == mitadAncho - 1 || y == -mitadLargo || y == mitadLargo - 1)
            {
                return true;
                    
            }
            else return false;
    }
    int ContarVecinos(int posX,int posY) // Cuenta la cantidad de posiciones en un 9x9 que tienen muro
    {
        int contador = 0;
        for(int x = posX - 1; x <= posX + 1; x++)
        {
            for(int y= posY-1; y <= posY + 1; y++)
            {
                if(x == posX && y == posY )continue;
                if( x >=-mitadAncho && x < mitadAncho && y >=-mitadLargo && y < mitadLargo)
                {
                    if(Muros.HasTile(new Vector3Int(x, y, 0)))
                    {
                        contador++;
                    }
                }
            }
        }
        return contador;
    }
    void ColocarMuro(Vector3Int pos,RuleTile muro) // Coloca Muro tanto logico como visual
    {   //(Aclarar que esta pensado para dual Grid)
        Muros.SetTile(pos,muroCollider); // Paso 1: Muro logico
        for(int x = 0; x <= 1; x++)     // Paso 2: Recorrer las cuatros posiciones que hacen el muro visual
            {   
                for( int y = 0; y <= 1; y++)
                {   
                    Vector3Int newPos = new(pos.x+x,pos.y+y);
                    murosVisuales.SetTile(newPos,muro);
                    sueloLimpio.Remove(pos);
                }
            }   
    }
    
    void LimpiarMapa()
    {
        for(int x = -mitadAncho; x < mitadAncho; x++)
        {
            for(int y = -mitadLargo; y < mitadLargo; y++)
            {
                Vector3Int pos = new(x,y,0);
                int vecinos = ContarVecinos(x,y);
                if (Muros.HasTile(pos) && vecinos < 2)
                {
                    sueloLimpio.Add(pos);
                }
                else if (!Muros.HasTile(pos)&& vecinos > 4)
                {
                    ColocarMuro(pos,muroVisual); 
                    sueloLimpio.Remove(pos);                
                }
            }
        }
    }
    
    void RevisarMapa() // Revisa que no haya bloques visuales sin bloques logicos
    {
        foreach(Vector3Int pos in Muros.cellBounds.allPositionsWithin)
        {   
            //---Revisa en cada posicion para ver si estas en un area de 2x2 tienen bloque visual y falta un logico
            // para proceder a agregarselo---
            
            if (murosVisuales.HasTile(pos) && murosVisuales.HasTile(new(pos.x+1,pos.y)) 
                &&murosVisuales.HasTile(new(pos.x,pos.y+1))&&murosVisuales.HasTile(new(pos.x+1,pos.y+1))
                &&!Muros.HasTile(pos))
            {
                Muros.SetTile(pos,muroCollider);
                sueloLimpio.Remove(pos);
            }
        }
    }
    public Vector3Int EscogerUnaPosicionAleatoria()
    {   
        List<Vector3Int>ListaTemporal = sueloLimpio.ToList();
        int random = Random.Range(0,sueloLimpio.Count);
        ListaTemporal.RemoveAt(random);
        return ListaTemporal[random];
    }
    public void GenerarPlayer()
    {
        if(sueloLimpio.Count > 0)
        {   
            
            Vector3Int posicionEscogida = EscogerUnaPosicionAleatoria();
            Vector3 posicionReal = Suelo.GetCellCenterWorld(posicionEscogida);
            //---Ideal para objetos---
            //Instantiate(cosa,posicionReal,Quaternion.identity);
            //--- Si quisieras instanciar un prefab del player y que la cam lo siga
            //Camera.main.GetComponent<MovimientoCamara>().AsignarObjetivo(cosa)
            cosa.transform.position = posicionReal;
            sueloLimpio.Remove(posicionEscogida);
        }
    }
    public void DeterminarSueloLimpio()
    {   
        Muros.CompressBounds();
        BoundsInt bound = Muros.cellBounds;
        foreach(Vector3Int pos in bound.allPositionsWithin)
        {   
            if (!Muros.HasTile(pos))
            {
                sueloLimpio.Add(pos);
            }
            
        }
        Debug.Log($"el suelo limpio es de {sueloLimpio.Count} bloques");
    }

}
