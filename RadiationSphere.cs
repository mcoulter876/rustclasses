using System;
using System.Collections.Generic;
using ConVar;
using UnityEngine;

// Token: 0x020003F3 RID: 1011
public class RadiationSphere : global::BaseEntity
{
	// Token: 0x170003D3 RID: 979
	// (get) Token: 0x060036B1 RID: 14001 RVA: 0x0015986C File Offset: 0x00157A6C
	// (set) Token: 0x060036B2 RID: 14002 RVA: 0x00159874 File Offset: 0x00157A74
	public static List<global::RadiationSphere> All { get; private set; } = new List<global::RadiationSphere>();

	// Token: 0x060036B3 RID: 14003 RVA: 0x0015987C File Offset: 0x00157A7C
	public override void ServerInit()
	{
		base.ServerInit();
		this.radiationTriggers = base.GetComponentsInChildren<global::TriggerRadiation>();
		base.InvokeRandomized(new Action(this.UpdateRadiation), this.InvokeDelay, this.InvokeDelay, this.InvokeDelay / 10f);
		global::RadiationSphere.All.Add(this);
	}

	// Token: 0x060036B4 RID: 14004 RVA: 0x001598D0 File Offset: 0x00157AD0
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::RadiationSphere.All.Remove(this);
	}

	// Token: 0x060036B5 RID: 14005 RVA: 0x001598E4 File Offset: 0x00157AE4
	public void RestartRadiation()
	{
		this.timeStarted = UnityEngine.Time.time;
	}

	// Token: 0x060036B6 RID: 14006 RVA: 0x001598F4 File Offset: 0x00157AF4
	public void StopRadation()
	{
		this.timeStarted = 0f;
	}

	// Token: 0x060036B7 RID: 14007 RVA: 0x00159904 File Offset: 0x00157B04
	public void UpdateRadiation()
	{
		float num = this.RadiationCurve.Evaluate((UnityEngine.Time.time - this.timeStarted) / 60f * ConVar.Server.oilrig_radiation_time_scale) * ConVar.Server.oilrig_radiation_amount_scale;
		if (this.timeStarted == 0f)
		{
			num = 0f;
		}
		global::TriggerRadiation[] array = this.radiationTriggers;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].RadiationAmountOverride = num;
		}
		this.SetLights(num > ConVar.Server.oilrig_radiation_alarm_threshold);
	}

	// Token: 0x060036B8 RID: 14008 RVA: 0x0015997C File Offset: 0x00157B7C
	private void SetLights(bool state)
	{
		foreach (global::IOEntity ioentity in this.RadiationLights)
		{
			if (!(ioentity == null))
			{
				ioentity.SetFlag(global::BaseEntity.Flags.Reserved8, state, false, true);
			}
		}
	}

	// Token: 0x060036B9 RID: 14009 RVA: 0x001599E0 File Offset: 0x00157BE0
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		if (msg == "HackingStarted")
		{
			this.RestartRadiation();
		}
	}

	// Token: 0x060036BA RID: 14010 RVA: 0x001599F8 File Offset: 0x00157BF8
	public void OnPuzzleReset()
	{
		this.StopRadation();
	}

	// Token: 0x0400225D RID: 8797
	public AnimationCurve RadiationCurve;

	// Token: 0x0400225E RID: 8798
	public float InvokeDelay = 5f;

	// Token: 0x0400225F RID: 8799
	public List<global::IOEntity> RadiationLights = new List<global::IOEntity>();

	// Token: 0x04002260 RID: 8800
	private float timeStarted;

	// Token: 0x04002261 RID: 8801
	private global::TriggerRadiation[] radiationTriggers;

	// Token: 0x020003F4 RID: 1012
	private struct RadiationLight
	{
		// Token: 0x04002263 RID: 8803
		public global::IOEntity Light;

		// Token: 0x04002264 RID: 8804
		public Color OriginalColor;
	}
}
