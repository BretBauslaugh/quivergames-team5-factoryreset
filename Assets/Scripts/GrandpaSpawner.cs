using UnityEngine;

public class GrandpaSpawner : MonoBehaviour
{

    public GameObject grandpa;
    private int testTimer = 300;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        testTimer--;
        if(testTimer == 0){
            
        }
    }

    public void SpawnGrandpa(){
        Instantiate(grandpa, gameObject.transform.position, Quaternion.identity);
    }
}
