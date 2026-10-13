using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

public class FontReplace : MonoBehaviour
{
    public Font FontAsset;
    public Text[] texts;
    // Start is called before the first frame updat


   public void Implement()
    {
        texts = GameObject.FindObjectsOfType<Text>();
        foreach(Text text in texts)
        {
            text.font = FontAsset;
        }
    }
}
