using UnityEngine;

public class TrainerBody : MonoBehaviour
{
    [SerializeField] Camera camera;
    [SerializeField] float Y_Offset = -1.15f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = camera.transform.position + new Vector3(0, Y_Offset, 0);
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, camera.transform.eulerAngles.y+180, transform.eulerAngles.z);
    }
}
