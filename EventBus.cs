using Godot;
using System;

//Enables the rest of the game to send signals to each other across the tree and between scenes
public partial class EventBus : Node
{
    public static EventBus Instance { get; private set; }

    [Signal]
    public delegate void BarrierUpEventHandler(string barrierName);

    [Signal]
    public delegate void HitEventHandler();

    [Signal]
    public delegate void HealEventHandler();

    [Signal]
    public delegate void LightningStrikeEventHandler();

    [Signal]
    public delegate void GameOverEventHandler();

    [Signal]
    public delegate void LevelChangesEventHandler(string text);

    public override void _Ready()
    {
        Instance = this;
    }
}