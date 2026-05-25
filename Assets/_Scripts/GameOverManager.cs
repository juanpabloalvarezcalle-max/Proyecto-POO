using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    // Carga la escena del menú principal
    public void VolverAlMenu()
    {
        // Limpiamos las variables de posición para que, si el jugador reinicia, aparezca donde debe
        PlayerPrefs.DeleteKey("PlayerPosX");
        PlayerPrefs.DeleteKey("PlayerPosY");
        PlayerPrefs.Save();

        // Asegúrate de que el nombre de la escena sea exactamente el mismo que tienes guardado
        SceneManager.LoadScene("RAMA VALEN");
    }
}
