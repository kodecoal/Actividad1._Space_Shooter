using UnityEngine;

public class Enemy : MonoBehaviour

    //Enemigos, minuto 11:45
{
    [SerializeField] float speed = 1f;
    Vector3 linearVelocity = Vector3.left;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(linearVelocity * speed * Time.deltaTime);

        if (transform.position.x < -1.3 ) // me dice que cuando el G.O llega a esa posicion en el tablero tome otra direccion
            { linearVelocity = Vector3.right; }

        if (transform.position.x > 4.8)//Destruye el G.O cuando llega a la posicion 4.8 
            { Destroy(gameObject); }
    }

    //Para las colisiones de las balas y los enemigos
    private void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision.CompareTag("PlayerShot"))
        {
            Destroy(gameObject);
        }


    }


}
