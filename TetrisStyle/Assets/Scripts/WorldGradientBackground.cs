using UnityEngine;

public class WorldGradientBackground : MonoBehaviour
{
    private SpriteRenderer sr;

    public Color color1 = new Color(0.15f, 0.2f, 0.5f);
    public Color color2 = new Color(0.5f, 0.1f, 0.7f);
    public float speed = 0.5f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float t = Mathf.PingPong(Time.time * speed, 1f);
        sr.color = Color.Lerp(color1, color2, t);
    }
}