using System;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSpaceShip : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float maxSpeed = 100f;
    [SerializeField] float acceleration = 300f;

    [Header("Shooting")]
    [SerializeField] GameObject projectilePrefab;

    [Header("Controls")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shoot;

    private float vidas = 100;
    [SerializeField] private TextMeshProUGUI textiLife;// Variable para el texto de las vidad

    private void OnEnable() {
        move.action.Enable();
        shoot.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shoot.action.started += OnShoot;
    }

    Vector2 currentVelocity = Vector2.zero;
    const float rawMoveThresholdForBraking = 0.1f;

    
    void Update()
    {
        
       transform.position += Vector3.right * (maxSpeed / 10)* Time.deltaTime;//Para el efecto parallax y el inicio de la velocidad de la nave

        float xClamped = Mathf.Clamp(transform.position.x, -4.25f, 4.24f);// Para no dejar que la nave se salga de la pantalla
        float yClamped = Mathf.Clamp(transform.position.y, -0.967f, 0.785f);
        transform.position = new Vector3(xClamped, yClamped, 0);


        if (rawMove.magnitude < rawMoveThresholdForBraking)
        { currentVelocity *= 0.1f * Time.deltaTime;}

        currentVelocity += rawMove * acceleration * Time.deltaTime; //m/s2 * s = m/s

        //Muestra la nave con un poco de aceleración y resistencia cuando frena
        float linearelocity = currentVelocity.magnitude;
        linearelocity = Mathf.Clamp(linearelocity, 0, maxSpeed);    
        currentVelocity = currentVelocity.normalized * linearelocity;

        transform.Translate(currentVelocity * Time.deltaTime);
    }

    private void OnDisable() {
        move.action.Disable();
        shoot.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shoot.action.started -= OnShoot;

    }

    Vector2 rawMove;
    private void OnMove(InputAction.CallbackContext obj) {
        rawMove = obj.ReadValue<Vector2>();
    }

    private void OnShoot(InputAction.CallbackContext obj) {
        Instantiate(projectilePrefab,transform.position, Quaternion.identity);
    }
    
    //Es para determinar la forma en la que muere el player
    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Enemy2Shot") ||
            collision.CompareTag("Enemy2") ||
            collision.CompareTag("Enemy"))
        {
            vidas -= 20;
            textiLife.text = "Life: " + vidas + "%";//Texto para ver cuanta vida tenemos
            
            
            if (vidas <= 0)//Para destruir el player cuendo sus vidas lleguen a 0
            {
                Destroy(gameObject);
            }
        }


    }
}
