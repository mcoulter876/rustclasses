using System;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200076A RID: 1898
public class BaseAIEvent
{
	// Token: 0x170004FD RID: 1277
	// (get) Token: 0x060044A1 RID: 17569 RVA: 0x0019AC9C File Offset: 0x00198E9C
	// (set) Token: 0x060044A2 RID: 17570 RVA: 0x0019ACA4 File Offset: 0x00198EA4
	public global::AIEventType EventType { get; private set; }

	// Token: 0x170004FE RID: 1278
	// (get) Token: 0x060044A3 RID: 17571 RVA: 0x0019ACB0 File Offset: 0x00198EB0
	// (set) Token: 0x060044A4 RID: 17572 RVA: 0x0019ACB8 File Offset: 0x00198EB8
	public int TriggerStateContainerID { get; private set; } = -1;

	// Token: 0x170004FF RID: 1279
	// (get) Token: 0x060044A5 RID: 17573 RVA: 0x0019ACC4 File Offset: 0x00198EC4
	// (set) Token: 0x060044A6 RID: 17574 RVA: 0x0019ACCC File Offset: 0x00198ECC
	public global::BaseAIEvent.ExecuteRate Rate { get; protected set; } = global::BaseAIEvent.ExecuteRate.Normal;

	// Token: 0x17000500 RID: 1280
	// (get) Token: 0x060044A7 RID: 17575 RVA: 0x0019ACD8 File Offset: 0x00198ED8
	public float ExecutionRate
	{
		get
		{
			switch (this.Rate)
			{
			case global::BaseAIEvent.ExecuteRate.Slow:
				return 1f;
			case global::BaseAIEvent.ExecuteRate.Normal:
				return 0.5f;
			case global::BaseAIEvent.ExecuteRate.Fast:
				return 0.25f;
			case global::BaseAIEvent.ExecuteRate.VeryFast:
				return 0.1f;
			default:
				return 0.5f;
			}
		}
	}

	// Token: 0x17000501 RID: 1281
	// (get) Token: 0x060044A8 RID: 17576 RVA: 0x0019AD24 File Offset: 0x00198F24
	// (set) Token: 0x060044A9 RID: 17577 RVA: 0x0019AD2C File Offset: 0x00198F2C
	public bool ShouldExecute { get; protected set; }

	// Token: 0x17000502 RID: 1282
	// (get) Token: 0x060044AA RID: 17578 RVA: 0x0019AD38 File Offset: 0x00198F38
	// (set) Token: 0x060044AB RID: 17579 RVA: 0x0019AD40 File Offset: 0x00198F40
	public bool Result { get; protected set; }

	// Token: 0x17000503 RID: 1283
	// (get) Token: 0x060044AC RID: 17580 RVA: 0x0019AD4C File Offset: 0x00198F4C
	// (set) Token: 0x060044AD RID: 17581 RVA: 0x0019AD54 File Offset: 0x00198F54
	public bool Inverted { get; private set; }

	// Token: 0x17000504 RID: 1284
	// (get) Token: 0x060044AE RID: 17582 RVA: 0x0019AD60 File Offset: 0x00198F60
	// (set) Token: 0x060044AF RID: 17583 RVA: 0x0019AD68 File Offset: 0x00198F68
	public int OutputEntityMemorySlot { get; protected set; } = -1;

	// Token: 0x17000505 RID: 1285
	// (get) Token: 0x060044B0 RID: 17584 RVA: 0x0019AD74 File Offset: 0x00198F74
	public bool ShouldSetOutputEntityMemory
	{
		get
		{
			return this.OutputEntityMemorySlot > -1;
		}
	}

	// Token: 0x17000506 RID: 1286
	// (get) Token: 0x060044B1 RID: 17585 RVA: 0x0019AD80 File Offset: 0x00198F80
	// (set) Token: 0x060044B2 RID: 17586 RVA: 0x0019AD88 File Offset: 0x00198F88
	public int InputEntityMemorySlot { get; protected set; } = -1;

	// Token: 0x17000507 RID: 1287
	// (get) Token: 0x060044B3 RID: 17587 RVA: 0x0019AD94 File Offset: 0x00198F94
	// (set) Token: 0x060044B4 RID: 17588 RVA: 0x0019AD9C File Offset: 0x00198F9C
	public int ID { get; protected set; }

	// Token: 0x17000508 RID: 1288
	// (get) Token: 0x060044B5 RID: 17589 RVA: 0x0019ADA8 File Offset: 0x00198FA8
	// (set) Token: 0x060044B6 RID: 17590 RVA: 0x0019ADB0 File Offset: 0x00198FB0
	public global::BaseEntity Owner { get; private set; }

	// Token: 0x17000509 RID: 1289
	// (get) Token: 0x060044B7 RID: 17591 RVA: 0x0019ADBC File Offset: 0x00198FBC
	public bool HasValidTriggerState
	{
		get
		{
			return this.TriggerStateContainerID != -1;
		}
	}

	// Token: 0x060044B8 RID: 17592 RVA: 0x0019ADCC File Offset: 0x00198FCC
	public BaseAIEvent(global::AIEventType type)
	{
		this.EventType = type;
	}

	// Token: 0x060044B9 RID: 17593 RVA: 0x0019ADF8 File Offset: 0x00198FF8
	public virtual void Init(AIEventData data, global::BaseEntity owner)
	{
		this.Init(data.triggerStateContainer, data.id, owner, data.inputMemorySlot, data.outputMemorySlot, data.inverted);
	}

