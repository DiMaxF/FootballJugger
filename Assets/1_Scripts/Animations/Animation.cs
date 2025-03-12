using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Animation : MonoBehaviour
{
    public abstract void Animate<T>(T param);
}
