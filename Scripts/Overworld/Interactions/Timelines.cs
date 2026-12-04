using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class Timelines : Resource
{
    [Export] public Array<string> DialogueTimelines;

    [Export] public Dictionary<string,Variant> TimelineDict;

    [Export] Array<CheckFlags> CheckFlags= new Array<CheckFlags>();
    [Export] Array<CheckQuests> checkQuests = new Array<CheckQuests>();

    public bool CheckTimeline()
    {
        int aux = 0;
        for(int i = 0; i < CheckFlags.Count; i++)
        {
            if (CheckFlags[i].Check())
            {
                aux++;
            }
        }
        for(int i = 0; i < checkQuests.Count; i++)
        {
            if (checkQuests[i].Check())
            {
                aux++;
            }
        }

        return aux == CheckFlags.Count+checkQuests.Count;
    }
    }
