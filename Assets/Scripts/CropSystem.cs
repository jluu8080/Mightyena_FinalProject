using UnityEngine;

public class CropSystem : MonoBehaviour
{

    private float MoveUp = 0;
    private float Timer = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Timer += Time.deltaTime; //Adds the time in between per frame which is roughly ~1 second per (#)fps. Ex. 60fps = ~1 second, 120fps = ~1 second, & so on...

        //Timer itself (repeating every 5 seconds)
        if (Timer >= 5f)
        {
            Debug.Log("5 Seconds Passed...");
            //Moves the crop up 0.10 units up until at the ideal Y-Value: 0.40 Units
            if (MoveUp < 4f)
            {
                transform.position += Vector3.up * 0.10f; //O.416 - is the idea Y-Value for the Carrot to be popping out at the moment
                MoveUp += 1f;
                Debug.Log("I moved 0.10 units!");
            }

            Debug.Log("Timer Reset...");
            Timer = 0f;
            
        }

       

    }
}
