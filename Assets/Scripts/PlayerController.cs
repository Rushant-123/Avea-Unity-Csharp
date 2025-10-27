using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class GridPlayerController : MonoBehaviour
{
    [Header("Grid Movement")]
    public float moveTime = 0.2f;
    public float tileSize = 1f;

    Rigidbody2D rb;
    Animator    animator;
    bool        isMoving = false;
    Vector2     lastDir  = Vector2.down;

    [Header("Movement Control")]
    public bool canMove = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!canMove || isMoving)
            return;

        Vector2 dir = Vector2.zero;
        if      (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))    dir = Vector2.up;
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))  dir = Vector2.down;
        else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))  dir = Vector2.left;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) dir = Vector2.right;

        if (dir != Vector2.zero)
        {
            lastDir = dir;
            animator.SetFloat("MoveX", dir.x);
            animator.SetFloat("MoveY", dir.y);
            animator.SetBool("Moving", true);
            StartCoroutine(MoveCoroutine(dir));
        }
    }

    IEnumerator MoveCoroutine(Vector2 dir)
    {
        isMoving = true;
        Vector2 start = rb.position;
        Vector2 end   = start + dir * tileSize;

        var hit = Physics2D.Linecast(start, end, 
            LayerMask.GetMask("Obstacles", "Persona"));
        if (hit.collider != null)
        {
            // cancel & reset
            animator.SetBool("Moving", false);
            animator.SetFloat("MoveX", lastDir.x);
            animator.SetFloat("MoveY", lastDir.y);
            isMoving = false;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < moveTime)
        {
            elapsed += Time.deltaTime;
            rb.MovePosition(Vector2.Lerp(start, end, elapsed / moveTime));
            yield return null;
        }
        rb.MovePosition(end);

        animator.SetBool("Moving", false);
        animator.SetFloat("MoveX", lastDir.x);
        animator.SetFloat("MoveY", lastDir.y);
        isMoving = false;
    }

    public void LockMovement()
    {
        canMove = false;
        animator.SetBool("Moving", false);
    }

    public void UnlockMovement()
    {
        canMove = true;
    }
}
