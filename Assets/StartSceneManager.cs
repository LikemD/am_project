using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartSceneManager : MonoBehaviour
{
    public static StartSceneManager Instance;
    static bool _hasPlayed;

    [SerializeField]
    AudioSource audioSource;
    private static AudioSource _audioSource;

    [SerializeField]
    AudioClip startSceneWelcomeAudio;
    private static AudioClip _startSceneWelcomeAudio;

    // Start is called before the first frame update
    void Start()
    {
        if (!_hasPlayed)
        {
            _audioSource = audioSource;
            _startSceneWelcomeAudio = startSceneWelcomeAudio;
            playWelcomeNote();
        }
    }

    // Update is called once per frame
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void playWelcomeNote()
    {
        StartCoroutine(playWelcomeNoteCR());
    }

    static IEnumerator playWelcomeNoteCR()
    {
        yield return new WaitForSeconds(1.0f);
        _audioSource.clip = _startSceneWelcomeAudio;
        _audioSource.Play();
        _hasPlayed = true;
    }
}
