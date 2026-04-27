using UnityEngine;




public class CustomTransform : MonoBehaviour
{
    public Vector3 Position;
    public Vector3 Rotation;
    public Vector3 Scale;
    public Transform RayTest;
    public float Speed;
    public Vector3 Gravity;
    public Vector3 Velocity;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        Position = transform.localPosition;
        Rotation = transform.localRotation.eulerAngles;
        Scale = transform.localScale;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            RayTest.position = RayTest.position + RayTest.right * Speed * Time.deltaTime;


        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            RayTest.position = RayTest.position + RayTest.right * (-1) * Speed * Time.deltaTime;
        }
        Velocity = Velocity + Time.deltaTime * Gravity;
        if (Physics2D.Raycast(RayTest.position, RayTest.up*(-1), 0.001f))
        {
            Velocity = new Vector3(0, 0, 0);
            Debug.DrawRay(RayTest.position, Gravity);
        }

        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Velocity = Velocity - Gravity;
        }
       
            RayTest.position = RayTest.position + Time.deltaTime * Velocity;
       
         
          
        }

    }

