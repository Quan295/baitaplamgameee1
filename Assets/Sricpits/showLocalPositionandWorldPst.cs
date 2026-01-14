using UnityEngine;

public class showLocalPositionandWorldPst : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 localPosition = transform.localPosition;
        Vector3 worldPosition = transform.position;
        Debug.Log("Local Position: " + localPosition.ToString("F3") + " | World Position: " + worldPosition.ToString("F3"));D
    }
}
