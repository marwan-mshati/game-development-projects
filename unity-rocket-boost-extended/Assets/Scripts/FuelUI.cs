using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FuelUI : MonoBehaviour
{
    [SerializeField] private Slider fuelSlider;
    [SerializeField] private TextMeshProUGUI fuelText;
    [SerializeField] private Image fuelBarFill;
    private Movement movement;

    private void Start()
    {
        // Find the rocket's Movement component
        movement = FindObjectOfType<Movement>();

        if (movement != null)
        {
            // Subscribe to the fuel changed event
            movement.onFuelChanged.AddListener(UpdateFuelUI);
        }
    }

    private void OnDestroy()
    {
        if (movement != null)
        {
            // Unsubscribe when destroyed
            movement.onFuelChanged.RemoveListener(UpdateFuelUI);
        }
    }

    private void UpdateFuelUI(float fuelPercentage)
    {
        // Update the slider value
        if (fuelSlider != null)
        {
            fuelSlider.value = fuelPercentage;
        }

        // Update the text (show percentage)
        if (fuelText != null)
        {
            fuelText.text = $"Fuel: {(fuelPercentage * 100):0}%";
        }

        // Change color based on fuel level
        if (fuelBarFill != null)
        {
            if (fuelPercentage <= 0.2f) // 20% or less
            {
                fuelBarFill.color = Color.red;
            }
            else if (fuelPercentage <= 0.5f) // 50% or less
            {
                fuelBarFill.color = Color.yellow;
            }
            else
            {
                fuelBarFill.color = Color.green;
            }
        }
    }
}