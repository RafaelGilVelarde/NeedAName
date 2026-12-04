using Godot;
using Godot.Collections;
using System;
using System.Diagnostics;

public partial class DateManager : Node
{
		Array<Quest> FinishedSideQuests = new Array<Quest>();
		Array<Quest> FinishedMainQuests = new Array<Quest>();

		
    public void PrepareEndDay()
	{
		Dictionary<string,Variant> Dict = GameManager.Instance.Data.Flags.Dict;

		Array<Quest> SideQuests = (Array<Quest>)Dict["Sidequests"];
		Array<Quest> MainQuests = (Array<Quest>)Dict["Mainquests"];

		for(int i = 0; i < SideQuests.Count-1; i++)
		{
			if (SideQuests[i] != null)
			{
				Array<QuestEffectsList> effectsList = SideQuests[i].Base.Effects;
				QuestEffectsList AuxEffects = null;
				for(int j = 0; j < effectsList.Count-1; j++)
				{
					if(effectsList[j].QuestState == SideQuests[i].CurrentQuestState)
					{
						AuxEffects = effectsList[j];
					}
				}
				if((SideQuests[i].Completed && !SideQuests[i].TurnedIn)||AuxEffects != null)
				{
					FinishedSideQuests.Add(SideQuests[i]);				
				}				
			}
		}
		for(int i = 0; i < MainQuests.Count-1; i++)
		{
			if (MainQuests[i] != null)
			{
				Array<QuestEffectsList> effectsList = MainQuests[i].Base.Effects;
				QuestEffectsList AuxEffects = null;
				for(int j = 0; j < effectsList.Count-1; j++)
				{
					if(effectsList[j].QuestState == MainQuests[i].CurrentQuestState)
					{
						AuxEffects = effectsList[j];
					}
				}
				if((MainQuests[i].Completed && !MainQuests[i].TurnedIn)||AuxEffects != null)
				{
					FinishedMainQuests.Add(MainQuests[i]);				
				}
				
			}
		}

		for(int i = 0; i < FinishedSideQuests.Count-1; i++)
		{
			FinishedSideQuests[i]._TurnInQuestEnded+=FinishedSideQuests[i+1].TurnInQuest;
		}
		for(int i = 0; i < FinishedMainQuests.Count-1; i++)
		{
			FinishedMainQuests[i]._TurnInQuestEnded+=FinishedMainQuests[i+1].TurnInQuest;
		}


		if (FinishedSideQuests.Count>0)
		{
			if (FinishedMainQuests.Count > 0)
			{
				FinishedSideQuests[FinishedSideQuests.Count-1]._TurnInQuestEnded+=FinishedMainQuests[0].TurnInQuest;			
			}
			else
			{
				Debug.WriteLine("Connect EndDay");
				FinishedSideQuests[FinishedSideQuests.Count-1]._TurnInQuestEnded+=EndDay;
			}
			FinishedSideQuests[0].TurnInQuest();
		}
		if (FinishedMainQuests.Count > 0)
		{
			FinishedMainQuests[FinishedMainQuests.Count-1]._TurnInQuestEnded+=EndDay;
			if (FinishedSideQuests.Count == 0)
			{
				FinishedMainQuests[0].TurnInQuest();
			}
			
		}
		if(FinishedMainQuests.Count== 0 && FinishedSideQuests.Count == 0)
		{
			EndDay();
		}
	}
	public void EndDay()
	{
		Debug.WriteLine("Fully End Day");
		Dictionary<string,Variant> Dict = GameManager.Instance.Data.Flags.Dict;

		if (FinishedMainQuests.Count > 0)
		{
			FinishedSideQuests[FinishedSideQuests.Count-1]._TurnInQuestEnded-=FinishedMainQuests[0].TurnInQuest;			
		}

		for(int i = 0; i < FinishedSideQuests.Count-1; i++)
		{
			FinishedSideQuests[i]._TurnInQuestEnded-=FinishedSideQuests[i+1].TurnInQuest;
		}
		for(int i = 0; i < FinishedMainQuests.Count-1; i++)
		{
			FinishedMainQuests[i]._TurnInQuestEnded-=FinishedMainQuests[i+1].TurnInQuest;
		}

		if (FinishedSideQuests.Count>0)
		{
			if (FinishedMainQuests.Count > 0)
			{
				FinishedSideQuests[FinishedSideQuests.Count-1]._TurnInQuestEnded-=FinishedMainQuests[0].TurnInQuest;			
			}
			else
			{
				FinishedSideQuests[FinishedSideQuests.Count-1]._TurnInQuestEnded-=EndDay;
			}
		}
		if (FinishedMainQuests.Count > 0)
		{
			FinishedMainQuests[FinishedMainQuests.Count-1]._TurnInQuestEnded-=EndDay;			
		}
		FinishedMainQuests.Clear();
		FinishedSideQuests.Clear();
		
		GameManager.Instance.Data.Flags.ChangeDictFlag("Date",(int)Dict["Date"]+1);
		StartDay();
	}
	public void StartDay()
	{
		GameManager Game = GameManager.Instance;
		Flags Flags = Game.Data.Flags;
		int Area = (int)Flags.Dict["StartDayArea"];
		int Scene = (int)Flags.Dict["StartDayScene"];
		Vector2 Position = (Vector2)Flags.Dict["StartDayPosition"];

		Game.SwitchScene(Scene,Area,Position,Game.TransitionColor,Game.Data.GraphicsLayer, Game.Data.CollisionLayer, Game.Data.CollisionMask);
	}
}
