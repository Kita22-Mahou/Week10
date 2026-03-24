using NUnit.Framework;
using System.Collections.Generic;
using Unity.Android.Gradle.Manifest;
using UnityEngine;

public class Gravity : MonoBehaviour
{
    Rigidbody rb;
    const float G = 0.006674f;

    public static List<Gravity> otherObjectsList;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if(otherObjectsList == null)
        {
            otherObjectsList = new List<Gravity>();
        }
        otherObjectsList.Add(this);
    }

    private void FixedUpdate()
    {
        foreach(Gravity obj in otherObjectsList) 
        {
            if (obj != this)
            {
                Attract(obj);
            }
        }

    }

    void Attract(Gravity other)
    {
        Rigidbody otherRb = other.rb;
        Vector3 direction = rb.position - otherRb.position;
        float distane = direction.magnitude;

        if(distane == 0f)
        { return; }

        float forceMeaniude = G * (rb.mass * otherRb.mass) / Mathf.Pow(distane, 2);

        Vector3 GravityForce = forceMeaniude * direction.normalized;

        otherRb.AddForce(GravityForce);
    }
}
