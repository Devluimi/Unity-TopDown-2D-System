using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    
    [SerializeField] GameObject entity;
    public HashSet<Vector3Int>espacioDisp;
    void Start()
    {   
        GneradorTilemaps2.Instance.DeterminarSueloLimpio();
        if (GneradorTilemaps2.Instance.sueloLimpio != null)
        {
            RandomSpawner();
        }
        
    }

    // Update is called once per frame
    
    void SpawnSomething(GameObject cosa)
    {   
        // NOTA: Guardamos aqui el valor de una funcion del script mencionado, usando static.
        Vector3Int posicionAleatoria = GneradorTilemaps2.Instance.EscogerUnaPosicionAleatoria();
        //NOTA: Validamos que haya mapa, para prevenir bugs.
        
        if(posicionAleatoria==Vector3Int.zero && GneradorTilemaps2.Instance.sueloLimpio.Count ==0)return;
        //NOTA: Calculamos la posicion real de esto con un GetCellCenterWorld.
        Vector3 posicionReal = GneradorTilemaps2.Instance.Suelo.GetCellCenterWorld(posicionAleatoria);
        // Creamos el objeto que querramos.
        Instantiate(cosa,posicionReal,Quaternion.identity);

        GneradorTilemaps2.Instance.sueloLimpio.Remove(posicionAleatoria);
        //---Ideal para objetos---
            //Instantiate(cosa,posicionReal,Quaternion.Identity);
            //--- Si quisieras instanciar un prefab del player y que la cam lo siga
            //Camera.main.GetComponent<MovimientoCamara>().AsignarObjetivo(cosa)
        
    }
    void RandomSpawner()
    {
        for(int x = 0; x < GneradorTilemaps2.Instance.sueloLimpio.Count;x++ )
        {
            float azar = Random.value;
            if (azar > 0.7)
            {
                SpawnSomething(entity);
            }
            
        }
    }
}
