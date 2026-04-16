using UnityEngine;
using UnityEngine.Playables;

public class animationPlaying : MonoBehaviour
{
    // public Animator polysurface3Animator;
    // public Animator polysurface4Animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // public Animator _animator1;
    // public Animator _animator2;

    public PlayableDirector timeline;
  [Range(0.1f, 2f)] public float timelineSpeed = 0.5f;
   
    void Start()
    {
    //    timeline = GetComponent<PlayableDirector>();
    }
    // if (_animator1 == null || _animator2 == null)
    // {
    //     Animator[] animators = GetComponentsInChildren<Animator>();
    //     if (animators.Length >= 2)
    //     {
    //         _animator1 = animators[0];
    //         _animator2 = animators[1];
    //     }
    // }


    // Update is called once per frame
    void Update()
    {
            if (timeline != null)
        {
            timeline.playableGraph.GetRootPlayable(0).SetSpeed(timelineSpeed);
        }
         }

    void OnMouseDown()
    {
        Debug.Log("Mouse down on " + gameObject.name);
        if (timeline != null)
        {

            timeline.Play();
            
        }
      

        // Tell the parent controller to play all animations



            // else
            // {
            //     Debug.LogWarning("No PlayableDirector component found on " + gameObject.name);
            // }

            // Debug.Log("Mouse down on " + gameObject.name);
            // _animator1.SetTrigger("PlayAnime");
            // _animator2.SetTrigger("PlayAnime");
    }

        // void Update()
        // {
        //     // Check for mouse click
          
    
  //      if (Input.GetMouseButtonDown(0))
    //   {//
    //     // polysurface3Animator.Play("ricetransfer");
    //     // polysurface4Animator.Play("BowlMovement");
    //     _animator.SetTrigger("PlayAnime");
    //     _animator.SetTrigger("PlayAnime");

    //     }
    // void OnMouseDown()
    // {
    //     Debug.Log("Mouse down on " + gameObject.name);
    //     // _animator.SetTrigger("PlayAnime");
    //     polysurface3Animator.SetTrigger("PlayAnime");
    //     polysurface4Animator.SetTrigger("PlayAnime");

    //     }

    // if (GameObject.Find("polysurface4") )
    // {
    //     polysurface3Animator = GameObject.Find("polysurface3").GetComponent<Animator>();
    //    if( Input.GetMouseButtonDown(0));
    //     {

    //     polysurface3Animator.SetTrigger("PlayAnime");
    //     polysurface4Animator.SetTrigger("PlayAnime");
    //    }
 }

