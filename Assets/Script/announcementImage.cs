using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.UI;

public class announcementImage : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    public Color chooseColor;
    public Color originColor;

    public Image[] images;

    public RectTransform[] rectTransforms;
    public float offsetY;

    public Vector3 preparePos;
    public Vector3 choosePos;

    public Image[] announcementImages;

    int chooseIndex;
    // Start is called before the first frame update
    void Start()
    {
        chooseIndex = 0;
        InvokeRepeating("IndexChange", 3, 5);
    }

    void IndexChange()
    {
        images[chooseIndex].DOColor(originColor, 0.2f);
        ChangeAnima(false);
        chooseIndex += 1;
        if(chooseIndex >= images.Length)
        {
            chooseIndex = 0;
        }
        ChangeAnima(true);
        images[chooseIndex].DOColor(chooseColor, 0.2f);
    }

    void ChangeAnima(bool isChooseThisImage)
    {
        if (!isChooseThisImage)
        {
            announcementImages[chooseIndex].GetComponent<RectTransform>().DOAnchorPosY(offsetY, 1f);
            announcementImages[chooseIndex].DOFade(0, 0.5f);
            announcementImages[chooseIndex].raycastTarget = false;
        }
        else
        {
            announcementImages[chooseIndex].GetComponent<RectTransform>().anchoredPosition = preparePos;
            announcementImages[chooseIndex].GetComponent<RectTransform>().DOAnchorPos(choosePos, 0.8f);
            announcementImages[chooseIndex].DOFade(1, 1.5f);
            announcementImages[chooseIndex].raycastTarget = true;

        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (StartAnimationDirector.playableDirector.state == PlayState.Playing) return;
        announcementImages[chooseIndex].GetComponent<RectTransform>().DOScale(1.05f, 0.5f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        announcementImages[chooseIndex].GetComponent<RectTransform>().DOScale(1f, 0.5f);
    }
}
