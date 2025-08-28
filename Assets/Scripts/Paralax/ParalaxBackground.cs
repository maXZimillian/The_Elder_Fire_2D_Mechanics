using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParalaxBackground : MonoBehaviour
{
    public GameObject topLayer;
    public GameObject centerLayer;
    public GameObject bottomLayer;
    public Rigidbody2D hero;
    private float heroPosY;
    public float topBorder;
    public float bottomBorder;
    public float topMoveFactor;
    public float centerMoveFactor;
    public float bottomMoveFactor;
    // Start is called before the first frame update

    public float topYMultiplyer;
    public float middleYMultiplyer;
    public float bottomYMultiplyer;
    public float topYAdd;
    public float middleYAdd;
    public float bottomYAdd;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        topLayer.transform.position = new Vector3(topLayer.transform.position.x - hero.velocity.x * topMoveFactor, topLayer.transform.position.y, topLayer.transform.position.z);
        centerLayer.transform.position = new Vector3(centerLayer.transform.position.x - hero.velocity.x * centerMoveFactor, centerLayer.transform.position.y, centerLayer.transform.position.z);
        bottomLayer.transform.position = new Vector3(bottomLayer.transform.position.x - hero.velocity.x * bottomMoveFactor, bottomLayer.transform.position.y, bottomLayer.transform.position.z);
        if (bottomLayer.transform.position.y<topBorder&&bottomLayer.transform.position.y>bottomBorder)
        {
            topLayer.transform.position = new Vector3(topLayer.transform.position.x, hero.transform.position.y * topYMultiplyer + topYAdd, topLayer.transform.position.z);
            centerLayer.transform.position = new Vector3(centerLayer.transform.position.x, hero.transform.position.y * middleYMultiplyer + middleYAdd, centerLayer.transform.position.z);
            bottomLayer.transform.position = new Vector3(bottomLayer.transform.position.x, hero.transform.position.y * bottomYMultiplyer + bottomYAdd, bottomLayer.transform.position.z);
        }

    }
}
