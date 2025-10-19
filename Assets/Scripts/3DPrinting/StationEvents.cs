using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StationEvents : MonoBehaviour
{
    [SerializeField]
    AudioSource printStationAudio;

    
    [SerializeField]
    AudioClip printStationAudioClip;

    [SerializeField] PrintingSceneEvents evnt = null;
    // Start is called before the first frame update
    void Start()
    {
        printStationAudio.clip = printStationAudioClip;
    }

    void OnTriggerEnter(Collider other)
    {
        if (evnt != null)
        {
            evnt.EnterPrinterPartsStation();
        }
        printStationAudio.Play();
    }

    void OnTriggerExit(Collider exit)
    {
        if (evnt != null)
        {
            evnt.LeavePrinterPartsStation();
        }
        printStationAudio.Stop();
        printStationAudio.clip = printStationAudioClip;
    }
}
