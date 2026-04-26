
using UnityEditor;
using UnityEngine;

public class GeneradorProcedimental : MonoBehaviour
{
[SerializeField][Range(0,20)] private float ancho;
[SerializeField][Range(0,20)] private float largo;
[SerializeField] private GameObject prefab0;
[SerializeField] private GameObject prefab1;
[SerializeField] private GameObject prefab2;
[SerializeField] private Transform mundo;


    void Start()
    {
        GenerarMapa();
    }


    void GenerarMapa()
    {
        
   
        for(int x = 0; x < ancho; x++)
        {   for(int y = 0; y < largo; y++)
            {   
                GameObject CurrentObjective;
                float azar = Random.value;
                if (azar < 0.7)
                {
                    CurrentObjective = prefab0;
                }
                else if (azar < 0.9)
                {
                    CurrentObjective = prefab1;
                }
                else CurrentObjective = prefab2;
                Instantiate(CurrentObjective,new Vector3(x,y,0),Quaternion.identity,mundo);
            }
    
        } 
    }

}