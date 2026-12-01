using UnityEngine;

public class RISEEE : MonoBehaviour
{
    public float riseSpeed = 1f;

    void FixedUpdate()
    {
        transform.Translate(Vector3.up * riseSpeed * Time.fixedDeltaTime);
    }
}