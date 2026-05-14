using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch.Rust;
using Oxide.Core;
using UnityEngine;

// Token: 0x020003A7 RID: 935
public class BigWheelGame : global::SpinnerWheel
{
	// Token: 0x060035B4 RID: 13748 RVA: 0x00154B48 File Offset: 0x00152D48
	public override bool AllowPlayerSpins()
	{
		return false;
	}

	// Token: 0x060035B5 RID: 13749 RVA: 0x00154B4C File Offset: 0x00152D4C
	public override bool CanUpdateSign(global::BasePlayer player)
	{
		return false;
	}

	// Token: 0x060035B6 RID: 13750 RVA: 0x00154B50 File Offset: 0x00152D50
	public override void ServerInit()
	{
		base.ServerInit();
		base.Invoke(new Action(this.InitBettingTerminals), 3f);
		base.Invoke(new Action(this.DoSpin), 10f);
	}

	// Token: 0x060035B7 RID: 13751 RVA: 0x00154B88 File Offset: 0x00152D88
	public void DoSpin()
	{
		int seed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
		this.random = new System.Random(seed);
		this.targetNumber = this.random.Next(0, this.hitNumbers.Length);
		this.targetAngle = -(360f / (float)this.hitNumbers.Length * (float)this.targetNumber) + this.offset;
		this.targetAngle += (float)(this.random.NextDouble() * 12.0 - 6.0);
		this.minimumSpinTime = (float)(this.random.NextDouble() * 5.0 + 13.0);
		this.elapsedTime = 0f;
		this.isSpinning = true;
		this.decelerating = false;
		this.spinNumber++;
		this.SetTerminalsLocked(true);
	}

	// Token: 0x060035B8 RID: 13752 RVA: 0x00154C74 File Offset: 0x00152E74
	public void SetTerminalsLocked(bool isLocked)
	{
		foreach (global::BigWheelBettingTerminal bigWheelBettingTerminal in this.terminals)
		{
			if (!(bigWheelBettingTerminal == null) && bigWheelBettingTerminal.inventory != null)
			{
				bigWheelBettingTerminal.inventory.SetLocked(isLocked, false);
			}
		}
	}

	// Token: 0x060035B9 RID: 13753 RVA: 0x00154CE0 File Offset: 0x00152EE0
	public void RemoveTerminal(global::BigWheelBettingTerminal terminal)
	{
		this.terminals.Remove(terminal);
	}

	// Token: 0x060035BA RID: 13754 RVA: 0x00154CF0 File Offset: 0x00152EF0
	public void InitBettingTerminals()
	{
		this.terminals.Clear();
		global::Vis.Entities<global::BigWheelBettingTerminal>(base.transform.position, 30f, this.terminals, 256, QueryTriggerInteraction.Collide);
		this.terminals = this.terminals.Distinct<global::BigWheelBettingTerminal>().ToList<global::BigWheelBettingTerminal>();
	}

	// Token: 0x060035BB RID: 13755 RVA: 0x00154D40 File Offset: 0x00152F40
	public float GetMaxSpinSpeed(float time)
	{
		return this.baseSpeed * this.speedCurve.Evaluate(time / this.minimumSpinTime);
	}

