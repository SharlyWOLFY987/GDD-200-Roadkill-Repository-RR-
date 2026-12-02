using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{

    public CameraController CameraController;
    public Slider sensitivitySlider;
    public GameObject settingMenuUI;

    private void Update()
    {
        closeSettingMenu();
    }

    public void setSensitivity()
    {
        CameraController.cameraRotationSpeed = sensitivitySlider.value;
    }

    public void closeSettingMenu()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            settingMenuUI.SetActive(false);
        }
    }

}
