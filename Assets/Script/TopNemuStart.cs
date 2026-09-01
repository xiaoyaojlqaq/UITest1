using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TopNemuStart : MonoBehaviour
{
    public Text[] texts;
    public int[] startValue;

    int[] values;
    float duration;
    float times;
    bool isFinsh;
    // Start is called before the first frame update
    void Start()
    {
        duration = 5f;
        values = new int[3];
        values[0] = 0;
        values[1] = 0;
        values[2] = 0;
    }

    // Update is called once per frame
    void Update()
    {
        Show();
    }

    void Show()
    {
        if (isFinsh) return;
        times += Time.deltaTime;
        values[0] = (int)Mathf.Lerp(values[0], startValue[0], times / duration);
        values[1] = (int)Mathf.Lerp(values[1], startValue[1], times / duration);
        values[2] = (int)Mathf.Lerp(values[2], startValue[2], times / duration);
        texts[0].text = values[0].ToString();
        texts[1].text = values[1].ToString();
        texts[2].text = values[2].ToString() + "/150";
        if (values[0] == startValue[0] && values[1] == startValue[1] && values[2] == startValue[2])
        {
            isFinsh = true;
        }
    }
}
