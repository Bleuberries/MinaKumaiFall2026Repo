using UnityEngine;
using UnityEngine.InputSystem;

public class PlantCollectible : MonoBehaviour
{
    [SerializeField] private string plantType;
    [SerializeField] private Texture2D journalImage;

    // How close you need to be (bigger number = can pick up from farther away)
    private float interactRange = 2f;

    private Transform player;
    private bool playerInRange = false;
    private GUIStyle promptStyle;

    private void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    private void Update()
    {
        if (player == null) return;

        Vector3 diff = player.position - transform.position;
        diff.y = 0f;
        playerInRange = diff.magnitude <= interactRange;

        if (playerInRange && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Collect();
        }
    }

    private void Collect()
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

    private void OnGUI()
    {
        if (!playerInRange) return;

        if (promptStyle == null)
        {
            promptStyle = new GUIStyle(GUI.skin.label);
            promptStyle.fontSize = 26;
            promptStyle.alignment = TextAnchor.MiddleCenter;
            promptStyle.normal.textColor = Color.white;
        }

        Rect box = new Rect(0, Screen.height - 140f, Screen.width, 50f);
        GUI.Label(box, "Press E to pick up", promptStyle);
    }
}