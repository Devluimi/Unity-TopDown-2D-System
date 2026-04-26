
using UnityEngine;
//[RequireComponent(typeof(ConfiguracionPersonajes))]
public class Stats : MonoBehaviour
{   

    public ConfiguracionPersonajes adn;
    
    // Variables que cambian en tiempo real
    [SerializeField]private float vidaActual;
    [SerializeField]private float velocidadActual;
    [SerializeField]private float damageBase;
    [HideInInspector]public float attackCooldown;
    public float vidaMaxima;
    
    private Animator anim;
    void Awake()
    {
        CalcularStats();
        anim = GetComponent<Animator>();
    }
    void CalcularStats()
    {
        if(adn==null)return;
        // Formulas para el calculo de estadisticas:
        
        // VIDA: la resistencia da vida
        vidaMaxima = adn.res *50f;
        vidaActual=vidaMaxima;
        
        // AGILIDAD: la agilidad da velocidad pero el peso la frena
        velocidadActual = Mathf.Max(1f,(adn.agi*0.5f)-(adn.weight*0.01f)); // Agi/2 - Peso/100, garantizando un min de 1
        attackCooldown = Mathf.Clamp(1.5f-(adn.agi*0.1f),0.2f,2f);
        
        // Damage 
        damageBase = adn.str*10+adn.per*2f;
        Debug.Log($"{adn.title} inicializado: Vida: {vidaActual} Velocidad: {velocidadActual}");
  
    }
        // Method to get a Random value instead of a base one
        public float GetDamageDinamico()
        {
            float percent = Random.Range(0.85f,1.15f);
            return Mathf.RoundToInt(damageBase * percent);
        }
        
        // Method so other scripts can read the speed value
        public float GetVelocidad()=>velocidadActual;
        public void RecibirDamage(float dmg)
        {     
            
            anim.SetTrigger("Hurt");
            vidaActual-=dmg;
            if(vidaActual <=0)Die();
        }

    void Die()=> Destroy(gameObject);
}
