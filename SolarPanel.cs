using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x02000372 RID: 882
public class SolarPanel : global::IOEntity
{
	// Token: 0x06003505 RID: 13573 RVA: 0x00151AD8 File Offset: 0x0014FCD8
	public override bool IsRootEntity()
	{
		return true;
	}

	// Token: 0x06003506 RID: 13574 RVA: 0x00151ADC File Offset: 0x0014FCDC
	public override int MaximalPowerOutput()
	{
		return this.maximalPowerOutput;
	}

	// Token: 0x06003507 RID: 13575 RVA: 0x00151AE4 File Offset: 0x0014FCE4
	public override int ConsumptionAmount()
	{
		return 0;
	}

	// Token: 0x06003508 RID: 13576 RVA: 0x00151AE8 File Offset: 0x0014FCE8
	public override void ServerInit()
	{
		base.ServerInit();
		this.lastSunUpdate = -4f;
		global::SolarPanel.WorkQueue.Add(this);
	}

	// Token: 0x06003509 RID: 13577 RVA: 0x00151B0C File Offset: 0x0014FD0C
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::SolarPanel.WorkQueue.Remove(this);
	}

	// Token: 0x0600350A RID: 13578 RVA: 0x00151B20 File Offset: 0x0014FD20
	public void SunUpdate()
	{
		int num;
		if (TOD_Sky.Instance.IsNight)
		{
			num = 0;
		}
		else
		{
			Vector3 sunDirection = TOD_Sky.Instance.SunDirection;
			float value = Vector3.Dot(this.sunSampler.forward, sunDirection);
			float num2 = Mathf.InverseLerp(this.dot_minimum, this.dot_maximum, value);
			if (num2 > 0f && !base.IsVisible(this.sunSampler.position + sunDirection * 100f, 101f))
			{
				num2 = 0f;
			}
			num = Mathf.FloorToInt((float)this.maximalPowerOutput * num2 * base.healthFraction);
		}
		bool flag = this.currentEnergy != num;
		this.currentEnergy = num;
		if (flag)
		{
			if (Interface.CallHook("OnSolarPanelSunUpdate", this, num) != null)
			{
				return;
			}
			this.MarkDirty();
		}
	}

	// Token: 0x0600350B RID: 13579 RVA: 0x00151BEC File Offset: 0x0014FDEC
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (outputSlot != 0)
		{
			return 0;
		}
		return this.currentEnergy;
	}

	// Token: 0x04001F8E RID: 8078
	public Transform sunSampler;

	// Token: 0x04001F8F RID: 8079
	public int maximalPowerOutput = 10;

	// Token: 0x04001F90 RID: 8080
	public float dot_minimum = 0.1f;

	// Token: 0x04001F91 RID: 8081
	public float dot_maximum = 0.6f;

	// Token: 0x04001F92 RID: 8082
	[ServerVar(Saved = true)]
	public static float sunUpdateBudgetMs = 0.05f;

	// Token: 0x04001F93 RID: 8083
	public static global::SolarPanel.SunUpdateWorkQueue WorkQueue = new global::SolarPanel.SunUpdateWorkQueue();

	// Token: 0x04001F94 RID: 8084
	private TimeSince lastSunUpdate;

	// Token: 0x02000373 RID: 883
	public class SunUpdateWorkQueue : PersistentObjectWorkQueue<global::SolarPanel>
	{
		// Token: 0x0600350E RID: 13582 RVA: 0x00151C3C File Offset: 0x0014FE3C
		protected override void RunJob(global::SolarPanel entity)
		{
			if (entity.lastSunUpdate < 5f)
			{
				return;
			}
			entity.lastSunUpdate = UnityEngine.Random.Range(-2f, 0f);
			entity.SunUpdate();
		}
	}
}
