
using UnityEngine;
using UnityEngine.Rendering;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SortingGroup))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Stats))]
public class MovimientoPersonaje : MonoBehaviour
{
    private Stats misStats;
    [SerializeField]private Rigidbody2D rb;
    // SortingGroup cuerpo;
   
    Animator anim;
    private float h;
    private float v;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //cuerpo = GetComponent<SortingGroup>();
        anim =  GetComponent<Animator>();
        misStats = GetComponent<Stats>();
        
    }

    // Update is called once per frame
    void Update() //Nota: Nunca poner movimiento con rigidbody aqui
    {
        h = Input.GetAxisRaw("Horizontal");
        v = Input.GetAxisRaw("Vertical");
        anim.SetFloat("Horizontal",Mathf.Abs(h));
        anim.SetFloat("Vertical",Mathf.Abs(v));
        anim.SetFloat("Speed",misStats.GetVelocidad());
        
       
        
    }
    void FixedUpdate()
    {
        Vector2 direccion = new Vector2(h,v).normalized;
        rb.MovePosition(rb.position+misStats.GetVelocidad() * Time.fixedDeltaTime * direccion);
        
    }
}
