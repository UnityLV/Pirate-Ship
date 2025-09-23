using System;
using UnityEngine;

public class PlayerLinker : MonoBehaviour
{
    private void Awake()
    {
        Linker.player = transform;
    }
}
