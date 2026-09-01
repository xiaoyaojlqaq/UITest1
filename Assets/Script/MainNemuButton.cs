using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.UI;

public class MainNemuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Button Button;
    public RectTransform rectTransform;
    public float chooseScale;


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (StartAnimationDirector.playableDirector.state == PlayState.Playing) return;
        rectTransform.SetAsLastSibling();
        rectTransform.DOScale(chooseScale, 0.5f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rectTransform.DOScale(1, 0.5f);
    }
}
