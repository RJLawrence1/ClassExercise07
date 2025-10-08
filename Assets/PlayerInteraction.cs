using UnityEngine;
public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] float currentSpeed = 5f;
    private TargetController target;
    public float currentAngle = 350f;
    public float targetAngle = 10f;
    void Start()
    {
        target = FindObjectOfType<TargetController>();

        float rotationDifference = Mathf.DeltaAngle(currentAngle, targetAngle);

        Debug.Log("Shortest Rotation: " + rotationDifference);

        trackPlayer();
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Target"))
        {
            Debug.Log("Player stopped touching the Target!");
        }
    }

    void trackPlayer()
    {
        Vector2 directionTotarget = target.transform.position - transform.position;
        float targetAngle = Mathf.Atan2(directionTotarget.y, directionTotarget.x);
        float rotationDifference = Mathf.DeltaAngle(currentAngle, targetAngle);
        Debug.Log(rotationDifference);
        Vector2 moveDirection = new Vector2(Mathf.Cos(rotationDifference), Mathf.Sin(rotationDifference));
        transform.Translate(moveDirection * currentSpeed);
    }
}
