using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public void LoadCollectionScene()
    {
        SceneManager.LoadScene("BoardScene");
    }

    public void LoadBossScene()
    {
        SceneManager.LoadScene("Boss1");
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
