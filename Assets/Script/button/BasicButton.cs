using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;

public class BasicButton : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    public PlayableDirector director;

    RectTransform rectTransform;
    // Start is called before the first frame update
    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (director.state == PlayState.Paused)
        {
            rectTransform.DOScale(1.1f, 0.5f);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rectTransform.DOScale(1f, 0.5f);
    }

    private void OnEnable()
    {
        rectTransform.localScale = Vector3.one;
    }
    private void OnDisable()
    {
        rectTransform.localScale = Vector3.one;
    }
}
