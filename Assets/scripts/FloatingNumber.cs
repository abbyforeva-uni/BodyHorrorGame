using TMPro;
using UnityEngine;

public class FloatingNumber : MonoBehaviour
{
    public TMP_Text label;
    public float lifetime = 1.2f;
    public float riseSpeed = 80f;

    float t;

    void Awake()
    {
        if (label == null) label = GetComponentInChildren<TMP_Text>();
    }

    public void Show(string text, Color color, Vector3 pos)
    {
        if (label == null) return;
        label.text = text;
        label.color = color;
        label.fontStyle = FontStyles.Bold;
        transform.position = pos;
        t = 0f;
    }

    void Update()
    {
        t += Time.deltaTime;
        transform.position += Vector3.up * riseSpeed * Time.deltaTime;
        if (label)
        {
            var c = label.color;
            c.a = Mathf.Lerp(1f, 0f, t / lifetime);
            label.color = c;
        }
        if (t >= lifetime) Destroy(gameObject);
    }
}