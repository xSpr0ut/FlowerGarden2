using UnityEngine;
using System.Collections;

public class CoroutineScript : MonoBehaviour
{
    private static CoroutineScript instance;

    public static CoroutineScript Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("CoroutineRunner");
                instance = go.AddComponent<CoroutineScript>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }
}
