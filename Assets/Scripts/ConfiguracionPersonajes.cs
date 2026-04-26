using UnityEditor.Timeline.Actions;
using UnityEngine;
[CreateAssetMenu(fileName = "BasicConfg",menuName="New/Entity")]
public class ConfiguracionPersonajes : ScriptableObject
{
    [Header("Atributos Generales")]
    
    public string title;
    public GameObject visualPrefab;
    public GameObject drop;
    public float weight;
    public TipoCriatura tipo;
    [Header("Atributos Principales")] 
    public int str;
    public int agi;
    public int res;
    public int per;
    public int inte;

}
public enum TipoCriatura
{
    Humano, NoMuerto,Bestia,Mecanico
}
