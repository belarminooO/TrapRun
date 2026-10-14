using UnityEngine;

public class Audio : MonoBehaviour
{

    public AudioSource source;
    public AudioClip clip;

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.K)){
            source.PlayOneShot(clip);
        }

    }
}
