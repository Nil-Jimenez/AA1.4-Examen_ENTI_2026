using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float speedRotation;
    public Transform target;
    private Rigidbody playerRigidbody;
    public Transform capsule;

    private InputSystem_Actions input;
    private Vector2 moveInput;


    private void Awake()
    {
        input = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        input.Enable();
    }

    private void Start()
    {

        playerRigidbody = GetComponent<Rigidbody>();
    }

    void Update()
    {        
        moveInput = input.Player.Move.ReadValue<Vector2>();
       
        Vector2 relativePos = target.position - capsule.transform.position;

        Quaternion rotation = Quaternion.LookRotation(relativePos, Vector2.up);
        capsule.transform.rotation = rotation;
    }

    private void FixedUpdate()
    {
        Movement();
    }

    private void Movement()
    {
        Vector3 mov = new Vector3(moveInput.x, 0, moveInput.y);
        transform.Translate(mov * speed * Time.deltaTime);

    }



    private void OnDisable()
    {
        input.Disable();
    }
}
