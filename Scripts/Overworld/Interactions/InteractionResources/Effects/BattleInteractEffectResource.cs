using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;

[GlobalClass]
public partial class BattleInteractEffectResource : InteractEffectResource
{
    [Export] Array<string> BattleStartPaths;
    public override void Ready()
    {
        base.Ready();
    }
    public override void ConnectCall()
    {
        StartInteract = new Callable(this,MethodName.Battle);
        base.ConnectCall();
    }
     void Battle(string argument){
        Array<BattleStart> Battles = new Array<BattleStart>();
        Node AuxNode;
        if (BaseNode != null)
        {
            AuxNode = BaseNode;
        }
        else
        {
            AuxNode = GameManager.Instance.controller.GetTree().CurrentScene;
        }
        for(int i = 0; i < BattleStartPaths.Count; i++)
        {
            Battles.Add((BattleStart)AuxNode.GetNode(BattleStartPaths[i]));
        }
        string[] BattleSplit = argument.Split("_");
        if(BattleSplit[0] == "Fight")
        {
            if (BattleSplit.Length > 1)
            {
                Battles[BattleSplit[1].ToInt()].StartBattle();
            }
            else
            {
                Battles[0].StartBattle();            
            }            
        }
    }
}
