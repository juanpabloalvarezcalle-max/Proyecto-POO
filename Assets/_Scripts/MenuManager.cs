using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public GameObject panelOpciones;
    public GameObject panelControles;
    public GameObject panelNiveles;
    public GameObject panelVolumen;

    public void Jugar()
    {
        SceneManager.LoadScene("EscenaPrincipal");
    }

    public void Opciones()
    {
        panelOpciones.SetActive(true);
        panelControles.SetActive(false);
        panelNiveles.SetActive(false);
        panelVolumen.SetActive(false);
    }

    public void Controles()
    {
        panelControles.SetActive(true);
        panelOpciones.SetActive(false);
        panelNiveles.SetActive(false);
        panelVolumen.SetActive(false);
    }

    public void AbrirNiveles()
    {
        panelNiveles.SetActive(true);
        panelOpciones.SetActive(false);
        panelControles.SetActive(false);
        panelVolumen.SetActive(false);
    }

    public void AbrirVolumen()
    {
        panelVolumen.SetActive(true);
        panelOpciones.SetActive(false);
        panelControles.SetActive(false);
        panelNiveles.SetActive(false);
    }

    public void Volver()
    {
        panelOpciones.SetActive(false);
        panelControles.SetActive(false);
        panelNiveles.SetActive(false); 
        panelVolumen.SetActive(false);
    }

    public void VolverDeNiveles()
    {
        panelNiveles.SetActive(false);
        panelOpciones.SetActive(true);
    }

    public void VolverDeVolumen()
    {
        panelVolumen.SetActive(false);
        panelOpciones.SetActive(true);
    }
}