	// Token: 0x060035BC RID: 13756 RVA: 0x00154D5C File Offset: 0x00152F5C
	public override void Update_Server()
	{
		if (!this.isSpinning)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		this.elapsedTime += deltaTime;
		float num = this.NormalizeAngle(this.wheel.localEulerAngles.y);
		float num2 = this.NormalizeAngle(this.targetAngle);
		float num3 = (num2 - num + 360f) % 360f;
		if (!this.decelerating && (this.elapsedTime < this.minimumSpinTime || num3 < 120f))
		{
			float maxSpinSpeed = this.GetMaxSpinSpeed(this.elapsedTime);
			this.wheel.Rotate(base.transform.up, maxSpinSpeed * deltaTime, Space.World);
		}
		else
		{
			this.decelerating = true;
			float num4 = this.decelerationCurve.Evaluate(num3 / 180f);
			float num5 = this.GetMaxSpinSpeed(this.elapsedTime) * num4 * deltaTime;
			if (num5 > num3)
			{
				num5 = num3;
			}
			this.wheel.Rotate(base.transform.up, num5, Space.World);
			if (num3 < 0.1f)
			{
				this.wheel.localRotation = Quaternion.Euler(0f, num2, 0f);
				this.isSpinning = false;
				if (this.spinNumber > this.lastPaidSpinNumber)
				{
					this.Payout();
					this.lastPaidSpinNumber = this.spinNumber;
					this.QueueSpin();
				}
			}
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060035BD RID: 13757 RVA: 0x00154EAC File Offset: 0x001530AC
	private float NormalizeAngle(float angle)
	{
		angle %= 360f;
		if (angle < 0f)
		{
			angle += 360f;
		}
		return angle;
	}

	// Token: 0x060035BE RID: 13758 RVA: 0x00154ECC File Offset: 0x001530CC
	public float SpinSpacing()
	{
		return global::BigWheelGame.spinFrequencySeconds;
	}

	// Token: 0x060035BF RID: 13759 RVA: 0x00154ED4 File Offset: 0x001530D4
	public void QueueSpin()
	{
		foreach (global::BigWheelBettingTerminal bigWheelBettingTerminal in this.terminals)
		{
			bigWheelBettingTerminal.ClientRPC(global::RpcTarget.NetworkGroup("SetTimeUntilNextSpin"), this.SpinSpacing());
		}
		base.Invoke(new Action(this.DoSpin), this.SpinSpacing());
	}

	// Token: 0x060035C0 RID: 13760 RVA: 0x00154F4C File Offset: 0x0015314C
	public void Payout()
	{
		global::HitNumber currentHitType = this.GetCurrentHitType();
		Guid value = Guid.NewGuid();
		foreach (global::BigWheelBettingTerminal bigWheelBettingTerminal in this.terminals)
		{
			if (!bigWheelBettingTerminal.isClient && !(bigWheelBettingTerminal == null) && bigWheelBettingTerminal.inventory != null)
			{
				bool flag = false;
				bool flag2 = false;
				global::Item slot = bigWheelBettingTerminal.inventory.GetSlot((int)currentHitType.hitType);
				if (slot != null)
				{
					int num = currentHitType.ColorToMultiplier(currentHitType.hitType);
					int amount = slot.amount;
					if (Interface.CallHook("OnBigWheelWin", this, slot, bigWheelBettingTerminal, num) == null)
					{
						slot.amount += slot.amount * num;
						slot.RemoveFromContainer();
						slot.MoveToContainer(bigWheelBettingTerminal.inventory, 5, true, false, null, true);
						flag = true;
						Facepunch.Rust.Analytics.Azure.OnGamblingResult(bigWheelBettingTerminal.lastPlayer, bigWheelBettingTerminal, amount, slot.amount, new Guid?(value));
					}
				}
				for (int i = 0; i < 5; i++)
				{
					global::Item slot2 = bigWheelBettingTerminal.inventory.GetSlot(i);
					if (slot2 != null && Interface.CallHook("OnBigWheelLoss", this, slot2, bigWheelBettingTerminal) == null)
					{
						Facepunch.Rust.Analytics.Azure.OnGamblingResult(bigWheelBettingTerminal.lastPlayer, bigWheelBettingTerminal, slot2.amount, 0, new Guid?(value));
						slot2.Remove(0f);
						flag2 = true;
					}
				}
				if (flag || flag2)
				{
					bigWheelBettingTerminal.ClientRPC(global::RpcTarget.NetworkGroup("WinOrLoseSound"), flag);
				}
			}
		}
		global::ItemManager.DoRemoves(false);
		this.SetTerminalsLocked(false);
	}

	// Token: 0x060035C1 RID: 13761 RVA: 0x001550F8 File Offset: 0x001532F8
	public global::HitNumber GetCurrentHitType()
	{
		return this.hitNumbers[this.targetNumber];
	}

	// Token: 0x040020B2 RID: 8370
	public float baseSpeed = 180f;

	// Token: 0x040020B3 RID: 8371
	public float offset = 3.852f;

	// Token: 0x040020B4 RID: 8372
	public AnimationCurve decelerationCurve;

	// Token: 0x040020B5 RID: 8373
	public AnimationCurve speedCurve;

	// Token: 0x040020B6 RID: 8374
	public global::HitNumber[] hitNumbers;

	// Token: 0x040020B7 RID: 8375
	private float targetAngle;

	// Token: 0x040020B8 RID: 8376
	private float minimumSpinTime;

	// Token: 0x040020B9 RID: 8377
	private bool isSpinning;

	// Token: 0x040020BA RID: 8378
	private bool decelerating;

	// Token: 0x040020BB RID: 8379
	private float elapsedTime;

	// Token: 0x040020BC RID: 8380
	private System.Random random;

	// Token: 0x040020BD RID: 8381
	[ServerVar]
	public static float spinFrequencySeconds = 45f;

	// Token: 0x040020BE RID: 8382
	public int spinNumber;

	// Token: 0x040020BF RID: 8383
	protected int targetNumber;

	// Token: 0x040020C0 RID: 8384
	public int lastPaidSpinNumber = -1;

	// Token: 0x040020C1 RID: 8385
	public List<global::BigWheelBettingTerminal> terminals = new List<global::BigWheelBettingTerminal>();
}
