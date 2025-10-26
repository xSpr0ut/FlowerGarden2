using UnityEngine;

public enum CaterpillarState{Hatching, Walking, Eating};
public class Caterpillar_Script : MonoBehaviour
{

    // variables for movement
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float catapillerSpeed;

    private float t = 0f;
    private bool goingForward = true;

    // variables for egg hatching

    [Header("Sprites")]
    [SerializeField] private Sprite spr_egg;
    [SerializeField] private Sprite spr_caterpillar;

    [Header("Settings")]
    [SerializeField] private float hatchTime = 5f;

    private SpriteRenderer spriteRenderer;
    private bool hasHatched = false;
    private float hatchTimer;

    private CaterpillarState currentCaterpillarState;


    // catapiller stage code
    private void CaterpillarWalkingStage()
    {

        t += (goingForward ? 1 : -1) * catapillerSpeed * Time.deltaTime;
        t = Mathf.Clamp01(t);

        transform.position = Vector3.Lerp(pointA.position, pointB.position, t);

        if (t >= 1f)
        {
            goingForward = false;  
            spriteRenderer.flipX = true;
        } 
        if (t <= 0f)
        {
            goingForward = true;
            spriteRenderer.flipX = false;
        } 


    }


    private void CaterpillarHatchingStage()
    {
        hasHatched = true;

        // change sprite to caterpillar
        spriteRenderer.sprite = spr_caterpillar;
        currentCaterpillarState = CaterpillarState.Walking;

    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        transform.position = pointA.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentCaterpillarState = CaterpillarState.Hatching;

        // hatching code
        spriteRenderer.sprite =spr_egg;
        hatchTimer = hatchTime;

    }

    // Update is called once per frame
    void Update()
    {

        switch (currentCaterpillarState)
        {

            case CaterpillarState.Hatching:

            if (!(hasHatched))
            {
                hatchTimer -= Time.deltaTime;
            }

            if (hatchTimer <= 0f && !(hasHatched))
            {
                CaterpillarHatchingStage();
            }

                break;

            case CaterpillarState.Walking:
                CaterpillarWalkingStage();
                break;


        }
        

    }
}
