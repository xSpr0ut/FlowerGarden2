using UnityEngine;
using System.Collections;

public class Pollen_Script : MonoBehaviour
{

    [SerializeField] private float respawnTime = 7f; // seconds before leaf comes back

    private SpriteRenderer sr;
    private Collider2D col;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Butterfly"))
        {

            sr.enabled = false;
            col.enabled = false;

            StartCoroutine(RespawnPollen());
        }

    }

    private IEnumerator RespawnPollen()
    {
        yield return new WaitForSeconds(respawnTime);

        // Reactivate the leaf
        sr.enabled = true;
        col.enabled = true;
    }



}
