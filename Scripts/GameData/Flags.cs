using Godot;
using Godot.Collections;
using System.Diagnostics;


[GlobalClass]
public partial class Flags : Resource
{
    [Export] public Dictionary<string,Variant> Dict = new Dictionary<string, Variant>();

    [Signal]
    public delegate void _DictFlagsChangedEventHandler(Variant Key, bool Changed);

    
    public void ChangeDictFlag(string Key, Variant variant)
    {

        bool changed = !Dict[Key].Equals(variant);
        Dict[Key] = variant;
        EmitSignal_DictFlagsChanged(Key,changed);
    }

    public void ChangeDictArrayFlag(Variant KeyVar, Array<int> Indexes, Array<Variant> Variants)
    {
        bool changed = false;
        
        string Key = (string)KeyVar;
        for(int i = 0; i < Indexes.Count; i++)
        {
            if (i < ((Array)Dict[Key]).Count)
            {
                changed = !((Array)Dict[Key])[Indexes[i]].Equals(Variants[i]);
                ((Array)Dict[Key])[Indexes[i]] = Variants[i];                            
            }
            else
            {
                ((Array)Dict[Key]).Add(Variants[i]);
                changed = true;
            }
        }
        Debug.WriteLine("New Key: "+KeyVar);
        Debug.WriteLine("New value: "+((Array)Dict["Sidequests"])[1]);
        EmitSignal_DictFlagsChanged(Key,changed);

    }

   
}
