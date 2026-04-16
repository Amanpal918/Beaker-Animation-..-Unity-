using UnityEngine;
using UnityEngine.Playables;
public class glassanimation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public PlayableDirector glasstimeline;
     [Range(0.1f, 2f)] public float timelineSpeed = 0.5f;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
           if (glasstimeline != null)
        {
            glasstimeline.playableGraph.GetRootPlayable(0).SetSpeed(timelineSpeed);
        }
         

    }
     void OnMouseDown()
    {
        Debug.Log("Mouse down on " + gameObject.name);
        if (glasstimeline != null)
        {

            glasstimeline.Play();

        }
    }
}
