using System;
using UnityEngine;

public class SoundsPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private SoundEffect[] _sounds;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public void PlayJump()
    {
        _audioSource.PlayOneShot(_sounds[0].Clip, _sounds[0].Volume);
    }

    public void PlayPickupCoin()
    {
        _audioSource.PlayOneShot(_sounds[1].Clip, _sounds[1].Volume);
    }

    public float PlayDeath()
    {
        _audioSource.PlayOneShot(_sounds[2].Clip, _sounds[2].Volume);

        return _sounds[2].Clip.length;
    }
}

[Serializable]
public struct SoundEffect
{
    public string Name;
    public AudioClip Clip;
    [Range(0f, 2f)] public float Volume;
}
