using TMPro;
using UnityEngine;

public class NumberBlock : MonoBehaviour
{
    public int value;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collision detected with: " + other.name);

        if (other.CompareTag("Player"))
        {
          // Debug.Log("Player collected number");
            Debug.Log("Adding value: " + value);

            PlayerNumberManager playerManager = other.GetComponent<PlayerNumberManager>();

            if (playerManager != null)
            {
                playerManager.AddValue(value);
                Destroy(gameObject);
            }
            else
            {
                Debug.Log("SnakeManager not found!");
            }
        }
    }
}

