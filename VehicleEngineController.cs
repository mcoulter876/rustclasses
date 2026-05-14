using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000A00 RID: 2560
public class VehicleEngineController<TOwner> where TOwner : global::BaseMountable, global::IEngineControllerUser
{
	// Token: 0x17000650 RID: 1616
	// (get) Token: 0x060051CC RID: 20940 RVA: 0x001D64EC File Offset: 0x001D46EC
	public global::VehicleEngineController<TOwner>.EngineState CurEngineState
	{
		get
		{
			if (this.owner.HasFlag(this.engineStartingFlag))
			{
				return global::VehicleEngineController<TOwner>.EngineState.Starting;
			}
			if (this.owner.HasFlag(global::BaseEntity.Flags.On))
			{
				return global::VehicleEngineController<TOwner>.EngineState.On;
			}
			return global::VehicleEngineController<TOwner>.EngineState.Off;
		}
	}

	// Token: 0x17000651 RID: 1617
	// (get) Token: 0x060051CD RID: 20941 RVA: 0x001D6520 File Offset: 0x001D4720
	public bool IsOn
	{
		get
		{
			return this.CurEngineState == global::VehicleEngineController<TOwner>.EngineState.On;
		}
	}

	// Token: 0x17000652 RID: 1618
	// (get) Token: 0x060051CE RID: 20942 RVA: 0x001D652C File Offset: 0x001D472C
	public bool IsOff
	{
		get
		{
			return this.CurEngineState == global::VehicleEngineController<TOwner>.EngineState.Off;
		}
	}

	// Token: 0x17000653 RID: 1619
	// (get) Token: 0x060051CF RID: 20943 RVA: 0x001D6538 File Offset: 0x001D4738
	public bool IsStarting
	{
		get
		{
			return this.CurEngineState == global::VehicleEngineController<TOwner>.EngineState.Starting;
		}
	}

	// Token: 0x17000654 RID: 1620
	// (get) Token: 0x060051D0 RID: 20944 RVA: 0x001D6544 File Offset: 0x001D4744
	public bool IsStartingOrOn
	{
		get
		{
			return this.CurEngineState > global::VehicleEngineController<TOwner>.EngineState.Off;
		}
	}

	// Token: 0x17000655 RID: 1621
	// (get) Token: 0x060051D1 RID: 20945 RVA: 0x001D6550 File Offset: 0x001D4750
	// (set) Token: 0x060051D2 RID: 20946 RVA: 0x001D6558 File Offset: 0x001D4758
	public global::IFuelSystem FuelSystem { get; private set; }

	// Token: 0x060051D3 RID: 20947 RVA: 0x001D6564 File Offset: 0x001D4764
	public VehicleEngineController(TOwner owner, global::IFuelSystem fuelSystem, bool isServer, float engineStartupTime, Transform waterloggedPoint = null, global::BaseEntity.Flags engineStartingFlag = global::BaseEntity.Flags.Reserved1)
	{
		this.FuelSystem = fuelSystem;
		this.owner = owner;
		this.isServer = isServer;
		this.engineStartupTime = engineStartupTime;
		this.waterloggedPoint = waterloggedPoint;
		this.engineStartingFlag = engineStartingFlag;
	}

	// Token: 0x060051D4 RID: 20948 RVA: 0x001D659C File Offset: 0x001D479C
	public global::VehicleEngineController<TOwner>.EngineState EngineStateFrom(global::BaseEntity.Flags flags)
	{
		if (flags.HasFlag(this.engineStartingFlag))
		{
			return global::VehicleEngineController<TOwner>.EngineState.Starting;
		}
		if (flags.HasFlag(global::BaseEntity.Flags.On))
		{
			return global::VehicleEngineController<TOwner>.EngineState.On;
		}
		return global::VehicleEngineController<TOwner>.EngineState.Off;
	}

	// Token: 0x060051D5 RID: 20949 RVA: 0x001D65D0 File Offset: 0x001D47D0
	public bool IsWaterlogged()
	{
		return this.waterloggedPoint != null && global::WaterLevel.Test(this.waterloggedPoint.position, true, true, this.owner);
	}

