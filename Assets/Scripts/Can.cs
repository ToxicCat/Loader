using UnityEngine;

public class Can : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        
        Fuel fuel = other.GetComponentInParent<Fuel>();

        if (fuel != null)
        {
            fuel.Refill();
            Destroy(gameObject);
        }
    }
}