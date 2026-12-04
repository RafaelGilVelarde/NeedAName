using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;

[GlobalClass]
public partial class ItemCheckInteractEffectResource : ItemInteractEffectResource
{
     [Export] bool TakeItems;
    Array<Items> Aux = new Array<Items>();
    Array<int> AuxAmount = new Array<int>();
    [Export]Array<Array<Items>> ItemsToTake = new Array<Array<Items>>();

    public override void ConnectCall()
    {

        base.ConnectCall();
    }

    public override void Action(string argument)
    {
        base.Action(argument);
        string[] ArgumentSplit = argument.Split("_");
        switch (ArgumentSplit[0]){
            case "Check":

                CheckItems();
            break;
            case "GiveItem":
 /*               Index = 0;
                if(ArgumentSplit.Length > 1)
                {
                    Index = ArgumentSplit[1].ToInt();
                }*/
                if(TakeItems){
                    for (int i = 0;i<Aux.Count;i++){
                            Aux[i].Toss(AuxAmount[i]);
                        }
                    }
            break;
            case "RefuseItem":
                interact.SpokenTo = false;
            break;
        }
    }
    public override void DisconnectCall()
    {
        //DialogicCSharp.instance.SetVariable("ItemCheck","Items",false);                
        base.DisconnectCall();
    }

    void CheckItems()
    {
        Aux.Clear();
        AuxAmount.Clear();
            bool Check = false;
            Debug.WriteLine("CheckingItems");
            int aux = 0;
            Array<TypedItemList> ItemList = GameManager.Instance.Data.items;
            //Array<bool> ItemGiven = GameManager.Instance.Data.Flags.ItemGiven;

            for (int i = 0;i<ItemsToTake[Index].Count;i++){
                for(int j=0;j<ItemList.Count;j++){
                    Array<Items> Items = GameManager.Instance.Data.items[j].items;
                    for(int k = 0;k<Items.Count;k++){
                        Debug.WriteLine("InventoryItem: "+Items[k].Base.ID+ " amount: "+Items[k].Amount);
                        Debug.WriteLine("Itemcheck: "+ItemsToTake[Index][i].Base.ID + "amount: "+ItemsToTake[Index][i].Amount);
                        if(Items[k].Base.ID == ItemsToTake[Index][i].Base.ID && Items[k].Amount>=ItemsToTake[Index][i].Amount){
                            Aux.Add(Items[k]);
                            AuxAmount.Add(ItemsToTake[Index][i].Amount);
                            aux++;
                        }
                    }
                }
            }

            if(aux==ItemsToTake[Index].Count){
                Debug.WriteLine("Finished Check");
                Check = true;
            }
            DialogicCSharp.instance.SetDynamicVariable("ItemCheck_"+Index,Check);
        
    }
}