	// Token: 0x060044BA RID: 17594 RVA: 0x0019AE20 File Offset: 0x00199020
	public virtual void Init(int triggerStateContainer, int id, global::BaseEntity owner, int inputMemorySlot, int outputMemorySlot, bool inverted)
	{
		this.TriggerStateContainerID = triggerStateContainer;
		this.ID = id;
		this.Owner = owner;
		this.InputEntityMemorySlot = inputMemorySlot;
		this.OutputEntityMemorySlot = outputMemorySlot;
		this.Inverted = inverted;
	}

	// Token: 0x060044BB RID: 17595 RVA: 0x0019AE50 File Offset: 0x00199050
	public virtual AIEventData ToProto()
	{
		return new AIEventData
		{
			id = this.ID,
			eventType = (int)this.EventType,
			triggerStateContainer = this.TriggerStateContainerID,
			outputMemorySlot = this.OutputEntityMemorySlot,
			inputMemorySlot = this.InputEntityMemorySlot,
			inverted = this.Inverted
		};
	}

	// Token: 0x060044BC RID: 17596 RVA: 0x0019AEAC File Offset: 0x001990AC
	public virtual void Reset()
	{
		this.executeTimer = 0f;
		this.deltaTime = 0f;
		this.Result = false;
	}

	// Token: 0x060044BD RID: 17597 RVA: 0x0019AECC File Offset: 0x001990CC
	public void Tick(float deltaTime, global::IAIEventListener listener)
	{
		this.deltaTime += deltaTime;
		this.executeTimer += deltaTime;
		float executionRate = this.ExecutionRate;
		if (this.executeTimer >= executionRate)
		{
			this.executeTimer = 0f;
			this.ShouldExecute = true;
			return;
		}
		this.ShouldExecute = false;
	}

	// Token: 0x060044BE RID: 17598 RVA: 0x0019AF20 File Offset: 0x00199120
	public virtual void Execute(global::AIMemory memory, global::AIBrainSenses senses, global::StateStatus stateStatus)
	{
	}

	// Token: 0x060044BF RID: 17599 RVA: 0x0019AF24 File Offset: 0x00199124
	public virtual void PostExecute()
	{
		this.deltaTime = 0f;
	}

	// Token: 0x060044C0 RID: 17600 RVA: 0x0019AF34 File Offset: 0x00199134
	public void TriggerStateChange(global::IAIEventListener listener, int sourceEventID)
	{
		listener.EventTriggeredStateChange(this.TriggerStateContainerID, sourceEventID);
	}

	// Token: 0x060044C1 RID: 17601 RVA: 0x0019AF44 File Offset: 0x00199144
	public static global::BaseAIEvent CreateEvent(global::AIEventType eventType)
	{
		switch (eventType)
		{
		case global::AIEventType.Timer:
			return new global::TimerAIEvent();
		case global::AIEventType.PlayerDetected:
			return new global::PlayerDetectedAIEvent();
		case global::AIEventType.StateError:
			return new global::StateErrorAIEvent();
		case global::AIEventType.Attacked:
			return new global::AttackedAIEvent();
		case global::AIEventType.StateFinished:
			return new global::StateFinishedAIEvent();
		case global::AIEventType.InAttackRange:
			return new global::InAttackRangeAIEvent();
		case global::AIEventType.HealthBelow:
			return new global::HealthBelowAIEvent();
		case global::AIEventType.InRange:
			return new global::InRangeAIEvent();
		case global::AIEventType.PerformedAttack:
			return new global::PerformedAttackAIEvent();
		case global::AIEventType.TirednessAbove:
			return new global::TirednessAboveAIEvent();
		case global::AIEventType.HungerAbove:
			return new global::HungerAboveAIEvent();
		case global::AIEventType.ThreatDetected:
			return new global::ThreatDetectedAIEvent();
		case global::AIEventType.TargetDetected:
			return new global::TargetDetectedAIEvent();
		case global::AIEventType.AmmoBelow:
			return new global::AmmoBelowAIEvent();
		case global::AIEventType.BestTargetDetected:
			return new global::BestTargetDetectedAIEvent();
		case global::AIEventType.IsVisible:
			return new global::IsVisibleAIEvent();
		case global::AIEventType.AttackTick:
			return new global::AttackTickAIEvent();
		case global::AIEventType.IsMounted:
			return new global::IsMountedAIEvent();
		case global::AIEventType.And:
			return new global::AndAIEvent();
		case global::AIEventType.Chance:
			return new global::ChanceAIEvent();
		case global::AIEventType.TargetLost:
			return new global::TargetLostAIEvent();
		case global::AIEventType.TimeSinceThreat:
			return new global::TimeSinceThreatAIEvent();
		case global::AIEventType.OnPositionMemorySet:
			return new global::OnPositionMemorySetAIEvent();
		case global::AIEventType.AggressionTimer:
			return new global::AggressionTimerAIEvent();
		case global::AIEventType.Reloading:
			return new global::ReloadingAIEvent();
		case global::AIEventType.InRangeOfHome:
			return new global::InRangeOfHomeAIEvent();
		case global::AIEventType.IsBlinded:
			return new global::IsBlindedAIEvent();
		default:
			Debug.LogWarning("No case for " + eventType.ToString() + " event in BaseAIEvent.CreateEvent()!");
			return null;
		}
	}

	// Token: 0x04003229 RID: 12841
	private float executeTimer;

	// Token: 0x0400322A RID: 12842
	protected float deltaTime;

	// Token: 0x0200076B RID: 1899
	public enum ExecuteRate
	{
		// Token: 0x0400322C RID: 12844
		Slow,
		// Token: 0x0400322D RID: 12845
		Normal,
		// Token: 0x0400322E RID: 12846
		Fast,
		// Token: 0x0400322F RID: 12847
		VeryFast
	}
}
