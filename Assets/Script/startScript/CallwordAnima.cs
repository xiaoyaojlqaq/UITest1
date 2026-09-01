using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class CallwordAnima : MonoBehaviour
{
    Image image;
    // Start is called before the first frame update
    void Start()
    {
        image=GetComponent<Image>();

        Invoke("LoopsFade", (float)enterstartAnimaDirector.playableDirector.duration);
    }

    void LoopsFade()
    {
        image.DOFade(0, 1.5f).SetLoops(-1, LoopType.Yoyo);

    }
}
