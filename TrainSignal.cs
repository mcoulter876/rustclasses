using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020008BA RID: 2234
public class TrainSignal : global::BaseEntity
{
	// Token: 0x06004B8E RID: 19342 RVA: 0x001B8EBC File Offset: 0x001B70BC
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isClient)
		{
			if ((next & global::BaseEntity.Flags.Reserved1) == global::BaseEntity.Flags.Reserved1)
			{
				this.SetLightState(global::TrainSignal.LightState.Red);
				return;
			}
			if ((next & global::BaseEntity.Flags.Reserved2) == global::BaseEntity.Flags.Reserved2)
			{
				this.SetLightState(global::TrainSignal.LightState.Yellow);
				return;
			}
			if ((next & global::BaseEntity.Flags.Reserved3) == global::BaseEntity.Flags.Reserved3)
			{
				this.SetLightState(global::TrainSignal.LightState.Green);
			}
		}
	}

	// Token: 0x06004B8F RID: 19343 RVA: 0x001B8F1C File Offset: 0x001B711C
	private void SetLightState(global::TrainSignal.LightState newState)
	{
		if (this.lightState == newState)
		{
			return;
		}
		this.lightState = newState;
		if (base.isServer)
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved1, newState == global::TrainSignal.LightState.Red, false, false);
			base.SetFlag(global::BaseEntity.Flags.Reserved2, newState == global::TrainSignal.LightState.Yellow, false, false);
			base.SetFlag(global::BaseEntity.Flags.Reserved3, newState == global::TrainSignal.LightState.Green, false, false);
			base.SendNetworkUpdate_Flags();
		}
	}

	// Token: 0x170005A1 RID: 1441
	// (get) Token: 0x06004B90 RID: 19344 RVA: 0x001B8F7C File Offset: 0x001B717C
	public float SplineDist
	{
		get
		{
			return this.ourSplineDist;
		}
	}

	// Token: 0x170005A2 RID: 1442
	// (get) Token: 0x06004B91 RID: 19345 RVA: 0x001B8F84 File Offset: 0x001B7184
	public bool HasNextSignal
	{
		get
		{
			return this.nextSignal != null;
		}
	}

	// Token: 0x06004B92 RID: 19346 RVA: 0x001B8F94 File Offset: 0x001B7194
	public override void ServerInit()
	{
		base.ServerInit();
		if (global::TrainTrackSpline.TryFindTrackNear(base.transform.position, 10f, out this.ourSpline, out this.ourSplineDist))
		{
			this.ourSpline.RegisterSignal(this);
			base.Invoke(new Action(this.SetUpSignal), 0f);
			return;
		}
		Debug.LogWarning("TrainSignal found no nearby track. Disabling lights.");
		this.SetLightState(global::TrainSignal.LightState.None);
	}

	// Token: 0x06004B93 RID: 19347 RVA: 0x001B9000 File Offset: 0x001B7200
	private void SetUpSignal()
	{
		if (this.ourSpline != null)
		{
			global::TrainTrackSpline trainTrackSpline = this.ourSpline;
			float prevSplineDist = this.ourSplineDist;
			Vector3 askerForward = -base.transform.forward;
			float distMoved = 500f;
			global::TrainTrackSpline.MoveRequest.SplineAction onSpline = new global::TrainTrackSpline.MoveRequest.SplineAction(this.ProcessSplineSection);
			global::TrainTrackSpline.MoveResult moveResult = trainTrackSpline.MoveAlongSpline(prevSplineDist, askerForward, distMoved, default(global::TrainTrackSpline.TrackRequest), onSpline);
			if (!this.testFX)
			{
				this.RefreshLightState();
				base.InvokeRandomized(new Action(this.RefreshLightState), 1f, 1f, 0.1f);
			}
			Debug.DrawLine(base.transform.position, moveResult.spline.GetPosition(moveResult.distAlongSpline), this.IsForward() ? Color.blue : Color.cyan, 1000f);
		}
		if (this.testFX)
		{
			base.InvokeRepeating(new Action(this.TestLights), 1f, 1f);
		}
	}

	// Token: 0x06004B94 RID: 19348 RVA: 0x001B90EC File Offset: 0x001B72EC
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		if (this.ourSplines.Count > 0)
		{
			this.ourSplines[0].spline.DeregisterSignal(this);
		}
	}

	// Token: 0x06004B95 RID: 19349 RVA: 0x001B911C File Offset: 0x001B731C
	public void RefreshLightState()
	{
		global::TrainSignal.LightState lightState;
		if (this.HasOccupant())
		{
			lightState = global::TrainSignal.LightState.Red;
		}
		else if (this.HasNextSignal)
		{
			if (this.nextSignal.lightState == global::TrainSignal.LightState.Red)
			{
				lightState = global::TrainSignal.LightState.Yellow;
			}
			else
			{
				lightState = global::TrainSignal.LightState.Green;
			}
		}
		else
		{
			lightState = global::TrainSignal.LightState.Green;
		}
		if (lightState == global::TrainSignal.LightState.Green)
		{
			if (this.prevTargetLightState == global::TrainSignal.LightState.Green)
			{
				this.SetLightState(lightState);
			}
		}
		else
		{
			this.SetLightState(lightState);
		}
		this.prevTargetLightState = lightState;
	}

	// Token: 0x06004B96 RID: 19350 RVA: 0x001B917C File Offset: 0x001B737C
	private bool HasOccupant()
	{
		foreach (global::TrainSignal.SplineSection splineSection in this.ourSplines)
		{
			foreach (global::TrainTrackSpline.ITrainTrackUser trainTrackUser in splineSection.spline.trackUsers)
			{
				float frontWheelSplineDist = trainTrackUser.FrontWheelSplineDist;
				if (frontWheelSplineDist >= splineSection.startDist && frontWheelSplineDist <= splineSection.endDist)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06004B97 RID: 19351 RVA: 0x001B9228 File Offset: 0x001B7428
	public bool IsForward()
	{
		return this.ourSpline.IsForward(-base.transform.forward, this.ourSplineDist);
	}

	// Token: 0x06004B98 RID: 19352 RVA: 0x001B924C File Offset: 0x001B744C
	private void TestLights()
	{
		this.SetLightState((global::TrainSignal.LightState)UnityEngine.Random.Range(1, 4));
	}

	// Token: 0x06004B99 RID: 19353 RVA: 0x001B925C File Offset: 0x001B745C
	private global::TrainTrackSpline.MoveResult ProcessSplineSection(global::TrainTrackSpline.MoveResult result, global::TrainTrackSpline.MoveRequest request, global::TrainTrackSpline spline, float splineLength)
	{
		float num = request.distAlongSpline;
		float num2 = result.distAlongSpline;
		bool flag = true;
		float num3 = num;
		if (num2 < num)
		{
			flag = false;
			num = num2;
			num2 = num3;
		}
		global::TrainSignal trainSignal = null;
		float num4 = float.MaxValue;
		foreach (global::TrainSignal trainSignal2 in spline.signals)
		{
			if (!(trainSignal2 == this) && trainSignal2.IsValid() && trainSignal2.IsForward() == flag && trainSignal2.SplineDist >= num && trainSignal2.SplineDist <= num2)
			{
				float num5 = Mathf.Abs(trainSignal2.SplineDist - num3);
				if (result.totalDistMoved + num5 >= 5f && num5 < num4)
				{
					trainSignal = trainSignal2;
					num4 = num5;
				}
			}
		}
		if (trainSignal != null)
		{
			result.distAlongSpline = trainSignal.SplineDist;
			if (trainSignal != null)
			{
				this.nextSignal = trainSignal;
			}
		}
		float num6 = Mathf.Clamp(request.distAlongSpline, 0f, splineLength);
		float num7 = Mathf.Clamp(result.distAlongSpline, 0f, splineLength);
		if (num7 < num6)
		{
			global::TrainSignal.SplineSection item = new global::TrainSignal.SplineSection(spline, num7, num6);
			this.ourSplines.Add(item);
		}
		else if (num7 > num6)
		{
			global::TrainSignal.SplineSection item2 = new global::TrainSignal.SplineSection(spline, num6, num7);
			this.ourSplines.Add(item2);
		}
		return result;
	}

	// Token: 0x04003817 RID: 14359
	[SerializeField]
	private bool testFX;

	// Token: 0x04003818 RID: 14360
	[SerializeField]
	private global::VehicleLight redLight;

	// Token: 0x04003819 RID: 14361
	[SerializeField]
	private global::VehicleLight yellowLight;

	// Token: 0x0400381A RID: 14362
	[SerializeField]
	private global::VehicleLight greenLight;

	// Token: 0x0400381B RID: 14363
	private const global::BaseEntity.Flags Flag_Red = global::BaseEntity.Flags.Reserved1;

	// Token: 0x0400381C RID: 14364
	private const global::BaseEntity.Flags Flag_Yellow = global::BaseEntity.Flags.Reserved2;

	// Token: 0x0400381D RID: 14365
	private const global::BaseEntity.Flags Flag_Green = global::BaseEntity.Flags.Reserved3;

	// Token: 0x0400381E RID: 14366
	private global::TrainSignal.LightState lightState;

	// Token: 0x0400381F RID: 14367
	[NonSerialized]
	public global::TrainSignal nextSignal;

	// Token: 0x04003820 RID: 14368
	private global::TrainTrackSpline ourSpline;

	// Token: 0x04003821 RID: 14369
	private float ourSplineDist;

	// Token: 0x04003822 RID: 14370
	private readonly List<global::TrainSignal.SplineSection> ourSplines = new List<global::TrainSignal.SplineSection>();

	// Token: 0x04003823 RID: 14371
	private global::TrainSignal.LightState prevTargetLightState;

	// Token: 0x020008BB RID: 2235
	public enum LightState
	{
		// Token: 0x04003825 RID: 14373
		None,
		// Token: 0x04003826 RID: 14374
		Green,
		// Token: 0x04003827 RID: 14375
		Yellow,
		// Token: 0x04003828 RID: 14376
		Red
	}

	// Token: 0x020008BC RID: 2236
	private class SplineSection
	{
		// Token: 0x06004B9B RID: 19355 RVA: 0x001B93D8 File Offset: 0x001B75D8
		public SplineSection(global::TrainTrackSpline spline, float startDist, float endDist)
		{
			this.spline = spline;
			this.startDist = startDist;
			this.endDist = endDist;
		}

		// Token: 0x04003829 RID: 14377
		public readonly global::TrainTrackSpline spline;

		// Token: 0x0400382A RID: 14378
		public readonly float startDist;

		// Token: 0x0400382B RID: 14379
		public readonly float endDist;
	}
}
