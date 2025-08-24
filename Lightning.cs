using Godot;
using System;
using System.Threading.Tasks;

//Handles the animation of the player's attacks and preventing rapid firing
public partial class Lightning : AnimatedSprite2D
{
    [Signal]
    public delegate void LightningFinishedEventHandler();

    public void NewGame()
    {
        Hide();
    }

    public async Task Strike()
    {
        Show();
        await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
        Hide();

        EmitSignal(SignalName.LightningFinished);
    }
}
