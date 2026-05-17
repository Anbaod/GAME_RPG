using UnityEngine;

public class Teleport : MonoBehaviour
{

    [SerializeField] private Transform destination;
    
    public Transform GetDistination()
    {
        return destination;
    }
}
