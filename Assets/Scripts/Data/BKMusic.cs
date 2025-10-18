using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BKMusic : MonoBehaviour
{
    private static BKMusic instance;
    public static BKMusic Instance => instance;

    private AudioSource bkAudio;
    private void Awake()
    {
        instance = this;
        bkAudio = GetComponent<AudioSource>();
        SetBKAudioIsOpen(DataMgr.Instance.musicData.musicIsOpen);
        SetBKAudioValue(DataMgr.Instance.musicData.musicValue);
    }
    
    //  音乐开关
    public void SetBKAudioIsOpen(bool isOpen)
    {
        bkAudio.mute = !isOpen;
    }

    //  音乐大小
    public void SetBKAudioValue(float value)
    {
        bkAudio.volume = value;
    }
}
