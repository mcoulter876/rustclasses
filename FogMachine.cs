using System;
using ConVar;
using Facepunch.Rust;
using Network;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200005B RID: 91
public class FogMachine : global::ContainerIOEntity, global::IAlwaysOn
{
	// Token: 0x06000182 RID: 386 RVA: 0x000090D4 File Offset: 0x000072D4
	public bool IsEmitting()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved6);
	}

	// Token: 0x06000183 RID: 387 RVA: 0x000090E4 File Offset: 0x000072E4
	public bool HasJuice()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved5);
	}

	// Token: 0x06000184 RID: 388 RVA: 0x000090F4 File Offset: 0x000072F4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void SetFogOn(global::BaseEntity.RPCMessage msg)
	{
		if (this.IsEmitting())
		{
			return;
		}
		if (base.IsOn())
		{
			return;
		}
		if (!this.HasFuel())
		{
			return;
		}
		if (!msg.player.CanBuild())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.InvokeRepeating(new Action(this.StartFogging), 0f, this.fogLength - 1f);
	}

	// Token: 0x06000185 RID: 389 RVA: 0x00009158 File Offset: 0x00007358
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void SetFogOff(global::BaseEntity.RPCMessage msg)
	{
		if (!base.IsOn())
		{
			return;
		}
		if (!msg.player.CanBuild())
		{
			return;
		}
		base.CancelInvoke(new Action(this.StartFogging));
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
	}

	// Token: 0x06000186 RID: 390 RVA: 0x00009190 File Offset: 0x00007390
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void SetMotionDetection(global::BaseEntity.RPCMessage msg)
	{
		bool flag = msg.read.Bit();
		if (!msg.player.CanBuild())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved9, flag, false, true);
		if (flag)
		{
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		}
		this.UpdateMotionMode();
	}

	// Token: 0x06000187 RID: 391 RVA: 0x000091D8 File Offset: 0x000073D8
	public void UpdateMotionMode()
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved9))
		{
			base.InvokeRandomized(new Action(this.CheckTrigger), UnityEngine.Random.Range(0f, 1.5f), 1f, 0.5f);
			return;
		}
		base.CancelInvoke(new Action(this.CheckTrigger));
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00009230 File Offset: 0x00007430
	public void CheckTrigger()
	{
		if (this.IsEmitting() || this.motionTrigger == null || !this.motionTrigger.HasAnyEntityContents)
		{
			return;
		}
		global::BuildingPrivlidge cachedTc = this.GetCachedTc();
		Vector3 targetPos = base.transform.position + Vector3.up * 0.1f;
		foreach (global::BaseEntity baseEntity in this.motionTrigger.entityContents)
		{
			global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
			if (basePlayer != null && !basePlayer.IsSleeping() && basePlayer.IsAlive() && (cachedTc == null || !cachedTc.IsAuthed(basePlayer)) && basePlayer.CanSee(basePlayer.eyes.position, targetPos))
			{
				this.StartFogging();
				break;
			}
		}
	}

	// Token: 0x06000189 RID: 393 RVA: 0x00009318 File Offset: 0x00007518
	private global::BuildingPrivlidge GetCachedTc()
	{
		if (this._cachedTc != null && this._cachedTc.IsDestroyed)
		{
			this._cachedTc = null;
		}
		if (this._cachedTc == null || UnityEngine.Time.realtimeSinceStartup > this._cacheTimeout)
		{
			this._cachedTc = null;
			global::BuildingManager.Building building = base.GetBuilding();
			if (building != null)
			{
				this._cachedTc = building.GetDominatingBuildingPrivilege();
			}
			if (this._cachedTc == null)
			{
				return base.GetNearestBuildingPrivilege(true, 10f);
			}
			this._cacheTimeout = UnityEngine.Time.realtimeSinceStartup + 3f;
		}
		return this._cachedTc;
	}

	// Token: 0x0600018A RID: 394 RVA: 0x000093B4 File Offset: 0x000075B4
	public void StartFogging()
	{
		if (!this.UseFuel(1f))
		{
			base.CancelInvoke(new Action(this.StartFogging));
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved6, true, false, true);
		base.Invoke(new Action(this.EnableFogField), 1f);
		base.Invoke(new Action(this.DisableNozzle), this.nozzleBlastDuration);
		base.Invoke(new Action(this.FinishFogging), this.fogLength);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x00009444 File Offset: 0x00007644
	public virtual void EnableFogField()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved10, true, false, true);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00009454 File Offset: 0x00007654
	public void DisableNozzle()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
	}

	// Token: 0x0600018D RID: 397 RVA: 0x00009464 File Offset: 0x00007664
	public virtual void FinishFogging()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
	}

	// Token: 0x0600018E RID: 398 RVA: 0x00009474 File Offset: 0x00007674
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved6, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved5, this.HasFuel(), false, true);
		if (base.IsOn())
		{
			base.InvokeRepeating(new Action(this.StartFogging), 0f, this.fogLength - 1f);
		}
		this.UpdateMotionMode();
	}

	// Token: 0x0600018F RID: 399 RVA: 0x000094E8 File Offset: 0x000076E8
	public override void PlayerStoppedLooting(global::BasePlayer player)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved5, this.HasFuel(), false, true);
		base.PlayerStoppedLooting(player);
	}

	// Token: 0x06000190 RID: 400 RVA: 0x00009504 File Offset: 0x00007704
	public int GetFuelAmount()
	{
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null || slot.amount < 1)
		{
			return 0;
		}
		return slot.amount;
	}

	// Token: 0x06000191 RID: 401 RVA: 0x00009534 File Offset: 0x00007734
	public bool HasFuel()
	{
		return this.IsAlwaysOn() || this.GetFuelAmount() >= 1;
	}

	// Token: 0x06000192 RID: 402 RVA: 0x0000954C File Offset: 0x0000774C
	public bool UseFuel(float seconds)
	{
		if (this.IsAlwaysOn())
		{
			return true;
		}
		global::Item slot = base.inventory.GetSlot(0);
		if (slot == null || slot.amount < 1)
		{
			return false;
		}
		this.pendingFuel += seconds * this.fuelPerSec;
		if (this.pendingFuel >= 1f)
		{
			int num = Mathf.FloorToInt(this.pendingFuel);
			slot.UseItem(num);
			Facepunch.Rust.Analytics.Azure.AddPendingItems(this, slot.info.shortname, num, "fog", true, false);
			this.pendingFuel -= (float)num;
		}
		return true;
	}

	// Token: 0x06000193 RID: 403 RVA: 0x000095DC File Offset: 0x000077DC
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.UpdateHasPower(inputAmount, inputSlot);
		bool flag = false;
		if (inputSlot == 0)
		{
			flag = (inputAmount > 0);
		}
		else if (inputSlot == 1)
		{
			if (inputAmount == 0)
			{
				return;
			}
			flag = true;
		}
		else if (inputSlot == 2)
		{
			if (inputAmount == 0)
			{
				return;
			}
			flag = false;
		}
		if (flag)
		{
			if (this.IsEmitting())
			{
				return;
			}
			if (base.IsOn())
			{
				return;
			}
			if (!this.HasFuel())
			{
				return;
			}
			base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
			base.InvokeRepeating(new Action(this.StartFogging), 0f, this.fogLength - 1f);
			return;
		}
		else
		{
			if (!base.IsOn())
			{
				return;
			}
			base.CancelInvoke(new Action(this.StartFogging));
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
			return;
		}
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00009684 File Offset: 0x00007884
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00009688 File Offset: 0x00007888
	public virtual bool IsAlwaysOn()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved11) && ConVar.Creative.alwaysOnEnabled;
	}

	// Token: 0x06000196 RID: 406 RVA: 0x000096A0 File Offset: 0x000078A0
	public void SetAlwaysOn(bool flag)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved11, flag, false, true);
		this.AlwaysOnToggled(flag);
	}

	// Token: 0x06000197 RID: 407 RVA: 0x000096B8 File Offset: 0x000078B8
	public void AlwaysOnToggled(bool flag)
	{
		if (flag)
		{
			if (this.IsEmitting())
			{
				return;
			}
			if (base.IsOn())
			{
				return;
			}
			if (!this.HasFuel())
			{
				return;
			}
			base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
			base.InvokeRepeating(new Action(this.StartFogging), 0f, this.fogLength - 1f);
			return;
		}
		else
		{
			if (!base.IsOn())
			{
				return;
			}
			base.CancelInvoke(new Action(this.StartFogging));
			base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
			return;
		}
	}

	// Token: 0x06000198 RID: 408 RVA: 0x00009738 File Offset: 0x00007938
	public virtual bool MotionModeEnabled()
	{
		return true;
	}

	// Token: 0x06000199 RID: 409 RVA: 0x0000973C File Offset: 0x0000793C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("FogMachine.OnRpcMessage", 0))
		{
			if (rpc == 2788115565U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetFogOff ");
				}
				using (TimeWarning.New("SetFogOff", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2788115565U, "SetFogOff", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage fogOff = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetFogOff(fogOff);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SetFogOff", true);
					}
				}
				return true;
			}
			if (rpc == 3905831928U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetFogOn ");
				}
				using (TimeWarning.New("SetFogOn", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3905831928U, "SetFogOn", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage fogOn = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetFogOn(fogOn);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SetFogOn", true);
					}
				}
				return true;
			}
			if (rpc == 1773639087U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SetMotionDetection ");
				}
				using (TimeWarning.New("SetMotionDetection", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1773639087U, "SetMotionDetection", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage motionDetection = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SetMotionDetection(motionDetection);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in SetMotionDetection", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x04000182 RID: 386
	public const global::BaseEntity.Flags FogFieldOn = global::BaseEntity.Flags.Reserved10;

	// Token: 0x04000183 RID: 387
	public const global::BaseEntity.Flags MotionMode = global::BaseEntity.Flags.Reserved9;

	// Token: 0x04000184 RID: 388
	public const global::BaseEntity.Flags Emitting = global::BaseEntity.Flags.Reserved6;

	// Token: 0x04000185 RID: 389
	public const global::BaseEntity.Flags Flag_HasJuice = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04000186 RID: 390
	public const global::BaseEntity.Flags AlwaysOn = global::BaseEntity.Flags.Reserved11;

	// Token: 0x04000187 RID: 391
	public float fogLength = 60f;

	// Token: 0x04000188 RID: 392
	public float nozzleBlastDuration = 5f;

	// Token: 0x04000189 RID: 393
	public float fuelPerSec = 1f;

	// Token: 0x0400018A RID: 394
	public global::TriggerBase motionTrigger;

	// Token: 0x0400018B RID: 395
	private global::BuildingPrivlidge _cachedTc;

	// Token: 0x0400018C RID: 396
	private float _cacheTimeout;

	// Token: 0x0400018D RID: 397
	private float pendingFuel;
}
