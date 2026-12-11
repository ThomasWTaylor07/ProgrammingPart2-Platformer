using UnityEngine;

public class ColliderDetection : MonoBehaviour
{

    public bool onHit;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        onHit = false;

    }

    public void OnTriggerExit2D(Collider2D collision)
    {
       onHit = true;
    }
}
