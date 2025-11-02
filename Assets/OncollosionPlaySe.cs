using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OncollosionPlaySe : MonoBehaviour
{
    [SerializeField] private AudioClip audioClip01;

    [SerializeField] private AudioPlayer audioPlayer;
    [SerializeField] private float volume = 1.0f; 

    // Start is called before the first frame update
    void Start()
    {
        if(audioPlayer == null)
        {
            audioPlayer = FindObjectOfType<AudioPlayer>();
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        audioPlayer.PlayAudio(audioClip01, volume);
    }


    // Update is called once per frame
    void Update()
    {

    }
}

