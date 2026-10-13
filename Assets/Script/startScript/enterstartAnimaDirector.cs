using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
public class enterstartAnimaDirector : StartAnimationDirector
{
    private void Update()
    {
        if(playableDirector.state == PlayState.Paused)
        {
            if(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Return))
            {
                LoadingManager.instance.SkipScene(1);
            }
        }
    }
}
