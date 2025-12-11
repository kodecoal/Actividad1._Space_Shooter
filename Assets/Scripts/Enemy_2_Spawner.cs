using System.Collections;
using UnityEngine;

public class Enemy_2_Spawner : MonoBehaviour
{
    [SerializeField] private GameObject enemigoPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawearEnemigos());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawearEnemigos() 
    {

        for (int i = 0; i < 4; i++)//Niveles
        {
            for (int j = 0; j < 3; j++)//Oleadas
            {
                for (int k = 0; k < 4; k++)//Enemigos
                {
                    Vector3 puntoAleatorioEnemigos = new Vector3(transform.position.x, Random.Range(-1.3f, 0.5f), 0);//Genera enemigos de forma random en el eje Y, en el rango dispuesto entre -0.9f, 0.7f  
                    Instantiate(enemigoPrefab, puntoAleatorioEnemigos, Quaternion.identity);
                    yield return new WaitForSeconds(0.3f);
                }
                yield return new WaitForSeconds(2f);

            }
            yield return new WaitForSeconds(3f);

        }
        
    }     
}
