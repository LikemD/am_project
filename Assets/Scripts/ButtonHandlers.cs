using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonHandlers : MonoBehaviour
{
    [SerializeField] GameObject StartScreen;
    [SerializeField] GameObject LOScreen;
    [SerializeField] GameObject[] pages; // first 4 pages for render texture approach. last 4 pages for canvas approach

    void Start()
    {
        if (Application.platform == RuntimePlatform.Android)
        {
            if (StartScreen.activeInHierarchy) StartScreen.SetActive(false);
            if (LOScreen.activeInHierarchy) LOScreen.SetActive(false);
        }
    }


    public void handleExplore3DPrinterButtonClick()
    {
        StartCoroutine(open3DPrinterScence());
    }

    static IEnumerator open3DPrinterScence()
    {
        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene(1);
    }

    public void handleExit3DPrinterSceneClick()
    {
        StartCoroutine(exit3DPrinterScence());
    }

    static IEnumerator exit3DPrinterScence()
    {
        yield return new WaitForSeconds(1.0f);
        SceneManager.LoadScene(0);
    }

    public void switchPage(int from, int to)
    {
        pages[from].SetActive(false);
        pages[to].SetActive(true);
    }

}
