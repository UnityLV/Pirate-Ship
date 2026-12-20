using System;
using System.Threading;
using Newtonsoft.Json;
using UnityEngine;

[DefaultExecutionOrder(-100)] //before all pools
public class ObjectPoolParentGlobal : MonoBehaviour
{
    private void Awake()
    {
        AutoPool.SetDefaultPoolParen(transform);
    }
}