
using System.Collections.Generic;

using UnityEngine;

public class CaminoProcedimental : MonoBehaviour
{   
 [SerializeField] private GameObject prefab;
 [SerializeField] private int cantidadPasos = 1000;
 [SerializeField] private Transform padre;
 public HashSet<Vector3Int> pasosOcupados = new();

    void Start()
    {
        GenerarCaminoProcedimental();
    }
    void GenerarCaminoProcedimental()
    {
        Vector3Int posicionActual = new(0,0,0); // Empezamos en la posicion (0,0,0)
        
        for(int i = 0; i < cantidadPasos; i++)
        {
            if(!pasosOcupados.Contains(posicionActual))
            {
                Instantiate(prefab,posicionActual,Quaternion.identity,padre);
                pasosOcupados.Add(posicionActual);
            }
            int direccion = Random.Range(0,4);
            switch (direccion)
            {
                case 0: posicionActual+= Vector3Int.up;
                break;
                case 1: posicionActual+= Vector3Int.down;
                break;
                case 2: posicionActual+= Vector3Int.left;
                break;
                case 3: posicionActual+= Vector3Int.right;
                break;
            }
        }
    }


}
