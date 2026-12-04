using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;

[GlobalClass]
public partial class Quest : Resource
{
    [Export] public QuestBase Base {get; private set;}
    [Export] public Array<int> CompletedQuestStates;
    [Export] public int CurrentQuestState;
    [Export] public bool Completed, TurnedIn, InstantlyEmit;
    [Export] public string Timeline;
    [Export] Array<InteractEffectResource> Effects = new Array<InteractEffectResource>();

    Callable DisconnectDialogue, EndTimeline;

    [Signal] public delegate void _TurnInQuestEndedEventHandler();

        public void TurnInQuest()
        {
            if (Completed)
            {
                TurnedIn = true;                
                Base.EndQuest(this);
            }
            if (Timeline != "")
            {
                StartDialogue(Timeline);
            }
            else
            {
                EmitSignal_TurnInQuestEnded();
            }
        }

        public void DisconnectTimeline()
        {
            if (InstantlyEmit)
            {
                EmitSignal("_TurnInQuestended");
            }
        }

    public void UpdateQuestState(int Update, bool Completed)
    {
        Debug.WriteLine("Update: "+Update,"Completed: "+Completed);
        Quest Aux = (Quest)Duplicate();
        Aux.CurrentQuestState = Update;
        Aux.Completed = Completed;
        if (!Aux.CompletedQuestStates.Contains(Update))
        {
            Aux.CompletedQuestStates.Add(Update);
        }
        GameManager.Instance.Data.Flags.ChangeDictArrayFlag(Base.DictKey,new Array<int>{Base.GameID},new Array<Variant>{Aux});
        if (Base.EndDay && Completed)
        {
            Debug.WriteLine("Ending Day");
            GameManager.Instance.Dates.PrepareEndDay();
        }
    }
    public void StartQuest()
    {
        Base.StartQuest(this);   
    }

    public void TriggerCheck(Variant var, bool changed)
    {
        Base.Check(this);
    }


    public void StartDialogue(string TimelineStart)
    {
        EndTimeline = new Callable(this,MethodName.EndDialogue);
        //CheckTimeline = new Callable(this,MethodName.CheckCurrentTimeline);
        //DialogicCSharp.instance.DialogicRoot.Connect("timeline_started",CheckTimeline);
        for(int i = 0; i < Base.Effects[CurrentQuestState].Effects.Count; i++)
        {
            Effects.Add((InteractEffectResource)Base.Effects[CurrentQuestState].Effects[i].Duplicate());
        }
        DialogicCSharp.instance.StartDialogue(TimelineStart,true,false,EndTimeline,Effects);
    }
    public void EndDialogue()
    {
      
    }

}
