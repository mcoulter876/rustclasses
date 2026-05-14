using System;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;

// Token: 0x0200039C RID: 924
public class ElectricWindmill : global::IOEntity
{
	// Token: 0x06003597 RID: 13719 RVA: 0x00154418 File Offset: 0x00152618
	public override int MaximalPowerOutput()
	{
		return this.maxPowerGeneration;
	}

	// Token: 0x06003598 RID: 13720 RVA: 0x00154420 File Offset: 0x00152620
	public override bool IsRootEntity()
	{
		return true;
	}

	// Token: 0x06003599 RID: 13721 RVA: 0x00154424 File Offset: 0x00152624
	public Vector3 GetWindAimDir(float time)
	{
		float num = time / 3600f * 360f;
		int num2 = 10;
		Vector3 vector = new Vector3(Mathf.Sin(num * 0.017453292f) * (float)num2, 0f, Mathf.Cos(num * 0.017453292f) * (float)num2);
		return vector.normalized;
	}

	// Token: 0x0600359A RID: 13722 RVA: 0x00154474 File Offset: 0x00152674
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRandomized(new Action(this.WindUpdate), 1f, 20f, 2f);
		RaycastHit raycastHit;
		if (global::GamePhysics.Trace(new Ray(base.transform.position, Vector3.down), 0f, out raycastHit, 10f, 8454144, QueryTriggerInteraction.Ignore, this))
		{
			this.cachedHeight = base.transform.position.y - raycastHit.point.y;
			return;
		}
		this.cachedHeight = base.transform.position.y - global::TerrainMeta.HeightMap.GetHeight(base.transform.position);
	}

	// Token: 0x0600359B RID: 13723 RVA: 0x00154528 File Offset: 0x00152728
	public bool AmIVisible()
	{
		int num = 15;
		Vector3 a = base.transform.position + Vector3.up * 6f;
		if (!base.IsVisible(a + base.transform.up * (float)num, (float)(num + 1)))
		{
			return false;
		}
		Vector3 windAimDir = this.GetWindAimDir(Time.time);
		return base.IsVisible(a + windAimDir * (float)num, (float)(num + 1));
	}

	// Token: 0x0600359C RID: 13724 RVA: 0x001545A8 File Offset: 0x001527A8
	public void WindUpdate()
	{
		if (Interface.CallHook("OnWindmillUpdate", this) != null)
		{
			return;
		}
		this.serverWindSpeed = this.GetWindSpeedScale();
		if (!this.AmIVisible())
		{
			this.serverWindSpeed = 0f;
		}
		int num = Mathf.FloorToInt((float)this.maxPowerGeneration * this.serverWindSpeed);
		bool flag = this.currentEnergy != num;
		this.currentEnergy = num;
		if (flag)
		{
			this.MarkDirty();
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		Interface.CallHook("OnWindmillUpdated", this);
	}

	// Token: 0x0600359D RID: 13725 RVA: 0x00154628 File Offset: 0x00152828
	public float GetWindSpeedScale()
	{
		float num = Time.time / 600f;
		float num2 = base.transform.position.x / 512f;
		float num3 = base.transform.position.z / 512f;
		float num4 = Mathf.PerlinNoise(num2 + num, num3 + num * 0.1f);
		float num5 = this.cachedHeight;
		if (num5 < 0f)
		{
			num5 = 0f;
		}
		return Mathf.Clamp01(Mathf.InverseLerp(0f, 50f, num5) * 0.5f + num4);
	}

	// Token: 0x0600359E RID: 13726 RVA: 0x001546B4 File Offset: 0x001528B4
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		if (outputSlot != 0)
		{
			return 0;
		}
		return this.currentEnergy;
	}

	// Token: 0x0600359F RID: 13727 RVA: 0x001546C4 File Offset: 0x001528C4
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (!info.forDisk)
		{
			if (info.msg.ioEntity == null)
			{
				info.msg.ioEntity = Pool.Get<ProtoBuf.IOEntity>();
			}
			info.msg.ioEntity.genericFloat1 = Time.time;
			info.msg.ioEntity.genericFloat2 = this.serverWindSpeed;
		}
	}

	// Token: 0x060035A0 RID: 13728 RVA: 0x00154728 File Offset: 0x00152928
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
	}

	// Token: 0x0400207C RID: 8316
	public Animator animator;

	// Token: 0x0400207D RID: 8317
	public int maxPowerGeneration = 100;

	// Token: 0x0400207E RID: 8318
	public Transform vaneRot;

	// Token: 0x0400207F RID: 8319
	public Transform sailsRot;

	// Token: 0x04002080 RID: 8320
	public global::SoundDefinition wooshSound;

	// Token: 0x04002081 RID: 8321
	public Transform wooshOrigin;

	// Token: 0x04002082 RID: 8322
	private float cachedHeight;

	// Token: 0x04002083 RID: 8323
	public float serverWindSpeed;
}
