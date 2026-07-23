using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PulseRing : MonoBehaviour
{
    [SerializeField] private float duration;
    [SerializeField] private float maxSize;
    private float current_duration;
    private SpriteRenderer spriteRenderer;
    private Color startColor;
    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        current_duration = duration;
        startColor = spriteRenderer.color;
    }

    void Update()
    {
        current_duration -= Time.deltaTime;
        if (current_duration < 0) Destroy(gameObject);
        spriteRenderer.color = new Color(
            startColor.r, startColor.g, startColor.b, Mathf.MoveTowards(spriteRenderer.color.a, 0f, startColor.a / duration * Time.deltaTime)
        );
        transform.localScale = Vector3.MoveTowards(transform.localScale, new Vector3(maxSize, maxSize, 1), maxSize / duration * Time.deltaTime);
    }
}