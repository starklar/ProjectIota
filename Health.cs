using Godot;
using System;

//Keeps track of player HP, the HUD for HP, and sending the signal for game over
//once the player's HP reaches 0
public partial class Health : Node2D
{
    private int _maxHealth = 3;
    private int _health = 3;
    private bool _mercy = false;

    [Export]
    public Timer MercyTimer { get; set; }


    public override void _Ready()
    {
        EventBus.Instance.Hit += HPLoss;
        EventBus.Instance.Heal += HPGain;
    }


    public void NewGame()
    {
        _health = _maxHealth;
        _mercy = false;

        for (int i = 1; i <= _health; i++)
        {
            GetNode<AnimatedSprite2D>("HP" + i).Play("Healthy");
        }
    }

    //Handles changing the HP HUD, keeping track of how much HP the player
    //has, keeping and setting the player into a mercy state to prevent taking too
    //much damage at once, and sending the game over signal once HP reaches 0
    private void HPLoss()
    {
        //Prevents the player from taking too much damage at once
        if (_mercy)
        {
            return;
        }

        GetNode<AnimatedSprite2D>("HP" + _health).Play("Hurt");

        _health -= 1;

        if (_health < 1)
        {
            EventBus.Instance.EmitSignal("GameOver");
            return;
        }

        _mercy = true;

        MercyTimer.Start();
    }

    //Handles gaining HP and preventing overflowing HP
    private void HPGain()
    {
        if (_health >= _maxHealth)
        {
            return;
        }

        _health += 1;

        GetNode<AnimatedSprite2D>("HP" + _health).Play("Healthy");
    }

    //When this timer ends, removes the player's mercy state
    private void OnMercyTimeout()
    {
        _mercy = false;
    }
}
