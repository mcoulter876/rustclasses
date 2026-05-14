using System;
using UnityEngine;

// Token: 0x0200099B RID: 2459
public class HumanFuelSystem : global::IFuelSystem
{
	// Token: 0x06004FE4 RID: 20452 RVA: 0x001CEBB0 File Offset: 0x001CCDB0
	public HumanFuelSystem(bool isServer, global::BaseVehicle owner, float percentFood)
	{
		this.isServer = isServer;
		this.percentFood = Mathf.Clamp01(percentFood);
		this.vehilceRef.Set(owner);
	}

	// Token: 0x06004FE5 RID: 20453 RVA: 0x001CEBD8 File Offset: 0x001CCDD8
	public bool HasValidInstance(bool isServer)
	{
		return this.vehilceRef.IsValid(isServer);
	}

	// Token: 0x06004FE6 RID: 20454 RVA: 0x001CEBE8 File Offset: 0x001CCDE8
	public NetworkableId GetInstanceID()
	{
		return this.vehilceRef.uid;
	}

	// Token: 0x06004FE7 RID: 20455 RVA: 0x001CEBF8 File Offset: 0x001CCDF8
	public void SetInstanceID(NetworkableId uid)
	{
		this.vehilceRef.uid = uid;
	}

	// Token: 0x06004FE8 RID: 20456 RVA: 0x001CEC08 File Offset: 0x001CCE08
	private global::BaseVehicle GetVehilce()
	{
		global::BaseVehicle baseVehicle = this.vehilceRef.Get(this.isServer);
		if (baseVehicle.IsValid())
		{
			return baseVehicle;
		}
		return null;
	}

	// Token: 0x06004FE9 RID: 20457 RVA: 0x001CEC34 File Offset: 0x001CCE34
	public int GetFuelCapacity()
	{
		return 0;
	}

	// Token: 0x06004FEA RID: 20458 RVA: 0x001CEC38 File Offset: 0x001CCE38
	public bool CheckNewChild(global::BaseEntity child)
	{
		return false;
	}

	// Token: 0x06004FEB RID: 20459 RVA: 0x001CEC3C File Offset: 0x001CCE3C
	public int GetFuelAmount()
	{
		global::BasePlayer basePlayer;
		if (this.TryGetHuman(out basePlayer))
		{
			float value = basePlayer.metabolism.calories.value;
			float value2 = basePlayer.metabolism.hydration.value;
			return Mathf.FloorToInt(value + value2);
		}
		return 0;
	}

	// Token: 0x06004FEC RID: 20460 RVA: 0x001CEC80 File Offset: 0x001CCE80
	public float GetFuelFraction()
	{
		global::BasePlayer basePlayer;
		if (this.TryGetHuman(out basePlayer))
		{
			float num = basePlayer.metabolism.calories.Fraction() * this.percentFood;
			float num2 = basePlayer.metabolism.hydration.Fraction() * (1f - this.percentFood);
			return num + num2;
		}
		return 0f;
	}

	// Token: 0x06004FED RID: 20461 RVA: 0x001CECD4 File Offset: 0x001CCED4
	public bool HasFuel(bool forceCheck = false)
	{
		global::BasePlayer basePlayer;
		if (!this.TryGetHuman(out basePlayer))
		{
			return false;
		}
		if (this.percentFood == 0f)
		{
			return basePlayer.metabolism.hydration.Fraction() > 0f;
		}
		if (this.percentFood == 1f)
		{
			return basePlayer.metabolism.calories.Fraction() > 0f;
		}
		return basePlayer.metabolism.hydration.Fraction() > 0f || basePlayer.metabolism.calories.Fraction() > 0f;
	}

	// Token: 0x06004FEE RID: 20462 RVA: 0x001CED68 File Offset: 0x001CCF68
	public int TryUseFuel(float seconds, float fuelUsedPerSecond)
	{
		global::BasePlayer basePlayer;
		if (!this.TryGetHuman(out basePlayer))
		{
			return 0;
		}
		this.pendingFuel += seconds + fuelUsedPerSecond;
		if (this.pendingFuel >= 1f)
		{
			global::MetabolismAttribute calories = basePlayer.metabolism.calories;
			global::MetabolismAttribute hydration = basePlayer.metabolism.hydration;
			float val = fuelUsedPerSecond * this.percentFood;
			float val2 = fuelUsedPerSecond * (1f - this.percentFood);
			float value = calories.value;
			calories.Subtract(val);
			this.pendingFuel -= (float)Mathf.RoundToInt(value - calories.value);
			float value2 = hydration.value;
			hydration.Subtract(val2);
			this.pendingFuel -= (float)Mathf.RoundToInt(value2 - hydration.value);
		}
		return 0;
	}

	// Token: 0x06004FEF RID: 20463 RVA: 0x001CEE2C File Offset: 0x001CD02C
	public void LootFuel(global::BasePlayer player)
	{
	}

	// Token: 0x06004FF0 RID: 20464 RVA: 0x001CEE30 File Offset: 0x001CD030
	public void AddFuel(int amount)
	{
	}

	// Token: 0x06004FF1 RID: 20465 RVA: 0x001CEE34 File Offset: 0x001CD034
	public void RemoveFuel(int amount)
	{
	}

	// Token: 0x06004FF2 RID: 20466 RVA: 0x001CEE38 File Offset: 0x001CD038
	public void FillFuel()
	{
	}

	// Token: 0x06004FF3 RID: 20467 RVA: 0x001CEE3C File Offset: 0x001CD03C
	private bool TryGetHuman(out global::BasePlayer driver)
	{
		driver = null;
		global::BaseVehicle vehilce = this.GetVehilce();
		if (vehilce != null)
		{
			driver = vehilce.GetDriver();
		}
		return driver != null;
	}

	// Token: 0x04003DDA RID: 15834
	private readonly bool isServer;

	// Token: 0x04003DDB RID: 15835
	private float percentFood;

	// Token: 0x04003DDC RID: 15836
	private global::EntityRef<global::BaseVehicle> vehilceRef;

	// Token: 0x04003DDD RID: 15837
	private float pendingFuel;
}