	// Token: 0x060051D6 RID: 20950 RVA: 0x001D6600 File Offset: 0x001D4800
	public void TryStartEngine(global::BasePlayer player)
	{
		if (!this.isServer)
		{
			return;
		}
		if (this.owner.IsDead())
		{
			return;
		}
		if (this.IsStartingOrOn)
		{
			return;
		}
		if (player.net == null)
		{
			return;
		}
		if (!this.CanRunEngine())
		{
			this.owner.OnEngineStartFailed();
			return;
		}
		if (Interface.CallHook("OnEngineStart", this.owner, player) != null)
		{
			return;
		}
		this.owner.SetFlag(this.engineStartingFlag, true, false, true);
		this.owner.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		this.owner.Invoke(new Action(this.FinishStartingEngine), this.engineStartupTime);
		Interface.CallHook("OnEngineStarted", this.owner, player);
	}

	// Token: 0x060051D7 RID: 20951 RVA: 0x001D66CC File Offset: 0x001D48CC
	public void FinishStartingEngine()
	{
		if (!this.isServer)
		{
			return;
		}
		if (this.owner.IsDead())
		{
			return;
		}
		if (this.IsOn)
		{
			return;
		}
		this.owner.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		this.owner.SetFlag(this.engineStartingFlag, false, false, true);
		Interface.CallHook("OnEngineStartFinished", this.owner);
	}

	// Token: 0x060051D8 RID: 20952 RVA: 0x001D673C File Offset: 0x001D493C
	public void StopEngine()
	{
		if (!this.isServer)
		{
			return;
		}
		if (this.IsOff)
		{
			return;
		}
		if (Interface.CallHook("OnEngineStop", this.owner) != null)
		{
			return;
		}
		this.CancelEngineStart();
		this.owner.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		this.owner.SetFlag(this.engineStartingFlag, false, false, true);
		Interface.CallHook("OnEngineStopped", this.owner);
	}

	// Token: 0x060051D9 RID: 20953 RVA: 0x001D67B4 File Offset: 0x001D49B4
	public void CheckEngineState()
	{
		if (this.IsStartingOrOn && !this.CanRunEngine())
		{
			this.StopEngine();
		}
	}

	// Token: 0x060051DA RID: 20954 RVA: 0x001D67CC File Offset: 0x001D49CC
	public bool CanRunEngine()
	{
		return this.owner.MeetsEngineRequirements() && this.FuelSystem.HasFuel(false) && !this.IsWaterlogged() && !this.owner.IsDead();
	}

	// Token: 0x060051DB RID: 20955 RVA: 0x001D680C File Offset: 0x001D4A0C
	public int TickFuel(float fuelPerSecond)
	{
		if (this.IsOn)
		{
			return this.FuelSystem.TryUseFuel(Time.fixedDeltaTime, fuelPerSecond);
		}
		return 0;
	}

	// Token: 0x060051DC RID: 20956 RVA: 0x001D682C File Offset: 0x001D4A2C
	public void UseFuel(int amount)
	{
		this.FuelSystem.RemoveFuel(amount);
	}

	// Token: 0x060051DD RID: 20957 RVA: 0x001D683C File Offset: 0x001D4A3C
	public void CancelEngineStart()
	{
		if (this.CurEngineState != global::VehicleEngineController<TOwner>.EngineState.Starting)
		{
			return;
		}
		this.owner.CancelInvoke(new Action(this.FinishStartingEngine));
	}

	// Token: 0x04004017 RID: 16407
	public readonly TOwner owner;

	// Token: 0x04004018 RID: 16408
	private readonly bool isServer;

	// Token: 0x04004019 RID: 16409
	public readonly float engineStartupTime;

	// Token: 0x0400401A RID: 16410
	public readonly Transform waterloggedPoint;

	// Token: 0x0400401B RID: 16411
	public readonly global::BaseEntity.Flags engineStartingFlag;

	// Token: 0x02000A01 RID: 2561
	public enum EngineState
	{
		// Token: 0x0400401D RID: 16413
		Off,
		// Token: 0x0400401E RID: 16414
		Starting,
		// Token: 0x0400401F RID: 16415
		On
	}
}
