using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AddScreen : MonoBehaviour
{
    private static AddScreen instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void LeftBottomButton()
    {
        Debug.Log("Space for microtransactions.");
    }

    public String MenuScene;
    public String ShopScene;
    public String LeaderboardScene;

    public void loadMain()
    {
        SceneManager.LoadScene(MenuScene);
    }
    public void loadTop()
    {
        SceneManager.LoadScene(ShopScene);
    }
    public void loadShop()
    {
        SceneManager.LoadScene(LeaderboardScene);
    }
}

