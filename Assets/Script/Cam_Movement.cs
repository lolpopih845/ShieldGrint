using System;
using UnityEngine;

public class Cam_Movement : MonoBehaviour
{
    [Header("Clip")]
    [SerializeField] private float minX;
    [SerializeField] private float minY;
    [SerializeField] private float maxX;
    [SerializeField] private float maxY;

    [Header("CamStat")]
    [SerializeField] private float camSpeed;
    private Transform playerT;

    void Start()
    {
        playerT = GameObject.Find("Player").transform;
        transform.position = new(-10, -10, -10);
    }

    void Update()
    {
        Vector3 curr_pos = transform.position;
        float toX = (playerT.position.x - transform.position.x) * camSpeed / 100;
        float toY = (playerT.position.y - transform.position.y) * camSpeed / 100;
        float newX = Math.Clamp(transform.position.x + toX, minX, maxX);
        float newY = Math.Clamp(transform.position.y + toY, minY, maxY);
        transform.position = new(newX, newY, -10);
    }

}
