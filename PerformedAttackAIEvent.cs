using System;
using UnityEngine;

// Token: 0x02000779 RID: 1913
public class PerformedAttackAIEvent : global::BaseAIEvent
{
	// Token: 0x060044EF RID: 17647 RVA: 0x0019B76C File Offset: 0x0019996C
	public PerformedAttackAIEvent() : base(global::AIEventType.PerformedAttack)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044F0 RID: 17648 RVA: 0x0019B788 File Offset: 0x00199988
	public override void Reset()
	{
		base.Reset();
		this.lastExecuteTime = Time.time;
	}

	// Token: 0x060044F1 RID: 17649 RVA: 0x0019B79C File Offset: 0x0019999C
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = false;
		this.combatEntity = (memory.Entity.Get(base.InputEntityMemorySlot) as global::BaseCombatEntity);
		float num = this.lastExecuteTime;
		this.lastExecuteTime = Time.time;
		if (this.combatEntity == null)
		{
			return;
		}
		if (this.combatEntity.lastDealtDamageTime < num)
		{
			base.Result = base.Inverted;
			return;
		}
		if (this.combatEntity.lastDealtDamageTo == null)
		{
			return;
		}
		if (this.combatEntity.lastDealtDamageTo == this.combatEntity)
		{
			return;
		}
		global::BasePlayer basePlayer = this.combatEntity as global::BasePlayer;
		if (basePlayer != null)
		{
			if (basePlayer == memory.Entity.Get(5) && basePlayer.lastDealtDamageTo == base.Owner)
			{
				return;
			}
			if (basePlayer == memory.Entity.Get(5) && (basePlayer.lastDealtDamageTo.gameObject.layer == 21 || basePlayer.lastDealtDamageTo.gameObject.layer == 8))
			{
				return;
			}
		}
		if (base.ShouldSetOutputEntityMemory)
		{
			memory.Entity.Set(this.combatEntity.lastDealtDamageTo, base.OutputEntityMemorySlot);
		}
		base.Result = !base.Inverted;
	}

	// Token: 0x04003236 RID: 12854
	protected float lastExecuteTime = float.NegativeInfinity;

	// Token: 0x04003237 RID: 12855
	private global::BaseCombatEntity combatEntity;
}
