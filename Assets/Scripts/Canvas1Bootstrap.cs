using UnityEngine;

[DefaultExecutionOrder(-100)]
public class Canvas1Bootstrap : MonoBehaviour
{
    void Awake()
    {
        Canvas1Builder.Init(gameObject);
        Destroy(this);
    }
}
