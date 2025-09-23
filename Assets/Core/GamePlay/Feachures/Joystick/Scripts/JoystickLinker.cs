using System;
using UnityEngine;

[RequireComponent(typeof(Joystick))]
public class JoystickLinker : MonoBehaviour
{
    private void Awake()
    {
        Linker.joystick = GetComponent<Joystick>();
    }
}