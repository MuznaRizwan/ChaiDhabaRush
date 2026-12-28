using UnityEngine;

/// <summary>Plays the short placeholder sounds.</summary>
[RequireComponent(typeof(AudioSource))]
public class Sfx : MonoBehaviour
{
    [SerializeField] private AudioClip tap, ready, serve, wrong, annoyed, rush, win, lose;

    private AudioSource source;

    private void Awake() => source = GetComponent<AudioSource>();

    public void Tap() => source.PlayOneShot(tap);
    public void Ready() => source.PlayOneShot(ready);
    public void Serve() => source.PlayOneShot(serve);
    public void Wrong() => source.PlayOneShot(wrong);
    public void Annoyed() => source.PlayOneShot(annoyed);
    public void Rush() => source.PlayOneShot(rush);
    public void Win() => source.PlayOneShot(win);
    public void Lose() => source.PlayOneShot(lose);
}
