using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject panelOpciones;
    public GameObject panelControles;
 
    public void Jugar()
    {
        // Limpiar cualquier posición guardada de peleas anteriores para iniciar en el punto por defecto
        PlayerPrefs.DeleteKey("PlayerPosX");
        PlayerPrefs.DeleteKey("PlayerPosY");
        PlayerPrefs.Save();

        SceneManager.LoadScene("wompoo");
    }

    public void Opciones()
    {
        panelOpciones.SetActive(true);
        panelControles.SetActive(false);
    }

    public void Controles()
    {
        panelControles.SetActive(true);
        panelOpciones.SetActive(false);
    }

    public void Volver()
    {
        panelOpciones.SetActive(false);
        panelControles.SetActive(false);
    }
}