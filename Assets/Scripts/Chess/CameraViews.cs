using UnityEngine;

// A few fixed camera angles, like on a chess broadcast.
// Keys 1, 2, 3, 4 = jump to that view, C = next view. A UI button can call NextView().
// Put this on the Main Camera.
public class CameraViews : MonoBehaviour
{
    public Transform[] views;      // empty objects placed where the camera should stand
    public float moveTime = 0.6f;  // seconds for the smooth move between views

    int current;
    Vector3 fromPosition;
    Quaternion fromRotation;
    float t = 1f;                  // 1 = not moving
    bool positioned;   // true once someone chose the start view

    void Start()
    {
        if (!positioned && views.Length > 0) JumpTo(0);   // default: White's side
    }

    void Update()
    {
        for (int i = 0; i < views.Length && i < 9; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) GoTo(i);

        if (Input.GetKeyDown(KeyCode.Tab)) NextView();

        if (t < 1f)
        {
            t = Mathf.Min(t + Time.unscaledDeltaTime / moveTime, 1f);   // unscaled: works while paused too
            float s = Mathf.SmoothStep(0f, 1f, t);                      // slow start, slow end
            transform.position = Vector3.Lerp(fromPosition, views[current].position, s);
            transform.rotation = Quaternion.Slerp(fromRotation, views[current].rotation, s);
        }
    }

    public void NextView()
    {
        if (views.Length == 0) return;
        GoTo((current + 1) % views.Length);
    }

    public void GoTo(int index)
    {
        if (index < 0 || index >= views.Length) return;
        current = index;
        fromPosition = transform.position;
        fromRotation = transform.rotation;
        t = 0f;
    }

    // Instantly (no smooth move) put the camera on a view; used at the start of the game
    public void JumpTo(int index)
    {
        if (index < 0 || index >= views.Length) return;
        current = index;
        t = 1f;   // not moving
        transform.SetPositionAndRotation(views[index].position, views[index].rotation);
        positioned = true;
    }
}
