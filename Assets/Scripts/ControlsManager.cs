using UnityEngine;

public class ControlsManager : MonoBehaviour
{
    public GameObject buttonControls;
    public GameObject steeringControls;
    public GameObject settingsPanel;

    void Start()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        int saved = PlayerPrefs.GetInt("ControlType", 0);
        ApplyControls(saved);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void SetButtons()
    {
        PlayerPrefs.SetInt("ControlType", 0);
        PlayerPrefs.Save();
        ApplyControls(0);
        CloseSettings();
    }

    public void SetSteering()
    {
        PlayerPrefs.SetInt("ControlType", 1);
        PlayerPrefs.Save();
        ApplyControls(1);
        CloseSettings();
    }

    void ApplyControls(int type)
    {
        if (buttonControls != null)
            buttonControls.SetActive(type == 0);
        if (steeringControls != null)
            steeringControls.SetActive(type == 1);
    }
}