using System.Collections.Generic;
using UnityEngine;

public class PlantTracker : MonoBehaviour
{
    public static PlantTracker Instance;

    private Dictionary<string, int> plantInventory = new Dictionary<string, int>();
    private int totalCollected = 0;

    [SerializeField] private int plantsNeeded = 5;
    [SerializeField] private float messageDuration = 3f;
    [SerializeField] private float journalDuration = 2f;

    private string popupMessage = "";
    private float popupTimer = 0f;
    private GUIStyle popupStyle;

    private Texture2D journalTexture;
    private float journalTimer = 0f;

    private void Awake()
    {
        Instance = this;
    }

    public void CollectPlant(string type, Texture2D journalImage)
    {
        if (plantInventory.ContainsKey(type))
        {
            plantInventory[type]++;
        }
        else
        {
            plantInventory.Add(type, 1);
        }

        totalCollected++;

        popupMessage = "Collected " + type + "!  (" + totalCollected + "/" + plantsNeeded + ")";
        popupTimer = messageDuration;

        journalTexture = journalImage;
        journalTimer = journalDuration;

        Debug.Log(popupMessage);

        if (totalCollected >= plantsNeeded)
        {
            popupMessage = "You collected all " + plantsNeeded + " plants! Game over!";
            popupTimer = messageDuration;
            Debug.Log("Game over!");
        }
    }

    private void Update()
    {
        if (popupTimer > 0f) popupTimer -= Time.deltaTime;
        if (journalTimer > 0f) journalTimer -= Time.deltaTime;
    }

    private void OnGUI()
    {
        // Journal picture, top-left of the screen
        if (journalTimer > 0f && journalTexture != null)
        {
            float h = Screen.height * 0.5f;
            float w = h * ((float)journalTexture.width / journalTexture.height);
            GUI.DrawTexture(new Rect(20f, 20f, w, h), journalTexture, ScaleMode.ScaleToFit);
        }

        // Bottom message bar
        if (popupTimer > 0f)
        {
            if (popupStyle == null)
            {
                popupStyle = new GUIStyle(GUI.skin.label);
                popupStyle.fontSize = 28;
                popupStyle.alignment = TextAnchor.MiddleCenter;
                popupStyle.normal.textColor = Color.white;
            }

            float height = 60f;
            Rect box = new Rect(0, Screen.height - height - 20f, Screen.width, height);
            GUI.Box(box, GUIContent.none);
            GUI.Label(box, popupMessage, popupStyle);
        }
    }
}