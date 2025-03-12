
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class View : MonoBehaviour
{
    
    public abstract void Init<T>(T data);
    public abstract void UpdateUI();

     
}
