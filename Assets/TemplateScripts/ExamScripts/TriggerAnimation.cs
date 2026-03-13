using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerAnimation : MonoBehaviour
{

    private Transform _itemTransform;
    private int rotationSpeed = 100;

    public DuplicationScript d;

    void Update()
    {
        if (d.getPoints() >= 3)
        {
            _itemTransform = this.GetComponent<Transform>();
            _itemTransform.Rotate(rotationSpeed * Time.deltaTime, 0, 0);
        }
    }
}
