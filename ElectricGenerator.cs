using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000A16 RID: 2582
public class ElectricGenerator : global::IOEntity
{
	// Token: 0x06005259 RID: 21081 RVA: 0x001D8938 File Offset: 0x001D6B38
	public override bool IsRootEntity()
	{
		return true;
	}

	// Token: 0x0600525A RID: 21082 RVA: 0x001D893C File Offset: 0x001D6B3C
	public override int MaximalPowerOutput()
	{
		return Mathf.FloorToInt(this.electricAmount);
	}

	// Token: 0x0600525B RID: 21083 RVA: 0x001D894C File Offset: 0x001D6B4C
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x0600525C RID: 21084 RVA: 0x001D8950 File Offset: 0x001D6B50
	public override int GetCurrentEnergy()
	{
		return (int)this.electricAmount;
	}

	// Token: 0x0600525D RID: 21085 RVA: 0x001D895C File Offset: 0x001D6B5C
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		return this.GetCurrentEnergy();
	}

	// Token: 0x0600525E RID: 21086 RVA: 0x001D8964 File Offset: 0x001D6B64
	public override void UpdateOutputs()
	{
		this.currentEnergy = this.GetCurrentEnergy();
		foreach (global::IOEntity.IOSlot ioslot in this.outputs)
		{
			if (ioslot.connectedTo.Get(true) != null)
			{
				ioslot.connectedTo.Get(true).UpdateFromInput(this.currentEnergy, ioslot.connectedToSlot);
			}
		}
	}

	// Token: 0x0600525F RID: 21087 RVA: 0x001D89C8 File Offset: 0x001D6BC8
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
	}

	// Token: 0x06005260 RID: 21088 RVA: 0x001D89D4 File Offset: 0x001D6BD4
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.Invoke(new Action(this.ForcePuzzleReset), 4f);
	}

	// Token: 0x06005261 RID: 21089 RVA: 0x001D89F4 File Offset: 0x001D6BF4
	private void ForcePuzzleReset()
	{
		global::PuzzleReset component = base.GetComponent<global::PuzzleReset>();
		if (component != null)
		{
			component.DoReset();
			component.ResetTimer();
		}
	}

	// Token: 0x06005262 RID: 21090 RVA: 0x001D8A20 File Offset: 0x001D6C20
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			global::PuzzleReset component = base.GetComponent<global::PuzzleReset>();
			if (component)
			{
				info.msg.puzzleReset = Pool.Get<ProtoBuf.PuzzleReset>();
				info.msg.puzzleReset.playerBlocksReset = component.playersBlockReset;
				if (component.playerDetectionOrigin != null)
				{
					info.msg.puzzleReset.playerDetectionOrigin = component.playerDetectionOrigin.position;
				}
				info.msg.puzzleReset.playerDetectionRadius = component.playerDetectionRadius;
				info.msg.puzzleReset.scaleWithServerPopulation = component.scaleWithServerPopulation;
				info.msg.puzzleReset.timeBetweenResets = component.timeBetweenResets;
				info.msg.puzzleReset.checkSleepingAIZForPlayers = component.CheckSleepingAIZForPlayers;
				info.msg.puzzleReset.ignoreAboveGroundPlayers = component.ignoreAboveGroundPlayers;
				info.msg.puzzleReset.broadcastResetMessage = component.broadcastResetMessage;
				ProtoBuf.PuzzleReset puzzleReset = info.msg.puzzleReset;
				Translate.Phrase resetPhrase = component.resetPhrase;
				puzzleReset.resetPhrase = (((resetPhrase != null) ? resetPhrase.token : null) ?? "");
				info.msg.puzzleReset.radiationReset = component.radiationReset;
				info.msg.puzzleReset.pauseUntilLooted = component.pauseUntilLooted;
			}
		}
	}

	// Token: 0x06005263 RID: 21091 RVA: 0x001D8B7C File Offset: 0x001D6D7C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk && info.msg.puzzleReset != null)
		{
			global::PuzzleReset component = base.GetComponent<global::PuzzleReset>();
			if (component != null)
			{
				component.playersBlockReset = info.msg.puzzleReset.playerBlocksReset;
				if (component.playerDetectionOrigin != null)
				{
					component.playerDetectionOrigin.position = info.msg.puzzleReset.playerDetectionOrigin;
				}
				component.playerDetectionRadius = info.msg.puzzleReset.playerDetectionRadius;
				component.scaleWithServerPopulation = info.msg.puzzleReset.scaleWithServerPopulation;
				component.timeBetweenResets = info.msg.puzzleReset.timeBetweenResets;
				component.CheckSleepingAIZForPlayers = info.msg.puzzleReset.checkSleepingAIZForPlayers;
				component.ignoreAboveGroundPlayers = info.msg.puzzleReset.ignoreAboveGroundPlayers;
				component.broadcastResetMessage = info.msg.puzzleReset.broadcastResetMessage;
				if (!string.IsNullOrEmpty(info.msg.puzzleReset.resetPhrase))
				{
					Translate.Phrase phrase = Translate.GetPhrase(info.msg.puzzleReset.resetPhrase);
					if (phrase != null)
					{
						component.resetPhrase = phrase;
					}
				}
				component.radiationReset = info.msg.puzzleReset.radiationReset;
				component.pauseUntilLooted = info.msg.puzzleReset.pauseUntilLooted;
				component.ResetTimer();
			}
		}
	}

	// Token: 0x04004071 RID: 16497
	public float electricAmount = 8f;
}
