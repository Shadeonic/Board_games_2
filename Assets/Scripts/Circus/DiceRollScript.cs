using UnityEngine;

public class DiceRollScript : MonoBehaviour
{
    Rigidbody rb;
    Vector3 pos;
    [SerializeField] private float maxRandForce, startRollingForce;
    float forceX, forceY, forceZ;
    public string diceFaceNumb;
    public bool isLanded = false;
    public bool firstThrow = false;
    public bool canRoll = false; // mana gajiena tas ir true, botiem false
    public AudioSource sfx;              // drag the game's Effects source in
    public AudioClip throwSound;
    public AudioClip[] hitSounds;        // a few different "clack" sounds
    public float minHitSpeed = 1f;       // softer hits than this make no sound
    public AudioSource rollSource;   // the Audio Source on the dice itself

    float lastHitTime;

    void Awake()
    {
        Initialize();
    }

    private void Initialize()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        pos = transform.position;
        transform.rotation = new Quaternion(
            Random.Range(0, 360),
            Random.Range(0, 360),
            Random.Range(0, 360), 0);
    }


    void Update()
    {
        if (Time.timeScale == 0f) return;
        if (rb != null)
        {
            //if(Input.GetMouseButtonDown(0) && isLanded || Input.GetMouseButton(0) && !firstThrow)
            if (canRoll && !firstThrow && Input.GetMouseButtonDown(0))
            {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                if(Physics.Raycast(ray, out hit))
                {
                    if(hit.collider != null && hit.collider.gameObject == this.gameObject)
                    {
                        if (!firstThrow)
                        {
                            firstThrow = true;
                        }
                        RollDice();
                    }
                }
            }
        }
        if (isLanded && rollSource != null && rollSource.isPlaying)
        rollSource.Stop();   // dice landed → stop shaking
    }

    public void RollFromCode()
    {
        firstThrow = true;
        RollDice();
    }

    private void RollDice()
    {
        if (rollSource != null && throwSound != null)
        {
            rollSource.clip = throwSound;
            rollSource.volume = SettingsManager.Instance != null ? SettingsManager.Instance.EffectsVolume : 1f;
            rollSource.Play();
        }
        rb.isKinematic = false;
        forceX = Random.Range(0, maxRandForce);
        forceY = Random.Range(0, maxRandForce);
        forceZ = Random.Range(0, maxRandForce);
        rb.AddForce(Vector3.up * Random.Range(800, startRollingForce));
        rb.AddTorque(forceX, forceY, forceZ);
    }

    public void ResetDice()
    {
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;    // stop moving
            rb.angularVelocity = Vector3.zero;   // stop spinning
        }
        rb.isKinematic = true;

        firstThrow = false;
        isLanded = false;
        transform.position = pos;

        if (rollSource != null) rollSource.Stop();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!firstThrow || sfx == null || hitSounds.Length == 0) return;   // not during reset
        if (Time.time - lastHitTime < 0.05f) return;                       // avoid machine-gun spam

        float strength = collision.relativeVelocity.magnitude;   // how hard it hit
        if (strength < minHitSpeed) return;

        AudioClip clip = hitSounds[Random.Range(0, hitSounds.Length)];
        float volume = Mathf.Clamp01(strength / 10f);            // harder hit = louder
        sfx.PlayOneShot(clip, volume);
        lastHitTime = Time.time;
    }
}
