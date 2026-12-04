using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

public partial class DialogicCSharp : Node
{
    public static DialogicCSharp instance;
    public Node DialogicRoot;
    Node Styles;
    [Export] Dictionary<string,Variant> DynamicVariables, DefaultDynamicVariables;
    [Export] bool Paused, autoAdvance;
    Callable Check,JumpSignal;
    [Export] Array<string> DialogueStyles; 
    
    [Export] public Array<string> Timelines = new Array<string>();

    Array<Array<InteractEffectResource>> Effects = new Array<Array<InteractEffectResource>>();
    Array<Callable> DisableCallables = new Array<Callable>();
    Array<Array<DialogueVariables>> DVariables = new Array<Array<DialogueVariables>>();
    Array<InputEvent> EventAux = new Array<InputEvent>();
    Callable endAutoAdvance;

    [Signal]
    public delegate void _NextTimelineEventHandler(string Timeline);


    public override void _Ready()
    {
        Callable.From(Setup).CallDeferred();
        JumpSignal = new Callable(this,MethodName.JumpNoStack);
    }
    public async Task StartDialogue(string Timeline, bool Pause, bool auto, Callable Disable, Array<InteractEffectResource> EffectResources = null, Array<DialogueVariables> VariablesSet = null)
    {
        if(EffectResources == null)
        {
            EffectResources = new Array<InteractEffectResource>();
        }
        if(VariablesSet == null)
        {
            VariablesSet = new Array<DialogueVariables>();
        }
        if (!Timelines.Contains(Timeline))
        {
            Timelines.Add(Timeline);
            Effects.Add(EffectResources);
            DisableCallables.Add(Disable);            
            DVariables.Add(VariablesSet);
        }
        if (Timelines.Count == 1)
        {
            Start();
        }
        else
        {
            string Aux = (await ToSignal(this, "_NextTimeline"))[0].ToString();
            if (Aux == Timelines[0])
            {
                Start();
            }          
        }

        void Start()
        {
            if (auto)
            {
                autoAdvance = true;
            }
            Debug.WriteLine("Starting Timeline: "+Timelines[0]);
            DialogicRoot.Connect("signal_event",JumpSignal);
            DialogicRoot.Call("start", Timelines[0]);
            //Node aux= (Node)Styles.Call("get_layout_node");
            //aux.ProcessMode=ProcessModeEnum.Always;
            if(DisableCallables[0].Method != null && DisableCallables[0].Target != null){
                DialogicRoot.Connect("timeline_ended", DisableCallables[0]);
            }
            if (Effects[0]!=null)
            {
                ConnectEffects(Effects[0]);                
            }
            if (DVariables[0] != null)
            {
                for(int i = 0; i < DVariables[0].Count; i++)
                {
                    DialogueVariables AuxVariable = DVariables[0][i];
                    SetVariable(AuxVariable.VariableName,AuxVariable.Category,GameManager.Instance.Data.Flags.Dict[AuxVariable.DictKey]);
                }
            }
            if (Pause)
            {
                Array<PlayerController> party = GameManager.Instance.Characters;
                for (int i = 0; i < party.Count; i++)
                {
                    if (party[i].Leader)
                    {
                        party[i].CallDeferred("EnterExitDialogue", Pause);
                    }
                }
            }            
        }
    }
    public void AutoAdvance(bool On, bool UntilNextInput)
    {
        Node Inputs = GetNode("/root/Dialogic/Inputs");
        RefCounted AutoAdvance = (RefCounted)Inputs.Get("auto_advance");
        RefCounted ManualAdvance = (RefCounted)Inputs.Get("manual_advance");
        if (On)
        {
            if (UntilNextInput)
            {
                AutoAdvance.Set("enabled_until_next_event", true);
            }
            else
            {
                AutoAdvance.Set("enabled_forced", true);
                ManualAdvance.Set("enabled_forced", false);
                AutoAdvance.Set("enabled_until_next_event", false);
                DialogicRoot.Connect("signal_event", endAutoAdvance);
            }
        }
        else
        {
            AutoAdvance.Set("enabled_forced", false);
            autoAdvance = false;
            if (DialogicRoot.IsConnected("signal_event", endAutoAdvance))
            {
                DialogicRoot.Disconnect("signal_event", endAutoAdvance);
            }
        }
    }
    void EndAutoAdvance(string argument)
    {
        if (argument == "EndAuto")
        {
            AutoAdvance(false, false);
        }
    }
    void UnPause()
    {
        if(DisableCallables[0].Method != null && DisableCallables[0].Target != null)
        {
            Debug.WriteLine("Target: " + DisableCallables[0].Target);
            DisableCallables[0].Call();
            DialogicRoot.Disconnect("timeline_ended", DisableCallables[0]);            
        }
        Timelines.RemoveAt(0);
        DVariables.RemoveAt(0);
        DisableCallables.RemoveAt(0);
        if (Effects.Count > 0)
        {
            if (Effects[0] != null)
            {
                DisconnectEffects(Effects[0]);
                for(int i = 0; i < Effects[0].Count; i++)
                {
                    Effects[0][i].EndInteract.Call();
                }
            }
           Effects.RemoveAt(0);            
        }
        DialogicRoot.Disconnect("signal_event",JumpSignal);
        if (Timelines.Count > 0)
        {
            EmitSignal("_NextTimeline", Timelines[0]);
        }
        else
        {
            Resource CurrentTimeline = (Resource)DialogicRoot.Get("current_timeline");
            AutoAdvance(false, false);
            Array<PlayerController> party = GameManager.Instance.Characters;
            for (int i = 0; i < party.Count; i++)
            {
                if (party[i].Leader)
                {
                    party[i].EnterExitDialogue(false);
                }
            }            
        }
    }
    void ManualAdvanceOff()
    {
        if (autoAdvance)
        {
            Node Inputs = GetNode("/root/Dialogic/Inputs");
            Inputs.Call("set_manualadvance", false, false);
        }
    }
    private async void Setup()
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        instance = this;
        DialogicRoot = GetNode("/root/Dialogic");
        DialogicRoot.ProcessMode = ProcessModeEnum.Always;
        Callable unPause = new Callable(this, MethodName.UnPause);
        endAutoAdvance = new Callable(this, MethodName.EndAutoAdvance);
        DialogicRoot.Connect("timeline_ended", unPause);
        Styles = GetNode("/root/Dialogic/Styles");
        for (int i = 0; i < DialogueStyles.Count; i++)
        {
            Resource aux = ResourceLoader.Load(DialogueStyles[i]);
            aux.Call("prepare");
        }

    }
    public void SetVariable(string VariableName, string Folder, Variant Value)
    {
        Node Var = (Node)DialogicRoot.Get("VAR");
        GodotObject Aux = (GodotObject)Var.Get(Folder);
        Aux.Set(VariableName, Value);
    }
    public Variant GetVariable(string VariableName,string Folder){
        Node Var = (Node)DialogicRoot.Get("VAR");
        GodotObject Aux = (GodotObject)Var.Get(Folder);
        return Aux.Get(VariableName);
    }

    public void SetDynamicVariable(string VariableName, Variant Value)
    {
        if (DynamicVariables.ContainsKey(VariableName))
        {
            DynamicVariables[VariableName] = Value;
        }
        else
        {
            DynamicVariables.Add(VariableName,Value);
        }
    }
    public Variant GetDynamicVariable(string VariableName){
        return DynamicVariables[VariableName];
    }
    public void ClearItemVariables()
    {
        for(int i = 0; i < 3; i++)
        {
            SetVariable("ItemName_"+i, "Items", "");
            SetVariable("ItemAmount_"+i,"Number",0);
        }
    }
    public void ConnectEffects(Array<InteractEffectResource> EffectResources)
    {
        for(int i = 0; i < EffectResources?.Count; i++)
            {
                EffectResources[i].ConnectCall();
                DialogicRoot.Connect("signal_event",EffectResources[i].StartInteract);

                //DialogicRoot.Connect("timeline_ended",EffectResources[i].EndInteract);
            }    
    }
    public void DisconnectEffects(Array<InteractEffectResource>EffectResources)
    {
        for(int i = 0; i < EffectResources?.Count; i++)
        {
            DialogicRoot.Disconnect("signal_event",EffectResources[i].StartInteract);
            //DialogicRoot.Disconnect("timeline_ended",EffectResources[i].EndInteract);
        }
    }

    public void JumpNoStack(string argument)
    {
        string[] Jump = argument.Split("_");
        if(Jump[0] == "JumpSignal")
        {
            if (Jump.Count() > 1)
            {
                ((Node)DialogicRoot.Get("Jump")).Call("jump_to_label",Jump[1]);                
            }
        }
    }
}
