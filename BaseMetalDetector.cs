using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020000E7 RID: 231
public class BaseMetalDetector : global::HeldEntity
{
	// Token: 0x0600137C RID: 4988 RVA: 0x0006BDEC File Offset: 0x00069FEC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseMetalDetector.OnRpcMessage", 0))
		{
			if (rpc == 2192859691U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RequestFlag ");
				}
				using (TimeWarning.New("RPC_RequestFlag", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2192859691U, "RPC_RequestFlag", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(2192859691U, "RPC_RequestFlag", this, player, false))
						{
							return true;
						}
						long position = msg.read.Position;
						if (!global::BaseEntity.RPC_Server.InputValidation.Test(msg.read.Read<Vector3>()))
						{
							return true;
						}
						msg.read.Position = position;
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage rpc2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RPC_RequestFlag(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_RequestFlag", true);
					}
				}
				return true;
			}
			if (rpc == 50929187U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_SetSweetspotScanning ");
				}
				using (TimeWarning.New("SV_SetSweetspotScanning", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(50929187U, "SV_SetSweetspotScanning", this, player, 6UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(50929187U, "SV_SetSweetspotScanning", this, player, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SV_SetSweetspotScanning(msg2);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SV_SetSweetspotScanning", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600137D RID: 4989 RVA: 0x0006C170 File Offset: 0x0006A370
	public override void OnHeldChanged()
	{
		base.OnHeldChanged();
		if (base.IsDeployed())
		{
			this.StartDetecting();
			return;
		}
		this.StopDetecting();
	}

	// Token: 0x0600137E RID: 4990 RVA: 0x0006C190 File Offset: 0x0006A390
	private void StartDetecting()
	{
		this.lastDetectPlayerPos = Vector3.zero;
		if (!base.IsInvoking(new Action(this.DetectLongRange)))
		{
			base.InvokeRepeating(new Action(this.DetectLongRange), 0f, global::BaseMetalDetector.DetectLongRangeTick);
			base.InvokeRepeating(new Action(this.SendNearestDistance), 0f, global::BaseMetalDetector.NearestDistanceTick);
		}
	}

	// Token: 0x0600137F RID: 4991 RVA: 0x0006C1F4 File Offset: 0x0006A3F4
	private void StopDetecting()
	{
		base.CancelInvoke(new Action(this.DetectLongRange));
		base.CancelInvoke(new Action(this.SendNearestDistance));
		this.ClearSources();
	}

	// Token: 0x06001380 RID: 4992 RVA: 0x0006C220 File Offset: 0x0006A420
	private void SendNearestDistance()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return;
		}
		float distanceToCenterOrNearestSubSource = this.GetDistanceToCenterOrNearestSubSource(this.nearestSource);
		base.ClientRPC(global::RpcTarget.Player("CL_UpdateNearest", ownerPlayer), distanceToCenterOrNearestSubSource, (this.nearestSource != null) ? this.nearestSource.GetRadius() : 1f);
	}

	// Token: 0x06001381 RID: 4993 RVA: 0x0006C278 File Offset: 0x0006A478
	private float GetDistanceToCenterOrNearestSubSource(global::IMetalDetectable source)
	{
		if (source == null)
		{
			return float.PositiveInfinity;
		}
		Vector3 detectionPoint = this.GetDetectionPoint();
		return Vector3.Distance(source.GetNearestPosition(detectionPoint), detectionPoint);
	}

	// Token: 0x06001382 RID: 4994 RVA: 0x0006C2A4 File Offset: 0x0006A4A4
	private void ProcessDetectedSources()
	{
		if (base.GetOwnerPlayer() == null)
		{
			this.nearestSource = null;
		}
		this.nearestSourceDistanceSqr = float.PositiveInfinity;
		global::IMetalDetectable metalDetectable = null;
		Vector3 detectionPoint = this.GetDetectionPoint();
		foreach (global::IMetalDetectable metalDetectable2 in this.inRangeValidSources)
		{
			if (metalDetectable2 != null)
			{
				foreach (Vector3 a in metalDetectable2.GetScanLocations())
				{
					float num = Vector3.SqrMagnitude(a - detectionPoint);
					if (num < this.nearestSourceDistanceSqr)
					{
						this.nearestSourceDistanceSqr = num;
						metalDetectable = metalDetectable2;
					}
				}
			}
		}
		this.nearestSource = metalDetectable;
	}

	// Token: 0x06001383 RID: 4995 RVA: 0x0006C380 File Offset: 0x0006A580
	private void DetectLongRange()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null || ownerPlayer.GetHeldEntity() != this)
		{
			this.StopDetecting();
			return;
		}
		if (Vector3.SqrMagnitude(ownerPlayer.transform.position - this.lastDetectPlayerPos) < global::BaseMetalDetector.DetectMinMovementDistance * global::BaseMetalDetector.DetectMinMovementDistance)
		{
			this.ProcessDetectedSources();
			return;
		}
		this.DetectSources(ownerPlayer);
		this.ProcessDetectedSources();
	}

