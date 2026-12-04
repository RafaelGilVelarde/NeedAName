using Godot;
using System;
using System.ComponentModel;

public partial class MoveCamTrigger : Area2D
{
    [Export] string Group;
    [Export] Vector2 MoveCam;
    [Export] float duration;
    public override void _Ready()
    {
        base._Ready();
        AreaEntered+=OnTriggerEnter;
        AreaExited+=OnTriggerExit;
    }
    public void OnTriggerEnter(Area2D area) {
        if (area.IsInGroup(Group))
        {
            GameManager.Instance.OverworldCam.MoveRemote(MoveCam,duration);
        }
    }
    public void OnTriggerExit(Area2D area) {
        if (area.IsInGroup(Group))
        {
            GameManager.Instance.OverworldCam.MoveRemote(Vector2.Zero,duration);
        }
    }
}
