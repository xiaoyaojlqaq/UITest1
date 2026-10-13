using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowTeamCancvas : MonoBehaviour
{
    public static ShowTeamCancvas Instance;
    /*
    [Header("Team Information")]
    public int numb;
    public int starNumb;
    public Sprite characterSprite;
    public string characterName;
    public string characterDescription;
    */
    [Space(10)]
    public GameObject soloCanvas;
    public Text numbText;
    public Text NameText;
    public Text descriptionText;
    public RectTransform starTect;
    public RawImage characterImage;

    private void Awake()
    {
      if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ShowSoloCanvas(int numb, string characterName, string characterDescription, int starNumb, Sprite characterSprite)
    {
        SkipBGManager.Instance.SkipPanel();
        soloCanvas.SetActive(true);
        numbText.text = "0" + numb.ToString();//数字
        NameText.text = characterName;//名字
        descriptionText.text = null;//描述
        descriptionText.DOText(characterDescription, 1.5f);
        //星星
        for (int i = 0; i < starTect.childCount; i++)
        {
            Destroy(starTect.GetChild(i).gameObject);
        }
        for (int i = 0; i < starNumb; i++)
        {
            Instantiate(Resources.Load<GameObject>("StartImage"), starTect);
        }
        //背景图
        characterImage.texture = characterSprite.texture;
    }
}
