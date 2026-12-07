using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject screenCracks;
    IEnumerator delay()
    {
        screenCracks.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
   public void playGame()
    {
        StartCoroutine(delay());
    }

    public void quitGame ()
    {
        Debug.Log("QUIT");
        Application.Quit();
    }
}
