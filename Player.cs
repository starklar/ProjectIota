using Godot;
using System;
using System.Diagnostics;

//Handles sending signals for when an enemy attack reaches the player at
//center of the screen
public partial class Player : RigidBody2D
{
    //Sends a signal to the Health node to signify damage when an enemy
    //attack reaches the player
    private void OnBodyEntered(Node body)
    {
        EventBus.Instance.EmitSignal("Hit");
    }

    private void NewGame()
    {
        SetProcess(true);
        Show();
        GetNode<CollisionShape2D>("PlayerCollision").Disabled = false;
    }
}
