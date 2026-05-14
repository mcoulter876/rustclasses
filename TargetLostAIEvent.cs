using System;
using UnityEngine;

// Token: 0x0200077F RID: 1919
public class TargetLostAIEvent : global::BaseAIEvent
{
	// Token: 0x17000511 RID: 1297
	// (get) Token: 0x06004504 RID: 17668 RVA: 0x0019BBC4 File Offset: 0x00199DC4
	// (set) Token: 0x06004505 RID: 17669 RVA: 0x0019BBCC File Offset: 0x00199DCC
	public float Range { get; set; }

	// Token: 0x06004506 RID: 17670 RVA: 0x0019BBD8 File Offset: 0x00199DD8
	public TargetLostAIEvent() : base(global::AIEventType.TargetLost)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x06004507 RID: 17671 RVA: 0x0019BBEC File Offset: 0x00199DEC
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		global::BaseEntity baseEntity = memory.Entity.Get(base.InputEntityMemorySlot);
		if (baseEntity == null)
		{
			base.Result = !base.Inverted;
			return;
		}
		if (Vector3.Distance(baseEntity.transform.position, base.Owner.transform.position) > senses.TargetLostRange)
		{
			base.Result = !base.Inverted;
			return;
		}
		global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
		if (baseEntity.Health() <= 0f || (basePlayer != null && basePlayer.IsDead()))
		{
			base.Result = !base.Inverted;
			return;
		}
		if (senses.ignoreSafeZonePlayers && basePlayer != null && basePlayer.InSafeZone())
		{
			base.Result = !base.Inverted;
			return;
		}
	}
}
