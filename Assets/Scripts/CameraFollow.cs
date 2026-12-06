using UnityEngine;

public class CameraFollow : MonoBehaviour
{
   [SerializeField] private Transform target;
   [SerializeField] private float smoothSpeed = 10f;
   private Vector3 offset = new Vector3(0f, 0f, -10f); //z = -10 agar kamera 2D tidak tertutup sprite

   void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = target.position + offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
    }
}
