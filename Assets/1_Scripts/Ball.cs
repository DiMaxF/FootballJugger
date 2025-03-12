using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Ball", menuName = "Scriptable Objects/Ball")]
public class Ball : ScriptableObject
{
    public Sprite sprite;
    public float mass;
    public PhysicsMaterial2D material;
}
