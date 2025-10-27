using UnityEngine;
using System.Collections;

public class Leaf_Script : MonoBehaviour
{
    [SerializeField] private float respawnTime = 5f; // seconds before leaf comes back

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Caterpillar"))
        {
            StartCoroutine(RespawnLeaf());
        }

    }

    private IEnumerator RespawnLeaf()
    {
        yield return new WaitForSeconds(respawnTime);

        // Reactivate the leaf
        gameObject.SetActive(true);
    }
}
