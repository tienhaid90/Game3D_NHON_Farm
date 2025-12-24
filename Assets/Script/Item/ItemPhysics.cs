using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPhysics : MonoBehaviour
{
    [Header("Collider Settings")]
    public Vector3 colliderCenter= new Vector3(0f, -0.5f, 0f);
    public Vector3 colliderSize = new Vector3 (0.1f, 0.1f, 0.1f);

    private BoxCollider boxCollider;
    private Rigidbody rb;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
        rb = GetComponent<Rigidbody>();
        SetupComponents();
    }

    private void SetupComponents()
    {
        if (boxCollider == null) gameObject.AddComponent<BoxCollider>();
        boxCollider = GetComponent<BoxCollider>();

        boxCollider.center = colliderCenter;
        boxCollider.size = colliderSize;

        if (rb == null)
            gameObject.AddComponent<Rigidbody>();
        rb = GetComponent<Rigidbody>();

    }

    private void Update()
    {
        transform.localRotation = Quaternion.identity;
    }
}
