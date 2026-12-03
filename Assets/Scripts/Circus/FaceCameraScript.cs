using UnityEngine;

public class FaceCameraScript : MonoBehaviour
{
    public bool faceCamera = true;
    public bool pulse = true;
    Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
    }

    void LateUpdate()
    {
        if (faceCamera)
            transform.forward = Camera.main.transform.forward;

        if (pulse)
        {
            float s = 1f + Mathf.Sin(Time.time * 4f) * 0.1f;
            transform.localScale = baseScale * s;
        }
    }
}