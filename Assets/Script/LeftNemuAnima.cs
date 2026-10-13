using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Playables;
using DG.Tweening;

public class LeftNemuAnima : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Button Button;
    public RectTransform rectTransform;
    RawImage rawImage;
    public float chooseScale;
    // Start is called before the first frame update
    void Start()
    {
        rawImage = Button.GetComponentInChildren<RawImage>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (StartAnimationDirector.playableDirector.state == PlayState.Playing) return;
        rectTransform.DOScale(chooseScale, 0.5f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rectTransform.DOScale(1, 0.5f);
    }

}
