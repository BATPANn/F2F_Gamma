using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.PostProcessing;
using TMPro;

public class F2FGammaSlider : MonoBehaviour
{

    public PostProcessVolume volume;

    public Slider slider;

    private ColorGrading colorGrading;

    private const string PREF_KEY = "GameGamma";

    public TextMeshProUGUI Gamma_Text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (slider == null) return;

        if (volume == null) volume = FindObjectOfType<PostProcessVolume>();
        if (volume == null || volume.profile == null) return;

        volume.profile.TryGetSettings(out colorGrading);
        if (colorGrading == null) return;

        // slider change and load value
        slider.minValue = 0.5f;
        slider.maxValue = 2f;
        slider.value = 1f;
        Gamma_Text.text = slider.value.ToString("F1");

        slider.onValueChanged.AddListener(OnsliderChanged);

    }

    void OnsliderChanged(float value)
    {

        ApplyGama(value);
        PlayerPrefs.SetFloat(PREF_KEY, value);
        PlayerPrefs.Save();

    }

    public void ApplyGama(float value)
    {

        if (colorGrading == null) return;
        colorGrading.postExposure.value = value - 1;
        Gamma_Text.text = value.ToString("F1");


    }



}
