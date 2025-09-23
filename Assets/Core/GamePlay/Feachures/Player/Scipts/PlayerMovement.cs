using System;
using Rewired;
using Rewired.ComponentControls;
using Rewired.Demos;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private Player player;

    private void Awake()
    {
        player = ReInput.players.GetPlayer("SYSTEM");
        TouchJoystickExample
    }

    private void Update()
    {
        var x = player.GetAxis("Horizontal"); // get input by name or action id
        var y = player.GetAxis("Vertical");
        
        Debug.Log( x + " " + y);
    }
}