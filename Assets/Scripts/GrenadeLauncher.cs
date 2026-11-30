using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GrenadeLauncher : MonoBehaviour
{
    public GameObject grenade;
    public Transform boquilla;
    public int fuerzaDisparo;
    private InputSystem_Actions input;


    void Start()
    {
       
    }
    void Update()
    {
        if (input.Player.Interact.WasPressedThisFrame())
        {
            Instantiate(grenade, boquilla.transform.position, boquilla.transform.rotation);
          
            Rigidbody rb = grenade.GetComponent<Rigidbody>();

            rb.AddForce(boquilla.forward * fuerzaDisparo, ForceMode.Impulse);



        }
    }
}
