using Godot;
using Godot.Collections;
using System;

public partial class TriggerGive : Node
{
    [Export] Array<ObjectToGive> Objects;

    DataManager Data;

    public override void _Ready()
    {
        base._Ready();
        Data =   GameManager.Instance.Data;
    /*    Data.Flags._EventFlagsBoolChanged += GiveObjects;
        Data.Flags._PuzzleFlagsBoolChanged += GiveObjects;*/
        Data.Flags._DictFlagsChanged+=GiveObjects;
    }

    private void GiveObjects(Variant ChangeVar, bool Changed)
    {
        string Change = (string)ChangeVar;
        if (Changed)
        {
            for (int i = 0; i < Objects.Count; i++)
            {
                if (Change == Objects[i].KeyIndex && Data.Flags.Dict[Change].Equals(Objects[i].KeyValue))
                {
                    switch (Objects[i].objectType)
                    {
                        case ObjectType.Move:
                            int aux = Objects[i].PartyIndex;
                            Data.Party[aux].LearnMove(Objects[i].Move);
                            DialogicCSharp.instance.SetVariable("MoveName","Moves",Tr(Objects[i].Move.Base.Name));                
                            break;
                        case ObjectType.Item:
                            Array<TypedItemList> ItemLists = Data.items;
                            int auxItemIndex = (int)Objects[i].Item.Base.type;
                            ItemLists[auxItemIndex].AddItem(Objects[i].Item);
                            DialogicCSharp.instance.SetVariable("ItemName", "Items",Tr(Objects[i].Item.Base.Name));                
                            DialogicCSharp.instance.SetVariable("Number","ItemAmount",Objects[i].Item.Amount);                
                            break;
                    }
                    DialogicCSharp.instance.StartDialogue(Objects[i].Timeline, true, false,new Callable());
                }
            }
        }
    }

    public override void _ExitTree()
    {
        base._ExitTree();
        Data.Flags._DictFlagsChanged-=GiveObjects;
       /* Data.Flags._EventFlagsBoolChanged -= GiveObjects;
        Data.Flags._PuzzleFlagsBoolChanged -= GiveObjects;*/
    }



}
