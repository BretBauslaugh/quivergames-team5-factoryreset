using UnityEngine;

public class Can : MoveToPointObject
{
    public int RagdollTimer = 50;

    void FixedUpdate(){
        RagdollTimer--;
    }

    public override void CheckDistanceFromTarget(){
        if(RagdollTimer <= 0){
            base.CheckDistanceFromTarget();
        }
    }

    public override void FindTarget(){
        GameObject[] movePoints = GameObject.FindGameObjectsWithTag("CanDelivery");
        if(movePoints[0]!=null){
            targetPoint = movePoints[0].transform.position;
        }
    }
}
