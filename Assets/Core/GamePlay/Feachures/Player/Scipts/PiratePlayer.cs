using System;
using UnityEngine;

public class PiratePlayer : MonoBehaviour
{
    public static PiratePlayer Me;
    private void Awake()
    {
        Me = this;
    }
}
