using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;

[GlobalClass]
public partial class ItemInteractEffectResource : InteractEffectResource
{
    [Export] protected string KeyGameID;
    [Export] bool Delete;
    [Export] public Array<Array<Items>> ItemsToGive = new Array<Array<Items>>();
    protected Interact interact;
    protected int Index;
    public override void Ready()
    {
        base.Ready();
        Dictionary<string,Variant> ItemGiven = GameManager.Instance.Data.Flags.Dict;
        if(typeof(Interact).IsAssignableFrom(BaseNode.GetType()))
        {
            interact = (Interact)BaseNode;            
        }
 
        if(KeyGameID != "None")
        {
            if((bool)ItemGiven[KeyGameID])
            {
                if(interact != null)
                {
                    interact.SpokenTo=true;                
                }
                Destroy();
            }            
        }
        interact?.AnimatorTree?.Set("parameters/conditions/Taken",interact.SpokenTo);
    }
    public override void ConnectCall()
    {
 
        if (KeyGameID != "None")
        {
            DialogicCSharp.instance.SetVariable("ItemGiven", "Items", GameManager.Instance.Data.Flags.Dict[KeyGameID]);            
        }

        StartInteract = new Callable(this,MethodName.Action);
        base.ConnectCall();
    }

    public virtual void Action(string argument){
        string[] ItemSplit = argument.Split("_");
        Debug.WriteLine("Argument: "+ItemSplit[0]);
        if (ItemSplit.Length > 1)
        {
            Index = ItemSplit[1].ToInt();
        }
        if(ItemSplit[0] == "GiveItem")
        {
            Debug.WriteLine("Giving Item");
            Array<TypedItemList> ItemLists = GameManager.Instance.Data.items;
                for(int i = 0;i<ItemsToGive[Index].Count;i++){
                    ItemLists[(int)ItemsToGive[Index][i].Base.type].AddItem(ItemsToGive[Index][i]);
                }

            if (KeyGameID != "None")
            {
                GameManager.Instance.Data.Flags.Dict[KeyGameID] = true;                            
            }
            DialogicCSharp.instance.SetVariable("ItemCount", "Number", Mathf.CeilToInt(ItemsToGive[Index].Count/3.0f));
            SetItemVariable();            
            interact.AnimatorTree?.Set("parameters/conditions/Taking",true);
        }
        if(argument == "Loop")
        {
            Loop();
        }
        if(argument == "Delete")
        {
            Destroy();
        }
    }

    void SetItemVariable()
    {
        DialogicCSharp Instance = DialogicCSharp.instance;
        Instance.ClearItemVariables();
        int AuxIndex = Mathf.CeilToInt(ItemsToGive[Index].Count/3.0f)-(int)Instance.GetVariable("ItemCount","Number");
        int DialogueIndex = 0;
        Debug.WriteLine("Dialogues: "+(int)Instance.GetVariable("ItemCount","Number"));
        Debug.WriteLine("Dialogues: "+Mathf.CeilToInt(ItemsToGive[Index].Count/3.0f));
        for(int i = AuxIndex*3; i < Mathf.Clamp(AuxIndex*3+3,0,ItemsToGive[Index].Count); i++)
        {
            Debug.WriteLine("Index: "+i);
            Debug.WriteLine("Itemcount: "+ItemsToGive[Index].Count);
            Instance.SetVariable("ItemName_"+DialogueIndex, "Items", Tr(ItemsToGive[Index][i].Base.Name));
            int aux = ItemsToGive[Index][i].Amount;
            Instance.SetVariable("ItemAmount_"+DialogueIndex,"Number",aux);
            DialogueIndex++;
        }
    }
    void Loop()
    {
        DialogicCSharp Instance = DialogicCSharp.instance;
        Instance.SetVariable("ItemCount", "Number", Mathf.Clamp((int)Instance.GetVariable("ItemCount","Number")-1,0,Mathf.Inf));
        Instance.ClearItemVariables();
        Debug.WriteLine("LoopVariable: "+Instance.GetVariable("ItemCount","Number"));
        SetItemVariable();
        Debug.WriteLine("LoopVariable: "+Instance.GetVariable("ItemCount","Number"));
    }
    
    public override void DisconnectCall()
    {
        base.DisconnectCall();
        DialogicCSharp.instance.ClearItemVariables();
        Index = 0;
        Destroy();
    }
    void Destroy(){
        if(Delete){
            Debug.WriteLine("Destroying");
            BaseNode.GetParent().QueueFree();
        }
    }
}
