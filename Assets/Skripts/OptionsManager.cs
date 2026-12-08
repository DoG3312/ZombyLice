using UnityEngine;
using UnityEngine.UI;

public class OptionsManager : MonoBehaviour
{
    [SerializeField] GameObject menu;
    [SerializeField] GameObject SetingsMenu;

    [SerializeField] Slider musicSlider;
    [SerializeField] Slider saundsSlider;

    [SerializeField] LevelUpManager levlUpManeger;
    [SerializeField] SettingsData setingsData;
    [SerializeField] MusicManager musikManager;


    private void Start()
    {
        musicSlider.value = setingsData.musicValume;
        saundsSlider.value = setingsData.saundsValume;
        musicSlider.onValueChanged.AddListener(OnMusicSliderValueChanged);
    }
    private void OnDestroy()
    {
        musicSlider.onValueChanged.RemoveListener(OnMusicSliderValueChanged);
    }
    void Update()
    {
        setingsData.musicValume = musicSlider.value;
        setingsData.saundsValume = saundsSlider.value;
    }
    private void OnMusicSliderValueChanged(float value)
    {
        setingsData.musicValume = value;
        musikManager.UpdateVolume(value);
    }
    public void SetingsMenuOpen()
    {
        menu.SetActive(false);
        SetingsMenu.SetActive(true);
        levlUpManeger.IsBusy = true;
    }
    public void SetingsMenuClose()
    {
        SetingsMenu.SetActive(false);
        menu.SetActive(true);
        levlUpManeger.IsBusy = false;
    }

}
