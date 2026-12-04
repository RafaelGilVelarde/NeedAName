using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;

[GlobalClass]
public partial class ChangeQuestInteractEffectResource : InteractEffectResource
{
    [Export] Array<string> QuestKey;
    [Export] Array<int> QuestInt, QuestState;

    [Export] Array<bool> SetComplete;

    public override void ConnectCall()
    {
        base.ConnectCall();
        StartInteract = new Callable(this,MethodName.change);

    }
    void change(string argument)
    {
        Debug.WriteLine("Change Argument: "+argument);
        string[] Split = argument.Split("_");
        Dictionary<string,Variant> Dict = GameManager.Instance.Data.Flags.Dict;
        if(Split[0] == "ChangeQuest")
        {
            int Index = 0;
            if (Split.Length > 1)
            {
                Index = Split[1].ToInt();
            }
            Debug.WriteLine("Quest index: "+QuestInt[Index]);
            Debug.WriteLine("Quest: "+(Array<Quest>)Dict[QuestKey[Index]]);
            ((Array<Quest>)Dict[QuestKey[Index]])[QuestInt[Index]].UpdateQuestState(QuestState[Index],SetComplete[Index]);

        }
    }

}
