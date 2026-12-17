using UnityEngine;

public class PlantCollectible : MonoBehaviour
{
    [SerializeField] private string plantType;
    [SerializeField] private Texture2D journalImage;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlantTracker.Instance != null)
            {
                PlantTracker.Instance.CollectPlant(plantType, journalImage);
                Destroy(gameObject);
            }
            else
            {
                Debug.LogError("PlantTracker instance is missing from the scene!");
            }
        }
    }
}