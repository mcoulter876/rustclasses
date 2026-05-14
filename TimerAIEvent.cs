using System;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000781 RID: 1921
public class TimerAIEvent : global::BaseAIEvent
{
	// Token: 0x17000513 RID: 1299
	// (get) Token: 0x0600450E RID: 17678 RVA: 0x0019BDCC File Offset: 0x00199FCC
	// (set) Token: 0x0600450F RID: 17679 RVA: 0x0019BDD4 File Offset: 0x00199FD4
	public float DurationMin { get; set; }

	// Token: 0x17000514 RID: 1300
	// (get) Token: 0x06004510 RID: 17680 RVA: 0x0019BDE0 File Offset: 0x00199FE0
	// (set) Token: 0x06004511 RID: 17681 RVA: 0x0019BDE8 File Offset: 0x00199FE8
	public float DurationMax { get; set; }

	// Token: 0x06004512 RID: 17682 RVA: 0x0019BDF4 File Offset: 0x00199FF4
	public TimerAIEvent() : base(global::AIEventType.Timer)
	{
		base.Rate = global::BaseAIEvent.ExecuteRate.Fast;
	}

	// Token: 0x06004513 RID: 17683 RVA: 0x0019BE04 File Offset: 0x0019A004
	public override void Init(AIEventData data, global::BaseEntity owner)
	{
		base.Init(data, owner);
		TimerAIEventData timerData = data.timerData;
		this.DurationMin = timerData.duration;
		this.DurationMax = timerData.durationMax;
	}

	// Token: 0x06004514 RID: 17684 RVA: 0x0019BE38 File Offset: 0x0019A038
	public override AIEventData ToProto()
	{
		AIEventData aieventData = base.ToProto();
		aieventData.timerData = new TimerAIEventData();
		aieventData.timerData.duration = this.DurationMin;
		aieventData.timerData.durationMax = this.DurationMax;
		return aieventData;
	}

	// Token: 0x06004515 RID: 17685 RVA: 0x0019BE70 File Offset: 0x0019A070
	public override void Reset()
	{
		base.Reset();
		this.currentDuration = UnityEngine.Random.Range(this.DurationMin, this.DurationMax);
		this.elapsedDuration = 0f;
	}

	// Token: 0x06004516 RID: 17686 RVA: 0x0019BE9C File Offset: 0x0019A09C
	public override void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
		base.Result = base.Inverted;
		this.elapsedDuration += this.deltaTime;
		if (this.elapsedDuration >= this.currentDuration)
		{
			base.Result = !base.Inverted;
		}
	}

	// Token: 0x0400323E RID: 12862
	protected float currentDuration;

	// Token: 0x0400323F RID: 12863
	protected float elapsedDuration;
}
