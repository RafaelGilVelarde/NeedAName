using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class CheckQuests : Resource
{
    [Export] string QuestKey;
    [Export] Quest quest;
    [Export] int QuestIndex;
    [Export] bool CheckDate, CheckIfComplete;

    public bool Check()
    {
        bool Aux = false;
        Quest CurrentQuest = ((Array<Quest>)GameManager.Instance.Data.Flags.Dict[QuestKey])[QuestIndex];
        if (CurrentQuest != null)
        {
            if (CheckIfComplete)
            {
                Aux = CurrentQuest.Completed == quest.Completed;
            }
            else if (quest.CompletedQuestStates.Contains(CurrentQuest.CurrentQuestState))
            {
                if (CheckDate)
                {
                    if (CurrentQuest.Base.DayAvailability.Contains((int)GameManager.Instance.Data.Flags.Dict["Date"]))
                    {
                        Aux = true;
                    }
                }
                else
                {
                    Aux = true;
                }
            }            
        }
        return Aux;
    }

}
