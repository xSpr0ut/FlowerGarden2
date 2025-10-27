using UnityEngine;
using System.Collections;

public enum ButterflyState { Flying, Eating, Birthing}

public class Butterfly_Script : MonoBehaviour
{

    [SerializeField] private float butterflySpeed = 1.7f;
    // pollen targetting variables
    private Transform targetPollen;
    private ButterflyState currentButterflyState;
    private int pollenCollected = 0;
    // how many pollens to eat before giving birth
    private int maxPollen = 7;

    // eating code
    private float shakeAmount = 0.1f; // how much it shakes
    private float shakeDuration = 0.3f; // total shake time
    private int shakeFrequency = 10; // how many shakes 
    private Vector3 originalPos;
    private bool isShaking = false;

    private SpriteRenderer sr;

    // finding leaves for birthing
    private Transform targetLeaf;
    [SerializeField] private GameObject caterpillarPrefab;


    // function for finding pollen
    private void ButterflyFlyingStage()
    {

        // finding leaf big sad bro

        // array of all the leaves that exist!
        GameObject[] pollens = GameObject.FindGameObjectsWithTag("Pollen");
        if (pollens.Length == 0)
        {
            Debug.Log("NO POLLEN VERY BAD");
            // return exists the function because no leaves is BAD news
            return;
        }

        // basic comparion for loop
        GameObject closest = null;
        // big number cause we're trying to compare for the smallest
        float shortestDist = Mathf.Infinity;
        Vector3 currentPos = transform.position;

        foreach (GameObject pollen in pollens)
        {

            if (!pollen.activeInHierarchy)
            {
                continue;
            }

            float dist = Vector3.Distance(currentPos, pollen.transform.position);
            if (dist < shortestDist)
            {
                shortestDist = dist;
                closest = pollen;
            }
        }

        // is a closest leaf exists, set it's position here!
        if (closest != null)
        {
            targetPollen = closest.transform;
        }
    }


    // finding the nearest leaves to birth eggs

    private void FindingLeaves()
    {

        // finding leaf big sad bro

        // array of all the leaves that exist!
        GameObject[] leaves = GameObject.FindGameObjectsWithTag("Leaves");
        if (leaves.Length == 0)
        {
            Debug.Log("NO leaves to birth on VERY BAD");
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



    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Pollen"))
        {
            pollenCollected++;
           // other.gameObject.SetActive(false);
            targetPollen = null;
            currentButterflyState = ButterflyState.Eating;

        }
    }
    
    private IEnumerator ShakeCoroutine()
    {
        float timeElapsed = 0f;
        while (timeElapsed < shakeDuration)
        {
            // pick a random offset in x and y
            float offsetX = Random.Range(-shakeAmount, shakeAmount);
            float offsetY = Random.Range(-shakeAmount, shakeAmount);

            transform.localPosition = originalPos + new Vector3(offsetX, offsetY, 0f);

            timeElapsed += shakeDuration / shakeFrequency;
            yield return new WaitForSeconds(shakeDuration / shakeFrequency);
        }

        // reset position
        transform.localPosition = originalPos;
        isShaking = false;
        if (pollenCollected >= maxPollen)
        {
            currentButterflyState = ButterflyState.Birthing;
        }
        else
        {
            currentButterflyState = ButterflyState.Flying;
        }
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        sr = GetComponent<SpriteRenderer>();
        currentButterflyState = ButterflyState.Flying;

    }

    // Update is called once per frame
    void Update()
    {

        switch (currentButterflyState)
        {

            case ButterflyState.Flying:

                if (targetPollen == null || !targetPollen.gameObject.activeInHierarchy)
                {
                    ButterflyFlyingStage();
                }

                if (targetPollen != null)
                {

                    transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPollen.position,
                    butterflySpeed * Time.deltaTime);

                }

                break;

            case ButterflyState.Eating:

              if (!(isShaking))
                {

                    isShaking = true;
                    StopAllCoroutines(); // just in case to stop previous shakes
                    originalPos = transform.localPosition;
                    StartCoroutine(ShakeCoroutine());

                }

                break;

            case ButterflyState.Birthing:

                if (targetLeaf == null)
                {
                    FindingLeaves();
                }

                if (targetLeaf != null)
                {

                    transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetLeaf.position,
                    butterflySpeed * Time.deltaTime);

                    float distanceToLeaf = Vector3.Distance(transform.position, targetLeaf.position);

                    if (distanceToLeaf < 0.1f) // 🐛 threshold for "arrived"
                    {
                        Instantiate(caterpillarPrefab, targetLeaf.position, Quaternion.identity);
                        Destroy(gameObject);
                    }

                }

                break;

        }

    }
}
