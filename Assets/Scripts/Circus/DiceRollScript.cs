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
    }

    public void RollFromCode()
    {
        firstThrow = true;
        RollDice();
    }

    private void RollDice()
    {
        rb.isKinematic = false;
        forceX = Random.Range(0, maxRandForce);
        forceY = Random.Range(0, maxRandForce);
        forceZ = Random.Range(0, maxRandForce);
        rb.AddForce(Vector3.up * Random.Range(800, startRollingForce));
        rb.AddTorque(forceX, forceY, forceZ);
    }

    public void ResetDice()
    {
        rb.isKinematic = true;
        firstThrow = false;
        isLanded= false;
        transform.position = pos;
    }
}
