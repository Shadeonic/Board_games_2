using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;                        // who to follow (GameManager sets this)
    public Vector3 offset = new Vector3(0, 8, -6);  // where the camera sits relative to the player
    public float smoothTime = 0.4f;                 // lower = faster

    Vector3 velocity;

    void LateUpdate()   // runs after everything moved, so no shaking
    {
        if (target == null) return;

        Vector3 wanted = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, wanted, ref velocity, smoothTime);
        Quaternion wantedRot = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, wantedRot, Time.deltaTime * 4f);
    }
}