using System;
using ProtoBuf;

// Token: 0x0200076E RID: 1902
public class HealthBelowAIEvent : global::BaseAIEvent
{
	// Token: 0x1700050B RID: 1291
	// (get) Token: 0x060044CB RID: 17611 RVA: 0x0019B1FC File Offset: 0x001993FC
	// (set) Token: 0x060044CC RID: 17612 RVA: 0x0019B204 File Offset: 0x00199404
	public float HealthFraction { get; set; }

	// Token: 0x060044CD RID: 17613 RVA: 0x0019B210 File Offset: 0x00199410
	public HealthBelowAIEvent() : base(global::AIEventType.HealthBelow)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x060044CE RID: 17614 RVA: 0x0019B220 File Offset: 0x00199420
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		HealthBelowAIEventData healthBelowData = data.healthBelowData;
		this.HealthFraction = healthBelowData.healthFraction;
	}

	// Token: 0x060044CF RID: 17615 RVA: 0x0019B248 File Offset: 0x00199448
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.healthBelowData = new HealthBelowAIEventData();
		aieventData.healthBelowData.healthFraction = this.HealthFraction;
		return aieventData;
	}

	// Token: 0x060044D0 RID: 17616 RVA: 0x0019B26C File Offset: 0x0019946C
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		this.combatEntity = (memory.Entity.Get(base.InputEntityMemorySlot) as global::BaseCombatEntity);
		if (this.combatEntity == null)
		{
			return;
		}
		bool flag = this.combatEntity.healthFraction < this.HealthFraction;
		if (base.Inverted)
		{
			base.Result = !flag;
			return;
		}
		base.Result = flag;
	}

	// Token: 0x04003232 RID: 12850
	private global::BaseCombatEntity combatEntity;
}
