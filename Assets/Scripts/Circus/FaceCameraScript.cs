using UnityEngine;

public class FaceCameraScript : MonoBehaviour
{
    Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
    }

    void LateUpdate()
    {
        transform.forward = Camera.main.transform.forward;

        float s = 1f + Mathf.Sin(Time.time * 4f) * 0.1f;   // pulse ±10%
        transform.localScale = baseScale * s;
    }
}