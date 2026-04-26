using UnityEngine;
[RequireComponent(typeof(Attack))]
public class AtaqueJugador : MonoBehaviour
{
   
    Attack attack;


    void Start()
    {
        attack = GetComponent<Attack>();
    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0)&& Time.time > attack.nextAttackTime)
        {
            attack.anim.SetTrigger("Atacar");
            //attack.EjecutarAtaque();
            // attack.nextAttackTime = Time.time + 1/attack.attackRate;
            
        }
    
    }
   
}
