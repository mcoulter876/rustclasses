using System;
using ProtoBuf;

// Token: 0x02000766 RID: 1894
public class AmmoBelowAIEvent : global::BaseAIEvent
{
	// Token: 0x170004FC RID: 1276
	// (get) Token: 0x06004494 RID: 17556 RVA: 0x0019AA00 File Offset: 0x00198C00
	// (set) Token: 0x06004495 RID: 17557 RVA: 0x0019AA08 File Offset: 0x00198C08
	public float Value { get; private set; }

	// Token: 0x06004496 RID: 17558 RVA: 0x0019AA14 File Offset: 0x00198C14
	public AmmoBelowAIEvent() : base(global::AIEventType.AmmoBelow)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Normal;
	}

	// Token: 0x06004497 RID: 17559 RVA: 0x0019AA28 File Offset: 0x00198C28
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		AmmoBelowAIEventData ammoBelowData = data.ammoBelowData;
		this.Value = ammoBelowData.value;
	}

	// Token: 0x06004498 RID: 17560 RVA: 0x0019AA50 File Offset: 0x00198C50
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.ammoBelowData = new AmmoBelowAIEventData();
		aieventData.ammoBelowData.value = this.Value;
		return aieventData;
	}

	// Token: 0x06004499 RID: 17561 RVA: 0x0019AA74 File Offset: 0x00198C74
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		global::IAIAttack iaiattack = base.Owner as global::IAIAttack;
		if (iaiattack == null)
		{
			return;
		}
		bool flag = iaiattack.GetAmmoFraction() < this.Value;
		if (base.Inverted)
		{
			base.Result = !flag;
			return;
		}
		base.Result = flag;
	}
}
