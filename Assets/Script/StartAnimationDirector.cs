using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class StartAnimationDirector : MonoBehaviour
{
    public static PlayableDirector playableDirector;
    // Start is called before the first frame update
    void Awake()
    {
        playableDirector = GetComponent<PlayableDirector>();
    }
}
