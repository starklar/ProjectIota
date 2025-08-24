using Godot;
using System;
using System.ComponentModel;
using System.Threading.Tasks;

//Handles all the game states and player inputs
public partial class MainGame : Node2D
{
    [Export]
    public PackedScene EnemyAttackScene { get; set; }

    [Export]
    public Marker2D LeftMarker { get; set; }

    [Export]
    public Marker2D RightMarker { get; set; }

    [Export]
    public Marker2D BottomMarker { get; set; }

    [Export]
    public Node2D EnemyAttacks { get; set; }

    [Export]
    public AnimatedSprite2D Enemy { get; set; }

    [Export]
    public Sprite2D EnemyBarrier { get; set; }

    [Export]
    public Timer EnemyAttackTimer { get; set; }

    [Export]
    public Timer EnemyVulnerabilityTimer { get; set; }

    [Export]
    public Timer EnemyGloatTimer { get; set; }

    [Export]
    public Health PlayerHealth { get; set; }

    [Export]
    public CanvasLayer StartMenu { get; set; }

    [Export]
    public Lightning LightningAttack { get; set; }

    private bool _isAttacking;

    private int _level;

    private bool _enemyVulnerable;

    private double _minSpeed = 150.0;
    private double _maxSpeed = 250.0;

    private int _mode = 0;

    public override void _Ready()
    {
        LightningAttack.LightningFinished += OnLightningFinished;
        _isAttacking = false;
        EventBus.Instance.LightningStrike += OnLightningStrike;
        EventBus.Instance.GameOver += GameOver;
        _mode = 0;
    }

    //Handles all game inputs and sends signals accordingly
    public override void _UnhandledInput(InputEvent @event)
    {
        //Start menu
        if (_mode == 0)
        {
            if (@event.IsActionPressed("up"))
            {
                StartMenu.Hide();
                NewGame();
            }
        }
        //Main game
        else if (_mode == 2)
        {
            //Player is not allowed to act while in the middle of another attack
            if (_isAttacking)
            {
                return;
            }

            //Sets up a barrier in the signified direction
            if (@event.IsActionPressed("right"))
            {
                EventBus.Instance.EmitSignal("BarrierUp", "Right");
            }

            else if (@event.IsActionPressed("left"))
            {
                EventBus.Instance.EmitSignal("BarrierUp", "Left");
            }

            else if (@event.IsActionPressed("down"))
            {
                EventBus.Instance.EmitSignal("BarrierUp", "Bottom");
            }

            //Attacks the boss. Prevents player from doing anything else until attack animation finishes
            else if (@event.IsActionPressed("up"))
            {
                EventBus.Instance.EmitSignal("BarrierUp", "None");
                LightningAttack.Strike();
                EventBus.Instance.EmitSignal("LightningStrike");
                _isAttacking = true;
            }
        }

        //Game over
        else if (_mode == 3)
        {
            if (@event.IsActionPressed("up"))
            {
                NewGame();
            }
        }
    }

    //Run to reset the game to the base state and send the signal to reset everything
    private async Task NewGame()
    {
        _mode = 1;
        _level = 0;
        _minSpeed = 150.0;
        _maxSpeed = 250.0;
        _enemyVulnerable = false;

        GetTree().CallGroup("NewGame", "NewGame");

        //Awaits to prevent player from moving before all the animations finishes
        await NextLevelAsync();

        _mode = 2;
    }

    private void GameOver()
    {
        EnemyAttackTimer.Stop();
        EnemyVulnerabilityTimer.Stop();
        EnemyGloatTimer.Stop();

        foreach (Node child in EnemyAttacks.GetChildren())
        {
            child.QueueFree();
        }

        _mode = 3;

        Enemy.Play("gloat");
    }

