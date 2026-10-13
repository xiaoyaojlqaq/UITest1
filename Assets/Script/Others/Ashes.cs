using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;

public class Ashes : MonoBehaviour
{
    public Material Material;
    public float edge;
    public float speed;
    ParticleSystem particleSystem;
    // Start is called before the first frame update
    void Start()
    {
        particleSystem = GetComponent<ParticleSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!particleSystem.IsAlive())
        {
            edge = 0;
            particleSystem.Play();
        }
        else
        {
            edge += Time.deltaTime * speed;
        }
        Material.SetFloat("_Edge", edge);
    }
}
