using UnityEngine;

public class BulbOffset : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] float offset;

    void Awake()
    {
        GetComponent<Animator>().SetFloat("CycleOffset", offset);
    }
}