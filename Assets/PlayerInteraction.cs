using UnityEngine;
public class PlayerInteraction : MonoBehaviour
{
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
    }
}
