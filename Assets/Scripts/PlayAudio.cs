using UnityEngine;

public class PlayAudio : MonoBehaviour
{
    public GameObject audioObj;
    public GameObject audioClickObj;

    public void DropAudio()
    {
        Instantiate(audioObj, transform.position, transform.rotation);
    }

    public void DropClickAudio()
    {
        Instantiate(audioClickObj, transform.position, transform.rotation);
    }
}
