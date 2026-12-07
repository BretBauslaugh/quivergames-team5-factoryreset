using UnityEngine;

public class Coin : Can
{
    public override void FindTarget(){
        GameObject[] movePoints = GameObject.FindGameObjectsWithTag("CoinDelivery");
        if(movePoints[0]!=null){
            targetPoint = movePoints[0].transform.position;
        }
    }
}
