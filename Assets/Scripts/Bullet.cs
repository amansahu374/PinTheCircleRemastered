using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float rotationSpeed;

    public Action<Vector3> act_method;

    private void Start()
    {
        transform.LookAt(FindObjectOfType<Boss>().transform);
    }

    void Update()
    {
        transform.localPosition += transform.forward * Time.deltaTime * speed;

        if (Input.GetKey(KeyCode.W))
        {
            transform.Rotate(Vector3.right, rotationSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            transform.Rotate(Vector3.left, rotationSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(Vector3.down, rotationSpeed * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Finish")
        {
            //hit the face
            act_method(other.ClosestPoint(transform.position));
            Destroy(gameObject);
        }
        else if(other.tag == "boss")
        {
            //hit the body
            act_method(Vector3.one);
        }
        else if(other.tag == "Player" && !other.GetComponent<Bullet>().isActiveAndEnabled)
        {
            //hit self
            act_method(Vector3.zero);
        }
        else if (other.tag == "wall")
        {
            //hit walls
            act_method(Vector3.forward);
        }
    }
}
