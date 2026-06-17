using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;
    public AudioSource audioSource;
    public AudioClip coinBurstClip;
    public AudioClip cardServingClip;


    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
    }



}
