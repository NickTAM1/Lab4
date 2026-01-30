using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InputManager : MonoBehaviour
{
    public String MenuScene;
    public String ShopScene;
    public String LeaderboardScene;

    public void loadMain()
    {
        SceneManager.LoadScene(MenuScene);
    }
    public void loadTop()
    {
        SceneManager.LoadScene(MenuScene);
    }
    public void loadShop()
    {
        SceneManager.LoadScene(MenuScene);
    }
}

