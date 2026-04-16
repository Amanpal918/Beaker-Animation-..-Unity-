using UnityEngine;
using UnityEngine.Playables;


public class Playinganimation4 : MonoBehaviour

{
    public PlayableDirector timeline4;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnMouseDown()
    {
        Debug.Log("Mouse down on " + gameObject.name);
        if (timeline4 != null)
        {
            timeline4.Play();
        }
     }
}
