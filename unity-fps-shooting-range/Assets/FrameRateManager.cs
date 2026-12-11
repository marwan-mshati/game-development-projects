using UnityEngine;
using UnityEngine.UI; // For normal Dropdown support

public class FrameRateManager : MonoBehaviour
{
    public Dropdown frameRateDropdown; // Reference to the Dropdown in the UI

    void Start()
    {
        // Populate the dropdown with the frame rate options
        InitializeDropdown();

        // Add a listener to detect when the player selects a new frame rate
        frameRateDropdown.onValueChanged.AddListener(SetFrameRate);

        // Set the dropdown's default value to match the current target frame rate
        SetInitialDropdownValue();
    }

    void InitializeDropdown()
    {
        // Ensure the dropdown has options
        if (frameRateDropdown.options.Count == 0)
        {
            frameRateDropdown.options.Add(new Dropdown.OptionData("Unlimited"));
            frameRateDropdown.options.Add(new Dropdown.OptionData("240 FPS"));
            frameRateDropdown.options.Add(new Dropdown.OptionData("165 FPS"));
            frameRateDropdown.options.Add(new Dropdown.OptionData("144 FPS"));
            frameRateDropdown.options.Add(new Dropdown.OptionData("120 FPS"));
            frameRateDropdown.options.Add(new Dropdown.OptionData("90 FPS"));
            frameRateDropdown.options.Add(new Dropdown.OptionData("60 FPS"));
            frameRateDropdown.options.Add(new Dropdown.OptionData("30 FPS"));
        }

        // Refresh the dropdown to display the options
        frameRateDropdown.RefreshShownValue();
    }

    void SetInitialDropdownValue()
    {
        int currentTargetFrameRate = Application.targetFrameRate;

        switch (currentTargetFrameRate)
        {
            case -1: // Unlimited
                frameRateDropdown.value = 0;
                break;
            case 240:
                frameRateDropdown.value = 1;
                break;
            case 165:
                frameRateDropdown.value = 2;
                break;
            case 144:
                frameRateDropdown.value = 3;
                break;
            case 120:
                frameRateDropdown.value = 4;
                break;
            case 90:
                frameRateDropdown.value = 5;
                break;
            case 60:
                frameRateDropdown.value = 6;
                break;
            case 30:
                frameRateDropdown.value = 7;
                break;
            default: // Default to Unlimited
                frameRateDropdown.value = 0;
                break;
        }
    }

    public void SetFrameRate(int index)
    {
        switch (index)
        {
            case 0: // Unlimited
                Application.targetFrameRate = -1;
                Debug.Log("Frame rate set to: Unlimited");
                break;
            case 1: // 240 FPS
                Application.targetFrameRate = 240;
                Debug.Log("Frame rate set to: 240 FPS");
                break;
            case 2: // 165 FPS
                Application.targetFrameRate = 165;
                Debug.Log("Frame rate set to: 165 FPS");
                break;
            case 3: // 144 FPS
                Application.targetFrameRate = 144;
                Debug.Log("Frame rate set to: 144 FPS");
                break;
            case 4: // 120 FPS
                Application.targetFrameRate = 120;
                Debug.Log("Frame rate set to: 120 FPS");
                break;
            case 5: // 90 FPS
                Application.targetFrameRate = 90;
                Debug.Log("Frame rate set to: 90 FPS");
                break;
            case 6: // 60 FPS
                Application.targetFrameRate = 60;
                Debug.Log("Frame rate set to: 60 FPS");
                break;
            case 7: // 30 FPS
                Application.targetFrameRate = 30;
                Debug.Log("Frame rate set to: 30 FPS");
                break;
        }
    }
}
