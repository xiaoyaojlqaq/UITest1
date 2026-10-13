using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Unity.Collections.LowLevel.Unsafe;
public class TeamImage : MonoBehaviour,IPointerEnterHandler, IPointerExitHandler
{
    [Header("Team Information")]
    public int numb;
    public int starNumb;
    public Sprite characterSprite;
    public string characterName;
    public string characterDescription;
    [Space(10)]
    RectTransform rectTransform;
    Button button;
    Material material;
    // Start is called before the first frame update
    void Start()
    {
        material = GetComponent<Image>().material;
        button = GetComponent<Button>();
        rectTransform =GetComponent<RectTransform>();
        button.onClick.AddListener(()=>{
            ShowTeamCancvas.Instance.ShowSoloCanvas(numb, characterName, characterDescription, starNumb, characterSprite);
        });
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        rectTransform.DOScale(1.05f, 0.5f);
        material.SetFloat("_Boolean", 1);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        rectTransform.DOScale(1.0f, 0.5f);
        material.SetFloat("_Boolean", 0);

    }
}
