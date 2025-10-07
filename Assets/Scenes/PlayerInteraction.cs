using UnityEngine;
public class PlayerInteraction : MonoBehaviour
{
 private TargetController target;
 public float currentAngle = 350f;
 public float targetAngle = 10f;
 void Start()
 {
    target = FindObjectOfType<TargetController>();
 }
 void Update()
 {
 float rotationDifference = Mathf.DeltaAngle(currentAngle,
targetAngle);
 Debug.Log("Shortest Rotation: " + rotationDifference);
 }
 void OnCollisionExit2D(Collision2D collision)
 {
 if (collision.gameObject.CompareTag("Target"))
 {
 Debug.Log("Player stopped touching the Target!");
 }
 }
}
