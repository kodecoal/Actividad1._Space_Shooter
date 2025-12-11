using UnityEngine;

public class PlayerShot : MonoBehaviour
{
    //Para hacer que dispare la nave
    [SerializeField] float speed;
    [SerializeField] private Vector3 direccion;
    // Update is called once per frame
    void Update()
    {
        transform.Translate(direccion * Time.deltaTime * speed);
         if (transform.position.x > 4.8)//Destruye el G.O cuando llega a la posicion 4.8 
        { Destroy(gameObject); }
    }
    
}
