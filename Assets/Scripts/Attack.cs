using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;

public class Attack : MonoBehaviour
{   
    Stats misStats;
   [HideInInspector] public Animator anim;
   [Header("Configuracion de Ataque")]
   public Transform puntoAtaque;
   public float radioAtaque = 0.5f;
   public LayerMask capaEnemigos;
   //[HideInInspector]public float attackRate;
   [HideInInspector] public float nextAttackTime = 0;
   
    void Start()
    {   
         
        anim = GetComponent<Animator>();
        misStats = GetComponent<Stats>();
        //attackRate=Mathf.Clamp(GetComponent<Stats>().attackCooldown,0.1f,10);
    }
    public void EjecutarAtaque()
    {   
        // Perform an Animation
        //anim.SetTrigger("Atacar");

        // Set the cooldown on
        nextAttackTime = Time.time + misStats.attackCooldown;
        // Detect enemies in range
        Collider2D[]golpeados = Physics2D.OverlapCircleAll(puntoAtaque.position,radioAtaque,capaEnemigos);
        
        //Calculate Dmg based on attacker's stats
        float finalDmg = misStats.GetDamageDinamico();
        
        // Applies damage to every enemy detected
        foreach(Collider2D enemigo in golpeados)
        {   
            
            if(enemigo.TryGetComponent<Stats>(out var stats))
            {   
                stats.RecibirDamage(finalDmg);
                Debug.Log($"{gameObject.name} golpeo a {enemigo.name} y le hizo {finalDmg} de damage");
            }
        }
        
       
    }
    private void OnDrawGizmosSelected()
    {
        if(puntoAtaque == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(puntoAtaque.position,radioAtaque);
    }
}
