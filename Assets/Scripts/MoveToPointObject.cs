using UnityEngine;

public class MoveToPointObject : MonoBehaviour
{
    protected GameObject targetObject;
    protected Vector3 targetPoint = new Vector3(0f, 0f, 0f);
    public float speed = 5f;
    public float destroyDistance = 0.5f;

    void Start(){
        FindTarget();
    }

    void Update()
    {
        CheckDistanceFromTarget();
    }

    public virtual void FindTarget(){
        targetPoint = targetObject.transform.position;
    }

    public virtual void CheckDistanceFromTarget(){
        transform.position = Vector3.MoveTowards(transform.position,targetPoint,speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPoint) <= destroyDistance)
        {
            Destroy(gameObject);
        }
    }
}
