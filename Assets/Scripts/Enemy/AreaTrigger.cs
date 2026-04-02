using System;
using UnityEngine;

public class AreaTrigger : MonoBehaviour
{
    public event Action OnPlayerEnterArea;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            OnPlayerEnterArea?.Invoke();
        }
    }
}
