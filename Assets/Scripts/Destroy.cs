using System.Collections;
using UnityEngine;

public class TimedObjectDestructor : MonoBehaviour
{
    public IEnumerator DestroyRoutine()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        Destroy(gameObject);
    }


    private void Start()
    {
        StartCoroutine(DestroyRoutine());
    }

}
