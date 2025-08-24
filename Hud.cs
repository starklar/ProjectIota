using Godot;
using System;

//Handles all the main game's HUD elements
public partial class Hud : CanvasLayer
{
    [Export]
    public Label LevelChangeLabel { get; set; }

    [Export]
    public Label ScoreLabel { get; set; }

    [Export]
    public Label FinalScoreLabel { get; set; }

    [Export]
    public Timer VisibileTimer { get; set; }

    [Export]
    public PanelContainer ChangesPanel { get; set; }

    [Export]
    public PanelContainer GameOverPanel { get; set; }

    private int _score = 0;

    public override void _Ready()
    {
        EventBus.Instance.LevelChanges += HUDUpdate;
        EventBus.Instance.GameOver += GameOver;
    }

    private void NewGame()
    {
        _score = 0;
        ScoreLabel.Text = "Score: " + _score;
        ChangesPanel.Hide();
        GameOverPanel.Hide();
    }

    //Updates the HUD to show the player new score and will briefly show a
    //list of differences between levels
    private void HUDUpdate(string text)
    {
        LevelChangeLabel.Text = text;

        _score++;
        ScoreLabel.Text = "Score: " + _score;

        VisibileTimer.Start();
        ChangesPanel.Show();
    }

    //Hides the list of level changes to allow the game to continue without
    //visual obstruction
    private void OnTimerEnd()
    {
        ChangesPanel.Hide();
    }

    private void GameOver()
    {
        FinalScoreLabel.Text = "\nFINAL SCORE:" + _score + "\n";
        GameOverPanel.Show();
    }
}