	// Token: 0x06001384 RID: 4996 RVA: 0x0006C3F0 File Offset: 0x0006A5F0
	private void DetectSources(global::BasePlayer player)
	{
		this.lastDetectPlayerPos = player.transform.position;
		List<global::IMetalDetectable> list = Facepunch.Pool.Get<List<global::IMetalDetectable>>();
		if (!player.InSafeZone())
		{
			global::Vis.Entities<global::IMetalDetectable>(base.transform.position, this.LongRangeDetectionRange + 5f, list, 512, QueryTriggerInteraction.Ignore);
		}
		this.inRangeValidSources.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			global::IMetalDetectable metalDetectable = list[i];
			if (metalDetectable.IsValidSource(player))
			{
				this.inRangeValidSources.Add(metalDetectable);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::IMetalDetectable>(ref list);
	}

	// Token: 0x06001385 RID: 4997 RVA: 0x0006C480 File Offset: 0x0006A680
	private void ClearSources()
	{
		this.nearestSource = null;
		this.inRangeValidSources.Clear();
	}

	// Token: 0x06001386 RID: 4998 RVA: 0x0006C494 File Offset: 0x0006A694
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(Vector3)
	})]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	private void RPC_RequestFlag(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (player == null)
		{
			return;
		}
		if (player.InSafeZone())
		{
			return;
		}
		if (this.nearestSource == null)
		{
			return;
		}
		Vector3 vector = rpc.read.Vector3();
		Interface.CallHook("OnMetalDetectorFlagRequest", this, vector, player);
		Vector3 pos;
		if (this.nearestSource.VerifyScanPosition(player.transform.position, vector, out pos))
		{
			this.nearestSource.Detected(pos);
		}
	}

	// Token: 0x06001387 RID: 4999 RVA: 0x0006C50C File Offset: 0x0006A70C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(6UL)]
	public void SV_SetSweetspotScanning(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null || msg.player != base.GetOwnerPlayer())
		{
			return;
		}
		bool b = msg.read.Bit();
		base.SetFlag(global::BaseEntity.Flags.On, b, false, true);
	}

	// Token: 0x06001388 RID: 5000 RVA: 0x0006C554 File Offset: 0x0006A754
	public Vector3 GetDetectionPoint()
	{
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return base.transform.position;
		}
		Vector3 vector = ownerPlayer.transform.position + ownerPlayer.eyes.MovementForward() * 0.3f;
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Raycast(vector + Vector3.up * 0.5f, Vector3.down, out raycastHit, 1.5f, 8388608))
		{
			return raycastHit.point;
		}
		return vector;
	}

	// Token: 0x06001389 RID: 5001 RVA: 0x0006C5DC File Offset: 0x0006A7DC
	public float GetSweetSpotDistancePercent(float distance, float sourceSpawnRadius)
	{
		if (this.State != global::BaseMetalDetector.DetectState.SweetSpot)
		{
			return 0f;
		}
		if (distance > sourceSpawnRadius)
		{
			return 0f;
		}
		return Mathf.Clamp01(1f - distance / sourceSpawnRadius);
	}

	// Token: 0x04000614 RID: 1556
	public global::BaseMetalDetector.DetectState State;

	// Token: 0x04000615 RID: 1557
	public float LongRangeDetectionRange = 20f;

	// Token: 0x04000616 RID: 1558
	public float SweetSpotDetectionRange = 0.2f;

	// Token: 0x04000617 RID: 1559
	public global::SoundDefinition BeepSoundEffect;

	// Token: 0x04000618 RID: 1560
	[ServerVar]
	public static float NearestDistanceTick = 0.25f;

	// Token: 0x04000619 RID: 1561
	[ServerVar]
	public static float DetectLongRangeTick = 1f;

	// Token: 0x0400061A RID: 1562
	[ServerVar]
	public static float DetectMinMovementDistance = 1f;

	// Token: 0x0400061B RID: 1563
	private List<global::IMetalDetectable> inRangeValidSources = new List<global::IMetalDetectable>();

	// Token: 0x0400061C RID: 1564
	public global::IMetalDetectable nearestSource;

	// Token: 0x0400061D RID: 1565
	private float nearestSourceDistanceSqr;

	// Token: 0x0400061E RID: 1566
	private Vector3 lastDetectPlayerPos;

	// Token: 0x020000E8 RID: 232
	public enum DetectState
	{
		// Token: 0x04000620 RID: 1568
		LongRange,
		// Token: 0x04000621 RID: 1569
		SweetSpot
	}
}
