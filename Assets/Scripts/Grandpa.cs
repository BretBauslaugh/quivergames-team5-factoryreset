using UnityEngine;

public class Grandpa : MoveToPointObject
{
    private int grandpaHP = 5;
    public float walkingDistance = 50f;
    public override void FindTarget(){
        GameObject[] modules = GameObject.FindGameObjectsWithTag("Module");
        if(modules[0]!=null){
            targetObject = modules[Random.Range(0,modules.Length)];
            /*float closestDistance = 9999999999f;
            foreach(GameObject mod in modules){
                if(target == gameObject || Vector3.Distance(transform.position, mod.transform.position) < closestDistance){
                    closestDistance = Vector3.Distance(transform.position, mod.transform.position);
                    target = mod;
                }
            }*/
            targetPoint = targetObject.transform.position;
            TeleportSelf();
        }
        else{
            Destroy(gameObject);
        }
    }

    private void TeleportSelf(){
        float ranAngle = Random.Range(0f, Mathf.PI * 2f);

        transform.position = new Vector3(targetPoint.x + Mathf.Cos(ranAngle) * walkingDistance, 0f, targetPoint.z + Mathf.Sin(ranAngle) * walkingDistance);
    }

    public override void CheckDistanceFromTarget(){
        transform.position = Vector3.MoveTowards(transform.position,targetPoint,speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPoint) <= destroyDistance)
        {
            if (targetObject.gameObject.CompareTag("Module"))
            {
                targetObject.gameObject.GetComponent<BuildingInstance>().TryDestroy(targetObject);
                Destroy(gameObject);
            }
            Destroy(gameObject);
        }
    }

    public void DamageGrandpa(){
        grandpaHP--;
        if(grandpaHP <= 0){
            Destroy(gameObject);
        }
    }
}
