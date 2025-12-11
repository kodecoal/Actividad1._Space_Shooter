using NUnit.Framework;
using System.Collections;
using UnityEngine;

public class Enemy2 : MonoBehaviour
{
    [SerializeField] private float velocidad;

    [SerializeField] private GameObject disparoPrefab;
    [SerializeField] private GameObject spawnPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawearDisparos());
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector3(-1, 0, 0) * velocidad * Time.deltaTime);
        if (transform.position.x < -6)//Destruye el G.O cuando llega a la posicion 6 en X
        { Destroy(gameObject); }
    }

    IEnumerator SpawearDisparos() {
        while (true) //Bucle infinito que genera enemigos infinitos
        {
            Instantiate(disparoPrefab, spawnPoint.transform.position, Quaternion.identity);
            yield return new WaitForSeconds(1f);
        }
    }

    //Para las colisiones de las balas y los enemigos
    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("PlayerShot"))
        {
            Destroy(gameObject);
        }


    }

}
