using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using DG.Tweening;

public class EnterButton : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    public float chooseScale;
    RectTransform rectTransform;
    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (enterstartAnimaDirector.playableDirector.state == PlayState.Playing) return;
        rectTransform.DOScale(chooseScale, 0.5f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rectTransform.DOScale(1, 0.5f);
    }
}
