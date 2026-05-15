using UnityEngine;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{
    public Slider sliderVolumen;

    void Start()
    {
        sliderVolumen.value = AudioListener.volume;
    }

    public void CambiarVolumen(float volumen)
    {
        AudioListener.volume = volumen;
    }
}