using System;
using Unity.Mathematics;
using UnityEngine;

public enum CaterpillarState{Hatching, Walking, Eating};
public class Caterpillar_Script : MonoBehaviour
{

    // variables for movement
    // [SerializeField] private Transform pointA;
    // [SerializeField] private Transform pointB;
    [SerializeField] private float caterpillarSpeed = 1.2f;
    // leaf targetting variables
    private Transform targetLeaf;

    //  private float t = 0f;
    // private bool goingForward = true;

    // variables for egg hatching

    [Header("Sprites")]
    [SerializeField] private Sprite spr_egg;
    [SerializeField] private Sprite spr_caterpillar;

    [Header("Settings")]
    [SerializeField] private float hatchTime = 5f;

    private SpriteRenderer spriteRenderer;
    private bool hasHatched = false;
    private float hatchTimer;

    // variables for growing phase

    [SerializeField] private Vector3 startScale = new Vector3(0.05f, 0.05f, 0.05f);
    [SerializeField] private Vector3 targetScale = new Vector3(0.09f, 0.09f, 0.09f);
    [SerializeField] private float growthSpeed = 0.25f;
    [SerializeField] private float growthIncrement = 0.04f;
    [SerializeField] private GameObject chrysalisPrefab;

    private bool isGrowing;
    // number of times caterpillar has eaten
    private int fedCount = 0;

    private CaterpillarState currentCaterpillarState;


    // caterpillar stage code
    private void CaterpillarWalkingStage()
    {

        // finding leaf big sad bro

        // array of all the leaves that exist!
        GameObject[] leaves = GameObject.FindGameObjectsWithTag("Leaf");
        if (leaves.Length == 0)
        { 
            Debug.Log("NO LEAF VERY BAD");
            // return exists the function because no leaves is BAD news
            return;
        }

        // basic comparion for loop
        GameObject closest = null;
        // big number cause we're trying to compare for the smallest
        float shortestDist = Mathf.Infinity;
        Vector3 currentPos = transform.position;

        foreach (GameObject leaf in leaves)
        {
            float dist = Vector3.Distance(currentPos, leaf.transform.position);
            if (dist < shortestDist)
            {
                shortestDist = dist;
                closest = leaf;
            }
        }

        // is a closest leaf exists, set it's position here!
        if (closest != null)
        {
            targetLeaf = closest.transform;
        }
    }


    private void CaterpillarHatchingStage()
    {
        hasHatched = true;

        // change sprite to caterpillar
        spriteRenderer.sprite = spr_caterpillar;

        // force the scale back to what you want
        transform.localScale = startScale;
        currentCaterpillarState = CaterpillarState.Walking;

    }


    private void growingStage()
    {

        if (isGrowing)
        {
            // smoothly move toward target size
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, growthSpeed * Time.deltaTime);

            // stops the caterpillar's growth when close enough
            if (Vector3.Distance(transform.localScale, targetScale) < 0.01f)
            {
                fedCount += 1;

                if (fedCount < 3)
                {
                    targetScale += Vector3.one * growthIncrement;
                    currentCaterpillarState = CaterpillarState.Walking;
                } else if (fedCount >= 3)
                {

                    Instantiate(chrysalisPrefab, transform.position, Quaternion.identity);
                    Destroy(gameObject);

                }

                isGrowing = false;
            }
        }
    }


 private void OnTriggerEnter2D(Collider2D other)
    {


        if (other.CompareTag("Leaf"))
        {
            isGrowing = true;
            other.gameObject.SetActive(false);
            targetLeaf = null;
            currentCaterpillarState = CaterpillarState.Eating;
           
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

       // transform.position = pointA.position;
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentCaterpillarState = CaterpillarState.Hatching;

        // hatching code
        spriteRenderer.sprite = spr_egg;
        hatchTimer = hatchTime;

        // growing phase
        transform.localScale = startScale;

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

                // If no target leaf, find one
                if (targetLeaf == null)
                {
                    CaterpillarWalkingStage();
                }

                
            
                if(targetLeaf != null)
                {
                    
                    // Flip sprite based on direction
                    if (spriteRenderer != null)
                    spriteRenderer.flipX = (targetLeaf.position.x < transform.position.x);


                    transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetLeaf.position,
                    caterpillarSpeed * Time.deltaTime);

                }
                break;


            case CaterpillarState.Eating:
                growingStage();

                break;


        }
        

    }
}
