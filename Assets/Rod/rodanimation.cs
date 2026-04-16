using UnityEngine;
using UnityEngine.Playables;

public class rodanimation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayableDirector timeline;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnMouseDown()
    {
        Debug.Log("Mouse down on " + gameObject.name);
        if (timeline != null)
        {
            timeline.Play();
        }
    }
}
