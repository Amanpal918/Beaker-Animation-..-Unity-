using UnityEngine;
using UnityEngine.Playables;

public class particlerun : MonoBehaviour
{
    public Animation _ricedrip;
    public string ricetransfer,BowlMovement ;
    public PlayableDirector timeline;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if (_ricedrip.IsPlaying(ricetransfer )&& _ricedrip.IsPlaying(BowlMovement))
        {
            timeline.Play();
        }
      
    }
}