    //Handles every change made for the next level
    private async Task NextLevelAsync()
    {
        _enemyVulnerable = false;

        //Removes all active attacks in the scene to prevent a cheap shot to the player
        foreach (Node child in EnemyAttacks.GetChildren())
        {
            child.QueueFree();
        }

        //Enemy will gloat for less time as the player progresses
        EnemyGloatTimer.Stop();
        EnemyGloatTimer.WaitTime = 5.0 / _level + 0.75;

        //Change the mode to prevent the player from moving before all the animations finish
        _mode = 10;

        await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);

        _level++;

        string text = "\n";

        //Sets up modifiers for the next level
        if (_level % 2 == 0 && _minSpeed < _maxSpeed - 10.0)
        {
            _minSpeed += 10.0;
            text += "ENEMY MIN ATTACK SPEED UP!\n";
        }
        if (_level % 4 == 0 && _maxSpeed < 400.0)
        {
            _maxSpeed += 10.0;
            text += "ENEMY MAX ATTACK SPEED UP!\n";
        }
        if (_level % 3 == 0)
        {
            EventBus.Instance.EmitSignal("Heal");
            text += "YOU HAVE BEEN HEALED!\n";
        }

        if (text == "\n")
        {
            text += "NOTHING TO REPORT!\n";
        }

        //Just to prevent the level change box from proccing when starting a new game
        if (_level > 1)
        {
            EventBus.Instance.EmitSignal("LevelChanges", text);
        }

        EnemyBarrier.Show();

        await ToSignal(GetTree().CreateTimer(3.0f), SceneTreeTimer.SignalName.Timeout);

        _mode = 2;

        //Enemy will attack more frequently as player progresses
        EnemyAttackTimer.WaitTime = 3.0 / _level + 0.5;
        EnemyAttackTimer.Start();

        //Enemy will take longer to enter a vulnerable state as player progresses
        EnemyVulnerabilityTimer.WaitTime = _level + 5;
        EnemyVulnerabilityTimer.Start();

        Enemy.Play("idle");
    }

    //When this timer runs out, enemy will be vulnerable to attack
    private void OnEnemyVulnerabilityTimerTimeout()
    {
        EnemyGloatTimer.Start();
        _enemyVulnerable = true;
        EnemyBarrier.Hide();

        Enemy.Play("gloat");
    }

    //When this timer runs out, enemy will no longer be vulnerable to attacks
    private void OnEnemyGloatTimerTimeout()
    {
        EnemyVulnerabilityTimer.Start();
        _enemyVulnerable = false;

        EnemyBarrier.Show();

        Enemy.Play("idle");
    }

    //When this timer runs out, a new enemy attack will be fired at the player from a random direction
    //with a variable speed
    private void OnEnemyAttackTimerTimeout()
    {
        EnemyAttack enemyAttack = EnemyAttackScene.Instantiate<EnemyAttack>();

        double randomLocation = GD.Randf() * 3;

        float direction;

        if (randomLocation >= 2)
        {
            enemyAttack.Position = LeftMarker.Position;
            direction = LeftMarker.Rotation;
        }
        else if (randomLocation >= 1)
        {
            enemyAttack.Position = RightMarker.Position;
            direction = RightMarker.Rotation;
        }
        else
        {
            enemyAttack.Position = BottomMarker.Position;
            direction = BottomMarker.Rotation;
        }

        enemyAttack.Rotation = direction;

        var velocity = new Vector2(0, (float)GD.RandRange(_minSpeed, _maxSpeed));
        enemyAttack.LinearVelocity = velocity.Rotated(direction);

        EnemyAttacks.AddChild(enemyAttack);
    }

    //When the player tries to attack the enemy
    private void OnLightningStrike()
    {
        if (_enemyVulnerable)
        {
            Enemy.Play("hurt");

            EnemyAttackTimer.Stop();

            NextLevelAsync();
        }
    }

    //Allow the player to make another action once the lightning animation finishes
    private void OnLightningFinished()
    {
        _isAttacking = false;
    }
}
