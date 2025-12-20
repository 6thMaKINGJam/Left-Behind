using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class Post_Processing : MonoBehaviour
{
    public PostProcessVolume volume;
    private ColorGrading colorGrading;
    private Vignette vignette;

    // Start is called before the first frame update
    void Start()
    {
        volume.profile.TryGetSettings(out colorGrading);
        volume.profile.TryGetSettings(out vignette);
    }

    // Update is called once per frame
    void Update()
    {
        if (LossManager.Instance.isColorLost)
        {
            colorGrading.saturation.value = Mathf.Lerp(colorGrading.saturation.value, -100f, Time.deltaTime);
        }

        if (LossManager.Instance.isVisionLost)
        {
            vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, 0.5f, Time.deltaTime);
        }
    }
}
