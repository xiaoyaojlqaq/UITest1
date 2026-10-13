using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoadingManager : MonoBehaviour
{
    public static LoadingManager instance;
    public GameObject loadingCanvas;
    public Image loadImage;
    public Text loadText;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            DontDestroyOnLoad(loadingCanvas);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        loadingCanvas.SetActive(false);
    }

    public void SkipScene(int sceneIndex)
    {
        loadingCanvas.SetActive(true);
        loadImage.fillAmount = 0;
        StartCoroutine(enumerator(sceneIndex));
    }

    IEnumerator enumerator(int sceneIndex)
    {
        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneIndex);
        asyncOperation.allowSceneActivation = false;
        while (!asyncOperation.isDone)
        {
            loadText.text= Mathf.RoundToInt(loadImage.fillAmount * 100) + "%";
            if (loadImage.fillAmount < asyncOperation.progress + 0.1f)
            {
                loadImage.fillAmount += Time.deltaTime*0.2f;
            }
            else
            {
                loadImage.fillAmount = 1;
            }
            if (loadImage.fillAmount == 1)
            {
                asyncOperation.allowSceneActivation = true;
            }
            yield return null;
        }
        loadingCanvas.SetActive(false);
    }
}
