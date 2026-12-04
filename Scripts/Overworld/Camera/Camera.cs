using Godot;
using System;

public partial class Camera : Camera2D
{
    public Node CameraParent;

    public RemoteTransform2D Remote;

    Tween RemoteTween;
    public override void _EnterTree()
    {
    }
    public override void _Ready()
    {
        if(GameManager.Instance.OverworldCam==null){
            GameManager.Instance.CallDeferred("SetCamera",this);
        }
    }
    public void MoveRemote(Vector2 Move,float duration)
    {
        if (RemoteTween != null)
        {
            if (RemoteTween.IsRunning())
            {
                RemoteTween.Kill();                   
            }
        }
        RemoteTween = CreateTween();
        RemoteTween.TweenProperty(Remote,"position",Move,duration);
    }
}
