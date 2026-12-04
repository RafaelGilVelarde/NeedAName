using Godot;
using Godot.Collections;
using System;
using System.Linq;

[GlobalClass]
public partial class ChangeSceneInteractEffectResource : InteractEffectResource
{

    [Export] Array<ChangeSceneResource> Scene; 

    public override void ConnectCall()
    {
        base.ConnectCall();
        StartInteract = new Callable(this,MethodName.ChangeScene);
    }

    void ChangeScene(string Change)
    {
        string[] Scenes = Change.Split("_");
        int index = 0;
        if (Scenes[0] == "ChangeScene")
        {
            if(Scenes.Length> 1)
            {
                index = Scenes[1].ToInt();
            }
            GameManager.Instance.SwitchScene(Scene[index].Scene, (int)Scene[index].Area, Scene[index].Position,Scene[index].TransitionColor, Scene[index].PlayerZIndex,Scene[index].LayerOn, Scene[index].MaskOn);            
        }
    }
}
