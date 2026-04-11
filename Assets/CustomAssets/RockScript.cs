using UnityEngine;

public class RockScript : MonoBehaviour
{
    private bool freezeToggle = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if(freezeToggle)
        {
            rb.isKinematic = false;
            freezeToggle = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Rock 1"))
        {
            float othery = other.transform.localScale.y;
            transform.position = other.transform.position + new Vector3(0, 0.075f, 0);
            transform.rotation = Quaternion.Euler(0, 0, 0);
            rb.isKinematic = true;
        }
    }

    public void ToggleFreeze(bool value)
    {
        freezeToggle = value;
    }
}
