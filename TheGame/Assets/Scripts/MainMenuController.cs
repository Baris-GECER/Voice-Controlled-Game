using UnityEngine;
using UnityEngine.SceneManagement; // Bunu mutlaka eklemelisin!

public class MainMenuController : MonoBehaviour
{
    // Start butonuna basýnca çalýþacak fonksiyon
    public void StartGame()
    {
        // "GameScene" yerine oluþturduðun sahnenin tam adýný yaz
        SceneManager.LoadScene("MainLevel");
    }

    public void OptionsGame()
    {
        // "GameScene" yerine oluþturduðun sahnenin tam adýný yaz
        SceneManager.LoadScene("Game Menu");
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        Debug.Log("Oyundan çýkýþ yapýldý!");
    }
}