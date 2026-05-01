using UnityEngine;

public class RockScript : MonoBehaviour
{
    private bool freezeToggle = false;
    private bool canStack = true;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if(freezeToggle == true)
        {
            rb.isKinematic = false;
            freezeToggle = false;
            canStack = true;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if((other.CompareTag("Rock 1")) && (canStack == true))
        {
            float othery = other.transform.localScale.y;
            transform.position = other.transform.position + new Vector3(0, 0.05f, 0);
            transform.rotation = Quaternion.Euler(0, 0, 0);
            rb.isKinematic = true;
            canStack = false;
        }
    }

    public void ToggleFreeze(bool value)
    {
        freezeToggle = value;
    }
}
