using UnityEngine;

public enum ChrysalisState { Forming, Waiting, BreakingOut }
public class Chrysalis_Script : MonoBehaviour
{

    private ChrysalisState currentState;
    private float formingDuration = 2f;
    private float waitingDuration = 5f;
    private float breakingDuration = 2f;
    // private Animation ani;
    private Animator myAnimator;
    private SpriteRenderer sr;

    private float timer = 0f;
    private bool formingAnimationStarted = false;

    [SerializeField] private Sprite spr_chrysalis;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        currentState = ChrysalisState.Forming;
        timer = formingDuration;

        //ani = GetComponent<Animation>();
        myAnimator = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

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
                    Debug.Log("Animation has ended");

                    timer -= Time.deltaTime;

                    if (timer <= 0)
                    {
                        Debug.Log("Timer <= 0");
                        currentState = ChrysalisState.Waiting;
                        timer = waitingDuration;

                        formingAnimationStarted = false;
                    }

                }

                break;

            case ChrysalisState.Waiting:

              //  Debug.Log("WE ARE IN A NEW STATE");
                myAnimator.enabled = false;
                sr.sprite = spr_chrysalis;
                transform.localScale = new Vector3(0.15f, 0.15f, 0.15f);

            /*
                if (timer <= 0)
                {
                    currentState = ChrysalisState.BreakingOut;
                    timer = breakingDuration;
                }
                */
                break;

            case ChrysalisState.BreakingOut:
                if (timer <= 0)
                {
                    // spawn butterfly or new caterpillar
                    Destroy(gameObject);
                }
                break;


        }

    }
}
