using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
public class rightButtonAnima : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler
{

    RectTransform rectTransform;
    public float chooseScale;
    // Start is called before the first frame update
    void Start()
    {
        rectTransform= GetComponent<RectTransform>();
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
