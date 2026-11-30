using UnityEngine;

public class Can : MoveToPointObject
{
    public override void FindTarget(){
        GameObject[] movePoints = GameObject.FindGameObjectsWithTag("CanDelivery");
        if(movePoints[0]!=null){
            targetPoint = movePoints[0].transform.position;
        }
    }
}
