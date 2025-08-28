using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour
{ public float offsetCounter;
    public GameObject player;

    void Update()
    {
        transform.position =
            new Vector3(player.transform.position.x,
                player.transform.position.y+offsetCounter,
                -10f);
    }
}
