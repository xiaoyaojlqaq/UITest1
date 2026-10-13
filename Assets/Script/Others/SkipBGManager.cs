using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkipBGManager : MonoBehaviour
{
    public static SkipBGManager Instance;
    Image Image;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Image = GetComponentInChildren<Image>();
    }

    public void SkipPanel()
    {
        Image.color = new Color(0, 0, 0, 0);
        Image.DOFade(1f, 1f).From();
    }
}
