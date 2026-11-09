using System;
using UnityEngine;

public class Movement : MonoBehaviour
{

    [SerializeField] private float xspeed;

    void Start()
    {
        Debug.Log("Game Start");
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(xspeed * Time.deltaTime, 0, 0);
    }
}
