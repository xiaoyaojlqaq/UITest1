using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;

public class UnderNemuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    RectTransform rectTransform;
    public float chooseScale;

    public float originPosY;
    public float offsetY;
    // Start is called before the first frame update
    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (StartAnimationDirector.playableDirector.state == PlayState.Playing) return;
        rectTransform.DOScale(chooseScale, 0.5f);
        rectTransform.DOAnchorPosY(originPosY + offsetY, 0.5f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rectTransform.DOScale(1, 0.5f);
        rectTransform.DOAnchorPosY(originPosY, 0.5f);
    }
}

