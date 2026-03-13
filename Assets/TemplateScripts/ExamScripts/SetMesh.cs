using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SetMesh : MonoBehaviour
{
    // Changes an object's mesh.
    // Purpose: turn object into an apple (or, in this case, a red onion - close enough).
    public void setMesh(Mesh newMesh)
    {
        GetComponent<MeshFilter>().mesh = newMesh;
    }
}
