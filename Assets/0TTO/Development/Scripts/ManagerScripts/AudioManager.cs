using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(-6)]
public class AudioManager : MonoBehaviour
{
    #region Singleton
    private static AudioManager _instance;
    public static AudioManager Instance
    {
        get
        {
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {

            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;

        }
    }
    #endregion

    private Queue<AudioSource> _audioSourceQueue;
    private List<AudioSource> _audioSourcesActive;
    [SerializeField] private List<AudioClip> _cliplist;

    private void Start()
    {
        _audioSourceQueue = new Queue<AudioSource>();
        _audioSourcesActive = new List<AudioSource>();

        foreach (Transform child in transform)
        {
            _audioSourceQueue.Enqueue(child.GetComponent<AudioSource>());
        }
    }
    public void Play(AudioClipType audioClipType, bool instantEnqueue = true, bool loop = false, float volume = -1f)
    {
        AudioSource audioSource = GetAudioSource(instantEnqueue);

        audioSource.clip = _cliplist[(int)audioClipType];
        audioSource.Play();
        audioSource.loop = loop;

        if (volume != -1f)
        {
            audioSource.volume *= volume;
        }
    }
    public void SetVolume(float volume)
    {
        foreach (AudioSource audioSource in _audioSourceQueue)
        {
            audioSource.volume = volume;
        }
    }
    public void SetPitch(float pitch)
    {
        foreach (AudioSource audioSource in _audioSourceQueue)
        {
            audioSource.pitch = pitch;
        }
    }

    private AudioSource GetAudioSource(bool instantEnqueue = true)
    {
        if (_audioSourceQueue.TryDequeue(out AudioSource audioSource))
        {
            if (instantEnqueue)
            {
                _audioSourceQueue.Enqueue(audioSource);
            }
            else
            {
                _audioSourcesActive.Add(audioSource);
            }
        }

        return audioSource;
    }
}
public enum AudioClipType
{
    Click,
    SeaWaves,
    DistantWater,
    Splash,
    ShipWrecked,
    Wind,
    TorpedoLaunched,
    //Collect,
    //LevelComplete
}
