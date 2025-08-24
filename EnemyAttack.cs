using Godot;
using System;

//Handles making an enemy attack disappear upon contact with anything
//(either the player or one of the player's barriers)
public partial class EnemyAttack : RigidBody2D
{
    private void OnBodyEntered(Node body)
    {
        QueueFree();
    }
}
