using TMPro;
using UnityEngine;

public class TypingBullet : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 14f;
    public float curveStrength = 0.5f;

    [Header("Visual")]
    public float lifeAfterHit = 0.1f;

    private Transform target;
    public TextMeshProUGUI text;
    private Vector3 curveOffset;
    private bool hit;

    public void Init(char c, Transform target, Color color)
    {
        this.target = target;

        text.text = c.ToString();
        text.color = color;

        // Scale pop
        transform.localScale = Vector3.one * 1.3f;

        // Random curve direction (magic feel)
        curveOffset = Vector3.up * Random.Range(-curveStrength, curveStrength);
    }

    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        if (hit) return;

        Vector3 previousPos = transform.position;

        // Curved movement
        Vector3 dir = (target.position - transform.position).normalized;
        dir += curveOffset;

        transform.position += dir * speed * Time.deltaTime;

        // Check if passed target
        float prevDist = Vector3.Distance(previousPos, target.position);
        float currDist = Vector3.Distance(transform.position, target.position);

        if (currDist <= 0.15f || currDist > prevDist)
        {
            OnHit();
        }
    }


    private void OnHit()
    {
        hit = true;

        // Shrink + fade
        transform.localScale = Vector3.one * 0.3f;
        text.alpha = 0.4f;

        Destroy(gameObject, lifeAfterHit);
    }
}
