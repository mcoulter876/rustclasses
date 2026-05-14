using System;
using UnityEngine;

// Token: 0x020004C1 RID: 1217
public class AIThinkManager : global::BaseMonoBehaviour, IServerComponent
{
	// Token: 0x06003A77 RID: 14967 RVA: 0x001695D0 File Offset: 0x001677D0
	public static void ProcessQueue(global::AIThinkManager.QueueType queueType)
	{
		if (queueType != global::AIThinkManager.QueueType.Human)
		{
		}
		if (queueType == global::AIThinkManager.QueueType.Human)
		{
			global::AIThinkManager.DoRemoval(global::AIThinkManager._removalQueue, global::AIThinkManager._processQueue);
			global::AIInformationZone.BudgetedTick();
		}
		else if (queueType == global::AIThinkManager.QueueType.Pets)
		{
			global::AIThinkManager.DoRemoval(global::AIThinkManager._petRemovalQueue, global::AIThinkManager._petProcessQueue);
		}
		else
		{
			global::AIThinkManager.DoRemoval(global::AIThinkManager._animalremovalQueue, global::AIThinkManager._animalProcessQueue);
		}
		if (queueType == global::AIThinkManager.QueueType.Human)
		{
			global::AIThinkManager.DoProcessing(global::AIThinkManager._processQueue, global::AIThinkManager.framebudgetms / 1000f, ref global::AIThinkManager.lastIndex);
			return;
		}
		if (queueType == global::AIThinkManager.QueueType.Pets)
		{
			global::AIThinkManager.DoProcessing(global::AIThinkManager._petProcessQueue, global::AIThinkManager.petframebudgetms / 1000f, ref global::AIThinkManager.lastPetIndex);
			return;
		}
		global::AIThinkManager.DoProcessing(global::AIThinkManager._animalProcessQueue, global::AIThinkManager.animalframebudgetms / 1000f, ref global::AIThinkManager.lastAnimalIndex);
	}

	// Token: 0x06003A78 RID: 14968 RVA: 0x0016967C File Offset: 0x0016787C
	private static void DoRemoval(ListHashSet<global::IThinker> removal, ListHashSet<global::IThinker> process)
	{
		if (removal.Count > 0)
		{
			foreach (global::IThinker val in removal)
			{
				process.Remove(val);
			}
			removal.Clear();
		}
	}

	// Token: 0x06003A79 RID: 14969 RVA: 0x001696DC File Offset: 0x001678DC
	private static void DoProcessing(ListHashSet<global::IThinker> process, float budgetSeconds, ref int last)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		while (last < process.Count && Time.realtimeSinceStartup < realtimeSinceStartup + budgetSeconds)
		{
			global::IThinker thinker = process[last];
			if (thinker != null)
			{
				try
				{
					thinker.TryThink();
				}
				catch (Exception message)
				{
					Debug.LogWarning(message);
				}
			}
			last++;
		}
		if (last >= process.Count)
		{
			last = 0;
		}
	}

	// Token: 0x06003A7A RID: 14970 RVA: 0x00169744 File Offset: 0x00167944
	public static void Add(global::IThinker toAdd)
	{
		global::AIThinkManager._processQueue.Add(toAdd);
	}

	// Token: 0x06003A7B RID: 14971 RVA: 0x00169754 File Offset: 0x00167954
	public static void Remove(global::IThinker toRemove)
	{
		global::AIThinkManager._removalQueue.Add(toRemove);
	}

	// Token: 0x06003A7C RID: 14972 RVA: 0x00169764 File Offset: 0x00167964
	public static void AddAnimal(global::IThinker toAdd)
	{
		global::AIThinkManager._animalProcessQueue.Add(toAdd);
	}

	// Token: 0x06003A7D RID: 14973 RVA: 0x00169774 File Offset: 0x00167974
	public static void RemoveAnimal(global::IThinker toRemove)
	{
		global::AIThinkManager._animalremovalQueue.Add(toRemove);
	}

	// Token: 0x06003A7E RID: 14974 RVA: 0x00169784 File Offset: 0x00167984
	public static void AddPet(global::IThinker toAdd)
	{
		global::AIThinkManager._petProcessQueue.Add(toAdd);
	}

	// Token: 0x06003A7F RID: 14975 RVA: 0x00169794 File Offset: 0x00167994
	public static void RemovePet(global::IThinker toRemove)
	{
		global::AIThinkManager._petRemovalQueue.Add(toRemove);
	}

	// Token: 0x0400263E RID: 9790
	public static ListHashSet<global::IThinker> _processQueue = new ListHashSet<global::IThinker>();

	// Token: 0x0400263F RID: 9791
	public static ListHashSet<global::IThinker> _removalQueue = new ListHashSet<global::IThinker>();

	// Token: 0x04002640 RID: 9792
	public static ListHashSet<global::IThinker> _animalProcessQueue = new ListHashSet<global::IThinker>();

	// Token: 0x04002641 RID: 9793
	public static ListHashSet<global::IThinker> _animalremovalQueue = new ListHashSet<global::IThinker>();

	// Token: 0x04002642 RID: 9794
	public static ListHashSet<global::IThinker> _petProcessQueue = new ListHashSet<global::IThinker>();

	// Token: 0x04002643 RID: 9795
	public static ListHashSet<global::IThinker> _petRemovalQueue = new ListHashSet<global::IThinker>();

	// Token: 0x04002644 RID: 9796
	[ServerVar]
	[Help("How many miliseconds to budget for processing AI entities per server frame")]
	public static float framebudgetms = 2f;

	// Token: 0x04002645 RID: 9797
	[ServerVar]
	[Help("How many miliseconds to budget for processing animal AI entities per server frame")]
	public static float animalframebudgetms = 2f;

	// Token: 0x04002646 RID: 9798
	[Help("How many miliseconds to budget for processing pet AI entities per server frame")]
	[ServerVar]
	public static float petframebudgetms = 1f;

	// Token: 0x04002647 RID: 9799
	private static int lastIndex = 0;

	// Token: 0x04002648 RID: 9800
	private static int lastAnimalIndex = 0;

	// Token: 0x04002649 RID: 9801
	private static int lastPetIndex;

	// Token: 0x020004C2 RID: 1218
	public enum QueueType
	{
		// Token: 0x0400264B RID: 9803
		Human,
		// Token: 0x0400264C RID: 9804
		Animal,
		// Token: 0x0400264D RID: 9805
		Pets
	}
}
