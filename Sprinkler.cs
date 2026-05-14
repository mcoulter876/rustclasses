using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000378 RID: 888
public class Sprinkler : global::IOEntity
{
	// Token: 0x170003BF RID: 959
	// (get) Token: 0x0600351C RID: 13596 RVA: 0x00151EE4 File Offset: 0x001500E4
	public override bool BlockFluidDraining
	{
		get
		{
			return this.currentFuelSource != null;
		}
	}

	// Token: 0x0600351D RID: 13597 RVA: 0x00151EF4 File Offset: 0x001500F4
	public override int ConsumptionAmount()
	{
		return 2;
	}

	// Token: 0x0600351E RID: 13598 RVA: 0x00151EF8 File Offset: 0x001500F8
	public override int DesiredPower(int inputIndex = 0)
	{
		return Mathf.Clamp(this.currentEnergy, 0, this.ConsumptionAmount());
	}

	// Token: 0x0600351F RID: 13599 RVA: 0x00151F0C File Offset: 0x0015010C
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.UpdateHasPower(inputAmount, inputSlot);
		this.SetSprinklerState(inputAmount > 0);
	}

	// Token: 0x06003520 RID: 13600 RVA: 0x00151F20 File Offset: 0x00150120
	public override int CalculateCurrentEnergy(int inputAmount, int inputSlot)
	{
		return inputAmount;
	}

	// Token: 0x06003521 RID: 13601 RVA: 0x00151F24 File Offset: 0x00150124
	public void DoSplash()
	{
		using (TimeWarning.New("SprinklerSplash", 0))
		{
			global::Sprinkler.<>c__DisplayClass17_0 CS$<>8__locals1;
			CS$<>8__locals1.waterAmount = this.WaterPerSplash;
			using (PooledList<global::ISplashable> pooledList = Facepunch.Pool.Get<PooledList<global::ISplashable>>())
			{
				Vector3 position = this.Eyes.position;
				if (this.updateSplashableCache > this.SplashFrequency * 4f || this.forceUpdateSplashables)
				{
					this.cachedSplashables.Clear();
					this.forceUpdateSplashables = false;
					this.updateSplashableCache = 0f;
					Vector3 up = base.transform.up;
					float num = ConVar.Server.sprinklerEyeHeightOffset;
					float num2 = Vector3.Angle(up, Vector3.up) / 180f;
					num2 = Mathf.Clamp(num2, 0.2f, 1f);
					num *= num2;
					Vector3 vector = position + up * (ConVar.Server.sprinklerRadius * 0.5f);
					Vector3 b = position + up * num;
					List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
					Vector3 vector2 = Vector3.Lerp(vector, b, 0.5f);
					this.DynamicObjectsTrigger.transform.position = vector2;
					this.DynamicObjectsTrigger.transform.up = (vector2 - vector).normalized;
					global::SplashableStaticGrid.UpdateMobileSplashables();
					global::SplashableStaticGrid.Grid.Query(vector2.x, vector2.z, ConVar.Server.sprinklerRadius, list);
					if (list.Count > 0)
					{
						OBB obb = new OBB(this.DynamicObjectsTrigger.transform.TransformPoint(this.DynamicObjectsTrigger.Capsule.center), new Vector3(ConVar.Server.sprinklerRadius, num, ConVar.Server.sprinklerRadius), this.DynamicObjectsTrigger.transform.rotation);
						foreach (global::BaseEntity baseEntity in list)
						{
							global::ISplashable item;
							if (baseEntity != null && obb.Intersects(baseEntity.WorldSpaceBounds()) && this.<DoSplash>g__ProcessEntity|17_0(baseEntity, out item, ref CS$<>8__locals1) && baseEntity.IsVisible(position, float.PositiveInfinity))
							{
								this.cachedSplashables.Add(item);
							}
						}
					}
					Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
				}
				foreach (global::ISplashable item2 in this.cachedSplashables)
				{
					pooledList.Add(item2);
				}
				using (TimeWarning.New("UpdateDynamicSplashables", 0))
				{
					if (this.DynamicObjectsTrigger.entityContents != null)
					{
						foreach (global::BaseEntity baseEntity2 in this.DynamicObjectsTrigger.entityContents)
						{
							global::ISplashable item3;
							if (this.<DoSplash>g__ProcessEntity|17_0(baseEntity2, out item3, ref CS$<>8__locals1))
							{
								if (this.DynamicObjectsTrigger.ShouldCheckLineOfSight(baseEntity2))
								{
									this.DynamicObjectsTrigger.RecordLineOfSight(baseEntity2, baseEntity2.IsVisible(position, float.PositiveInfinity));
								}
								if (this.DynamicObjectsTrigger.HasLineOfSight(baseEntity2))
								{
									pooledList.Add(item3);
								}
							}
						}
					}
				}
				if (pooledList.Count > 0)
				{
					int num3 = CS$<>8__locals1.waterAmount / pooledList.Count;
					float num4 = (float)(CS$<>8__locals1.waterAmount % pooledList.Count) / (float)pooledList.Count;
					foreach (global::ISplashable splashable in pooledList)
					{
						int amount = num3 + ((UnityEngine.Random.value < num4) ? 1 : 0);
						if (!splashable.IsUnityNull<global::ISplashable>() && splashable.WantsSplash(this.currentFuelType, amount))
						{
							int num5 = splashable.DoSplash(this.currentFuelType, amount);
							CS$<>8__locals1.waterAmount -= num5;
							if (CS$<>8__locals1.waterAmount <= 0)
							{
								break;
							}
						}
					}
				}
				if (this.DecayPerSplash > 0f)
				{
					base.Hurt(this.DecayPerSplash);
				}
			}
		}
		Interface.CallHook("OnSprinklerSplashed", this);
	}

	// Token: 0x06003522 RID: 13602 RVA: 0x001523D4 File Offset: 0x001505D4
	public void SetSprinklerState(bool wantsOn)
	{
		if (wantsOn)
		{
			this.TurnOn();
			return;
		}
		this.TurnOff();
	}

	// Token: 0x06003523 RID: 13603 RVA: 0x001523E8 File Offset: 0x001505E8
	public void TurnOn()
	{
		if (base.IsOn())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		if (this.currentFuelType != null)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved3, this.currentFuelType.baseRadioactivity > 0f, false, true);
		}
		this.forceUpdateSplashables = true;
		if (!base.IsInvoking(new Action(this.DoSplash)))
		{
			base.InvokeRandomized(new Action(this.DoSplash), this.SplashFrequency * 0.5f, this.SplashFrequency, this.SplashFrequency * 0.2f);
		}
	}

	// Token: 0x06003524 RID: 13604 RVA: 0x00152480 File Offset: 0x00150680
	public void TurnOff()
	{
		if (!base.IsOn())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		if (base.IsInvoking(new Action(this.DoSplash)))
		{
			base.CancelInvoke(new Action(this.DoSplash));
		}
		this.currentFuelSource = null;
		this.currentFuelType = null;
	}

	// Token: 0x06003525 RID: 13605 RVA: 0x001524E4 File Offset: 0x001506E4
	public override void SetFuelType(global::ItemDefinition def, global::IOEntity source)
	{
		base.SetFuelType(def, source);
		this.currentFuelType = def;
		this.currentFuelSource = source;
		if (this.currentFuelType != null)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved3, this.currentFuelType.baseRadioactivity > 0f && base.IsOn(), false, true);
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
	}

	// Token: 0x06003526 RID: 13606 RVA: 0x0015254C File Offset: 0x0015074C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.fromDisk)
		{
			if (ConVar.Server.useLegacySprinklerLoadProcess)
			{
				base.SetFlag(global::BaseEntity.Flags.On, false, false, false);
				return;
			}
			if (base.HasFlag(global::BaseEntity.Flags.On) && !base.IsInvoking(new Action(this.DoSplash)))
			{
				base.InvokeRandomized(new Action(this.DoSplash), this.SplashFrequency * 0.5f, this.SplashFrequency, this.SplashFrequency * 0.2f);
			}
		}
	}

	// Token: 0x06003528 RID: 13608 RVA: 0x001525F8 File Offset: 0x001507F8
	[CompilerGenerated]
	private bool <DoSplash>g__ProcessEntity|17_0(global::BaseEntity targetEnt, out global::ISplashable foundSplashable, ref global::Sprinkler.<>c__DisplayClass17_0 A_3)
	{
		foundSplashable = null;
		if (targetEnt.isClient)
		{
			return false;
		}
		global::ISplashable splashable = targetEnt as global::ISplashable;
		if (splashable == null || !splashable.WantsSplash(this.currentFuelType, A_3.waterAmount))
		{
			return false;
		}
		global::IOEntity ioentity = targetEnt as global::IOEntity;
		if (ioentity != null && base.IsConnectedTo(ioentity, global::IOEntity.backtracking, false))
		{
			return false;
		}
		if (targetEnt is global::BasePlayer && this.currentFuelType.baseRadioactivity > 0f)
		{
			return false;
		}
		foundSplashable = splashable;
		return true;
	}

	// Token: 0x04001FA6 RID: 8102
	public float SplashFrequency = 1f;

	// Token: 0x04001FA7 RID: 8103
	public Transform Eyes;

	// Token: 0x04001FA8 RID: 8104
	public int WaterPerSplash = 1;

	// Token: 0x04001FA9 RID: 8105
	public float DecayPerSplash = 0.8f;

	// Token: 0x04001FAA RID: 8106
	public const global::BaseEntity.Flags Flag_Radiation = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04001FAB RID: 8107
	public global::TriggerSplashable DynamicObjectsTrigger;

	// Token: 0x04001FAC RID: 8108
	public global::ItemDefinition currentFuelType;

	// Token: 0x04001FAD RID: 8109
	private global::IOEntity currentFuelSource;

	// Token: 0x04001FAE RID: 8110
	private HashSet<global::ISplashable> cachedSplashables = new HashSet<global::ISplashable>();

	// Token: 0x04001FAF RID: 8111
	private TimeSince updateSplashableCache;

	// Token: 0x04001FB0 RID: 8112
	private bool forceUpdateSplashables;
}
