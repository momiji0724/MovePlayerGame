using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurboPanel : MonoBehaviour
{
    public float TurboForce = 10f;

    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            var vel = other.attachedRigidbody.velocity * Time.deltaTime;
            other.attachedRigidbody.AddForce(vel * TurboForce, ForceMode.Impulse);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
