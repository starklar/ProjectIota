using Godot;
using System;

//Handles activating and showing one of the player's three barriers
public partial class Barrier : StaticBody2D
{
    [Export]
    public string BarrierName { get; set; }

    [Export]
    public CollisionShape2D CollisionShape { get; set; }

    public override void _Ready()
    {
        Hide();
        CollisionShape.Disabled = true;

        EventBus.Instance.BarrierUp += BarrierUp;
    }

    private void NewGame()
    {
        Hide();
        CollisionShape.Disabled = true;

        EventBus.Instance.BarrierUp += BarrierUp;
    }

    //Handles whether a barrier should be activated or not based on the name
    //given with the signal
    private void BarrierUp(string barrierName)
    {
        if (barrierName == BarrierName)
        {
            CollisionShape.Disabled = false;
            Visible = true;
        }
        else
        {
            CollisionShape.Disabled = true;
            Hide();
        }
    }
}
