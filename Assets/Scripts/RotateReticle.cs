using UnityEngine;

public class RotateReticle : MonoBehaviour
{

    public float rotationSpeed = 50f; // Speed of rotation in dps
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f); // Rotate around the Y-axis
    }
}
