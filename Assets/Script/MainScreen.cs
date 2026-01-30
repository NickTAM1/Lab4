using UnityEngine;
using UnityEngine.SceneManagement;

public class MainScreen : MonoBehaviour
{
    private static MainScreen instance;

    public void ClosePopup()
    {
        SceneManager.LoadScene("CookingScene");
    }
}
