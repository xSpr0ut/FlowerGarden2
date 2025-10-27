using UnityEngine;
using System.Collections;

public enum ChrysalisState { Forming, Waiting, BreakingOut }
public class Chrysalis_Script : MonoBehaviour
{

    private ChrysalisState currentState;
    private float formingDuration = 8f;
  //  private float waitingDuration = 5f;
   // private float breakingDuration = 2f;
    // private Animation ani;
    private Animator myAnimator;
    private SpriteRenderer sr;

    private float timer = 0f;
    private bool formingAnimationStarted = false;
    private bool changingAnimationStarted = false;
    private bool breakOutAnimation = false;

    [SerializeField] private Sprite spr_chrysalis;
    [SerializeField] private GameObject butterflyPrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        currentState = ChrysalisState.Forming;
        timer = formingDuration;
        transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);

        //ani = GetComponent<Animation>();
        myAnimator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

    }

    private IEnumerator PlayChrysalisAnimationAfterDelay()
    {

        // yield return new WaitForSeconds(1.0f); // short delay to ensure sprite shows first
        sr.sortingOrder = 5;

        myAnimator.Play("Chrysalis_Changing");
        yield return new WaitUntil(() =>
        myAnimator.GetCurrentAnimatorStateInfo(0).IsName("Chrysalis_Changing") &&
        myAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f &&
        !myAnimator.IsInTransition(0)
    );

        currentState = ChrysalisState.BreakingOut;

    }
        
    private IEnumerator PlayChrysalisBreakOutAnimationAfterDelay()
    {

        // yield return new WaitForSeconds(1.0f); // short delay to ensure sprite shows first

        Debug.Log("IEumerator is running");

        myAnimator.Play("Chrysalis_Breaking_Out");
        // checks if the animation ended and if the animation is not transitioning
        yield return new WaitUntil(() =>
        myAnimator.GetCurrentAnimatorStateInfo(0).IsName("Chrysalis_Breaking_Out") &&
        myAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f &&
        !myAnimator.IsInTransition(0));

        if (myAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
        {
            Instantiate(butterflyPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }

    }

    // Update is called once per frame
    void Update()
    {

        switch (currentState)
        {
            case ChrysalisState.Forming:

                if (!formingAnimationStarted)
                {
                    myAnimator.Play("Chrysalis_Forming");
                    formingAnimationStarted = true;
                }

                if (myAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
                {

                    timer -= Time.deltaTime;

                    if (timer <= 0)
                    {
                        currentState = ChrysalisState.Waiting;
                      //  timer = waitingDuration;

                        formingAnimationStarted = false;
                    }

                }

                break;

            case ChrysalisState.Waiting:

                if (!changingAnimationStarted)
                {
                    sr.sprite = spr_chrysalis; 
                    transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                    changingAnimationStarted = true;
                    myAnimator.enabled = true;
                    StartCoroutine(PlayChrysalisAnimationAfterDelay());

                }

                break;

            case ChrysalisState.BreakingOut:

                if (!(breakOutAnimation))
                {
                    breakOutAnimation = true;
                    StartCoroutine(PlayChrysalisBreakOutAnimationAfterDelay());

                }
                
                break;


        }

    }
}
