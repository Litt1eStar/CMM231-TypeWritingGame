using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private Animator anim;
    private SpriteRenderer sr;

    private void Start()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

    }
    private void Update()
    {
        float h = 0f;
        float v = 0f;
        bool isMoving = false;

        if (Input.GetKey(KeyCode.LeftShift))
        {
            h = Input.GetAxisRaw("Horizontal");
            v = Input.GetAxisRaw("Vertical");

            Vector2 move = new Vector2(h, v).normalized;
            transform.position += (Vector3)(move * speed * Time.deltaTime);

            isMoving = move.magnitude > 0;
        }

        // Flip using SpriteRenderer
        if (h > 0)
            sr.flipX = true;
        else if (h < 0)
            sr.flipX = false;

        // Animation control
        anim.speed = isMoving ? 1 : 0;

    }
}
