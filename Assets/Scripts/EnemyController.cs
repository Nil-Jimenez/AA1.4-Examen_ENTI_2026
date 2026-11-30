using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyController : MonoBehaviour
{
    public float speedRotation;
    public float speed;
    public float stoppingDistance;
    public Transform player;
    private Vector3 followOffset = new Vector3(1, 0, 1);
    private float dist;
    private Animator anim;
    private Rigidbody rb;
    private Collider coll;
    public Rigidbody rb2;


    private void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        coll = GetComponent<Collider>();
       

    }

    void Update()
    {

        dist = Vector2.Distance(transform.position, player.transform.position);

        if (dist <= 3)
        {
            Debug.Log("andar");

            anim.SetFloat("Velocity", speed * 0.1f);
        }
        else
        {
            anim.SetFloat("Velocity", 0);

        }



    }


    private void LateUpdate()
    {

        transform.rotation = Quaternion.Lerp(transform.rotation, player.rotation, speedRotation * Time.deltaTime);
        //Vector3 destino = player.position + followOffset;
        //transform.position = Vector3.Lerp(transform.position, destino, speed * Time.deltaTime);


    }


    public void Kill()
    {
        coll.enabled = false;
        rb.isKinematic = true;
        anim.enabled = false;
        rb2.isKinematic = false;

        Destroy(GetComponent<EnemyController>());
    }
}
