using UnityEngine;

public class Parallax : MonoBehaviour

{
    public float parallaxMultiplier = 0.1f;

    private Material parallaxMaterial;
    private Transform playerSpaceShip;
    private float lastPlayerX;
    void Start()
    {
        parallaxMaterial = GetComponent<Renderer>().material;
        playerSpaceShip = GameObject.FindGameObjectWithTag("Player").transform;
        lastPlayerX = playerSpaceShip.position.x;

    }

    // Update is called once per frame
    void Update()
    {
        float deltaX = playerSpaceShip.position.x - lastPlayerX;
        parallaxMaterial.mainTextureOffset += new Vector2(deltaX * parallaxMultiplier, 0);
        lastPlayerX = playerSpaceShip.position.x;
    }
}
