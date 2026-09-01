using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Playables;

public class AvatarAnimation : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler
{
    Button button;

    bool isInButton;

    RectTransform rectTransform;

    [Header("不选择的状态")]
    public Vector3 originRotation;
    public float originScale;

    [Header("选择的状态")]
    public Vector3 chooseRotation;
    public float chooseScale;

    public float offsetZ;

    // Start is called before the first frame update
    void Start()
    {
        button=GetComponent<Button>();
        rectTransform=GetComponent<RectTransform>();
    }


    public void OnPointerEnter(PointerEventData eventData)
    {
        if (StartAnimationDirector.playableDirector.state == PlayState.Playing) return;
        isInButton = true;
        rectTransform.DORotate(chooseRotation, 0.5f);
        rectTransform.DOScale(chooseScale, 0.5f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //if (StartAnimationDirector.playableDirector.state == PlayState.Playing) return;
        isInButton = false;
        rectTransform.DORotate(originRotation, 0.5f);
        rectTransform.DOScale(originScale, 0.5f);
    }

}
