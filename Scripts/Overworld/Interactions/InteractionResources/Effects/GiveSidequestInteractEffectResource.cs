using Godot;
using Godot.Collections;
using System.Diagnostics;
using System.Linq;

[GlobalClass]
public partial class GiveSidequestInteractEffectResource : InteractEffectResource
{
    [Export] Array<Quest> quest;

    public override void Ready()
    {
        base.Ready();
    }
    public override void ConnectCall()
    {
        base.ConnectCall();        
        StartInteract = new Callable(this,MethodName.GiveQuest);
    }
    void GiveQuest(string argument)
    {
        string[] Split = argument.Split("_");
        Flags Flags = GameManager.Instance.Data.Flags;

        
        if(Split[0] == "GiveQuest")
        {
            int Index = 0;
            QuestBase BaseQuest;
            if (Split.Length > 1)
            {
                Index = Split[1].ToInt();
            }
            BaseQuest = quest[Index].Base;
            Flags.ChangeDictArrayFlag(BaseQuest.DictKey,new Array<int> {BaseQuest.GameID}, new Array<Variant> {quest[Index].Duplicate()});                
            ((Array<Quest>)Flags.Dict[BaseQuest.DictKey])[BaseQuest.GameID].StartQuest();
        }
    }
}
