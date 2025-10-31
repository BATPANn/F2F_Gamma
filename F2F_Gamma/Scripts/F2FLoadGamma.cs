using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class F2FLoadGamma : MonoBehaviour
{


    public PostProcessVolume volume;

    private ColorGrading colorGrading;

    private const string PREF_KEY = "GameGamma";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


        volume.profile.TryGetSettings(out colorGrading);
        if (colorGrading == null) return;

        float saved = PlayerPrefs.GetFloat(PREF_KEY, 1f);
        colorGrading.postExposure.value = saved - 1f;

        
    }
}
