using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;
using System.Linq;

public partial class InteractText : Interact
{
    [Export] protected Array<Timelines> TimelineGroup;
    [Export] protected int TimelineGroupIndex, TimelineIndex;
    [Export] protected string Timeline = "Test";
    [Export] bool PauseWhenDialogue, Turn;
  
    [Export] Array<DialogueVariables> Variables;
    [Export] Array<InteractEffectResource> EffectResources = new Array<InteractEffectResource>();


    Callable disable;
    public override void _Ready()
    {
        base._Ready();
        disable = new Callable(this, MethodName.Disable);

        for(int i = 0; i < EffectResources.Count; i++)
        {
            EffectResources[i].BaseNode = this;
            EffectResources[i].Ready();
        }

    }


    public override void interact(OverworldController Player)
    {
        if (Turn)
        {
            FacingDirection = Player.FacingDirection * -1;
            if (FacingDirection.X != 0)
            {
                Flip();
            }
            AnimatorTree?.Set("parameters/Idle/blend_position", new Vector2(FacingDirection.X, -FacingDirection.Y));
        }
                Array<PlayerController> party = GameManager.Instance.Characters;
        for (int i = 0; i < party.Count; i++)
        {
            if (party[i].Leader)
            {
                party[i].InteractCollider.GetChild<CollisionShape2D>(0).Disabled = true;
            }
        }

        for(int i = 0; i < TimelineGroup.Count; i++)
        {
            if (TimelineGroup[i].CheckTimeline())
            {
                TimelineGroupIndex = i;
            }
        }


        if (SpokenTo && TimelineIndex < TimelineGroup[TimelineGroupIndex].DialogueTimelines.Count - 1)
        {
            TimelineIndex++;
        }
        Enable(TimelineIndex);
        SpokenTo = true;

 
    }

    public void Enable(int id)
    {
        Timeline = TimelineGroup[TimelineGroupIndex].DialogueTimelines[id];
        Debug.WriteLine("Tiemline: " + Timeline + " id: " + id + " count: " + TimelineGroup[TimelineGroupIndex].DialogueTimelines.Count);
        DialogicCSharp DialogicInstance = DialogicCSharp.instance;
        DialogicInstance.StartDialogue(Timeline, PauseWhenDialogue, false,disable,EffectResources);
    }
    public virtual void Disable()
    {
        Debug.WriteLine("Disabling");
        SetFlags();
        Array<PlayerController> party = GameManager.Instance.Characters;
        for (int i = 0; i < party.Count; i++)
        {
            if (party[i].Leader)
            {
                party[i].InteractCollider.GetChild<CollisionShape2D>(0).Disabled = false;
            }
        }
    }
    protected virtual void Flip()
    {
        if (FacingDirection.X / Mathf.Abs(FacingDirection.X) > 0 != FacingRight)
        {
            Scale = new Vector2(Scale.X * -1, Scale.Y);
            FacingRight = !FacingRight;
        }
    }

    void SetFlags()
    {
        Timelines timeline = TimelineGroup[TimelineGroupIndex];
        Flags flags = GameManager.Instance.Data.Flags;
        if (timeline.TimelineDict != null)
        {
            for(int i = 0; i < timeline.TimelineDict.Keys.Count; i++)
            {
                string KeyAux = timeline.TimelineDict.Keys.ElementAt(i);
                flags.ChangeDictFlag(KeyAux,timeline.TimelineDict[KeyAux]);
            }            
        }
    }

}
