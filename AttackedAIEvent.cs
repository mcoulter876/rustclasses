using System;
using UnityEngine;

// Token: 0x02000768 RID: 1896
public class AttackedAIEvent : global::BaseAIEvent
{
	// Token: 0x0600449C RID: 17564 RVA: 0x0019AAE8 File Offset: 0x00198CE8
	public AttackedAIEvent() : base(global::AIEventType.Attacked)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x0600449D RID: 17565 RVA: 0x0019AB04 File Offset: 0x00198D04
	public override void Reset()
	{
		base.Reset();
		this.lastExecuteTime = Time.time;
	}

	// Token: 0x0600449E RID: 17566 RVA: 0x0019AB18 File Offset: 0x00198D18
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		this.combatEntity = (memory.Entity.Get(base.InputEntityMemorySlot) as global::BaseCombatEntity);
		float num = this.lastExecuteTime;
		this.lastExecuteTime = Time.time;
		if (this.combatEntity == null)
		{
			return;
		}
		if (this.combatEntity.lastAttackedTime >= num)
		{
			if (this.combatEntity.lastAttacker == null)
			{
				return;
			}
			if (this.combatEntity.lastAttacker == this.combatEntity)
			{
				return;
			}
			global::BasePlayer basePlayer = this.combatEntity.lastAttacker as global::BasePlayer;
			if (basePlayer != null && basePlayer == memory.Entity.Get(5) && basePlayer.lastDealtDamageTo == base.Owner)
			{
				return;
			}
			if (base.ShouldSetOutputEntityMemory)
			{
				memory.Entity.Set(this.combatEntity.lastAttacker, base.OutputEntityMemorySlot);
			}
			base.Result = !base.Inverted;
		}
	}

	// Token: 0x0400321D RID: 12829
	protected float lastExecuteTime = float.NegativeInfinity;

	// Token: 0x0400321E RID: 12830
	private global::BaseCombatEntity combatEntity;
}
