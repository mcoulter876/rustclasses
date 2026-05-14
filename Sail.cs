using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200029E RID: 670
public class Sail : global::DecayEntity, IBoatBuildingPiece, global::IBoatPropulsion
{
	// Token: 0x06002BE0 RID: 11232 RVA: 0x00116AD4 File Offset: 0x00114CD4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("Sail.OnRpcMessage", 0))
		{
			if (rpc == 842631481U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - LowerSail ");
				}
				using (TimeWarning.New("LowerSail", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(842631481U, "LowerSail", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(842631481U, "LowerSail", this, player, 3f))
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
							this.LowerSail(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in LowerSail", true);
					}
				}
				return true;
			}
			if (rpc == 1744516204U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RaiseSail ");
				}
				using (TimeWarning.New("RaiseSail", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1744516204U, "RaiseSail", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(1744516204U, "RaiseSail", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RaiseSail(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RaiseSail", true);
					}
				}
				return true;
			}
			if (rpc == 2730316685U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RotateSail ");
				}
				using (TimeWarning.New("RotateSail", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2730316685U, "RotateSail", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2730316685U, "RotateSail", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.RotateSail(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RotateSail", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000308 RID: 776
	// (get) Token: 0x06002BE1 RID: 11233 RVA: 0x00116FAC File Offset: 0x001151AC
	public bool Lowering
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved12);
		}
	}

	// Token: 0x17000309 RID: 777
	// (get) Token: 0x06002BE2 RID: 11234 RVA: 0x00116FBC File Offset: 0x001151BC
	public bool Raising
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved13);
		}
	}

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x06002BE3 RID: 11235 RVA: 0x00116FCC File Offset: 0x001151CC
	public bool Lowered
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved3);
		}
	}

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06002BE4 RID: 11236 RVA: 0x00116FDC File Offset: 0x001151DC
	public bool Blowing
	{
		get
		{
			return (this.Lowered || this.Lowering || this.Raising) && !this.WindBlocked;
		}
	}

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x06002BE5 RID: 11237 RVA: 0x00117004 File Offset: 0x00115204
	public bool WindBlocked
	{
		get
		{
			return base.HasFlag(global::BaseEntity.Flags.Reserved14);
		}
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x06002BE6 RID: 11238 RVA: 0x00117014 File Offset: 0x00115214
	public Vector3 ThrustPosition
	{
		get
		{
			return base.transform.position + base.transform.up * 1f;
		}
	}

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x06002BE7 RID: 11239 RVA: 0x0011703C File Offset: 0x0011523C
	public Vector3 Direction
	{
		get
		{
			return base.transform.forward;
		}
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x06002BE8 RID: 11240 RVA: 0x0011704C File Offset: 0x0011524C
	float global::IBoatPropulsion.MaxThrust
	{
		get
		{
			return this.MaxThrust;
		}
	}

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06002BE9 RID: 11241 RVA: 0x00117054 File Offset: 0x00115254
	public float CurrentThrust
	{
		get
		{
			if (!this.Blowing)
			{
				return 0f;
			}
			if (this.Lowering)
			{
				return (this.LowerDuration - this.timeUntilLoweredRaised) / this.LowerDuration * this.MaxThrust;
			}
			if (this.Raising)
			{
				return this.timeUntilLoweredRaised / this.RaiseDuration * this.MaxThrust;
			}
			return this.MaxThrust;
		}
	}

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06002BEA RID: 11242 RVA: 0x001170C0 File Offset: 0x001152C0
	public float ThrustRatio
	{
		get
		{
			return this.CurrentThrust / this.MaxThrust;
		}
	}

	// Token: 0x06002BEB RID: 11243 RVA: 0x001170D0 File Offset: 0x001152D0
	public override void ServerInit()
	{
		base.ServerInit();
		this.ResetFlags();
		this.CacheIsWindBlocked();
	}

	// Token: 0x06002BEC RID: 11244 RVA: 0x001170E4 File Offset: 0x001152E4
	private void ResetFlags()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved13, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x06002BED RID: 11245 RVA: 0x00117138 File Offset: 0x00115338
	public override void Hurt(global::HitInfo info)
	{
		global::PlayerBoat parentPlayerBoat = global::PlayerBoat.GetParentPlayerBoat(this, false);
		if (parentPlayerBoat != null)
		{
			parentPlayerBoat.OnBoatDeployableHurt(this, info);
			return;
		}
		base.Hurt(info);
	}

	// Token: 0x06002BEE RID: 11246 RVA: 0x00117168 File Offset: 0x00115368
	public override void InitShared()
	{
		base.InitShared();
		base.CancelInvoke(new Action(this.CacheIsWindBlocked));
		base.InvokeRandomized(new Action(this.CacheIsWindBlocked), 0f, 5f, 2f);
	}

	// Token: 0x06002BEF RID: 11247 RVA: 0x001171A4 File Offset: 0x001153A4
	private void CacheIsWindBlocked()
	{
		if (!this.Lowered)
		{
			return;
		}
		if (!this.IsOutside())
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved14, true, false, true);
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved14, global::Sail.IsLocationWindBlocked(this.WindBlockedCheckPoints, base.transform.position, base.transform.rotation, this.WindBlockedCheckRadius, this.WindBlockedCheckDistance, this, true), false, true);
	}

	// Token: 0x06002BF0 RID: 11248 RVA: 0x00117210 File Offset: 0x00115410
	public static bool IsLocationWindBlocked(List<Transform> checkPoints, Vector3 worldPosition, Quaternion worldRotation, float radius, float distance, global::BaseEntity toIgnore, bool ignoreClient = true)
	{
		int layerMask = 136323328;
		List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
		Matrix4x4 matrix4x = Matrix4x4.TRS(worldPosition, worldRotation, Vector3.one);
		foreach (Transform transform in checkPoints)
		{
			list.Clear();
			global::GamePhysics.TraceAllUnordered(new Ray(matrix4x.MultiplyPoint3x4(transform.localPosition), worldRotation * transform.localRotation * Vector3.forward), radius, list, distance, layerMask, QueryTriggerInteraction.UseGlobal, toIgnore);
			for (int i = 0; i < list.Count; i++)
			{
				global::BaseEntity entity = list[i].GetEntity();
				if (!entity || !entity.isClient || !ignoreClient)
				{
					Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
					return true;
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
		return false;
	}

	// Token: 0x06002BF1 RID: 11249 RVA: 0x00117308 File Offset: 0x00115508
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer && info.fromDisk)
		{
			this.Raise(null, true);
		}
		this.ToggleColliders();
	}

	// Token: 0x06002BF2 RID: 11250 RVA: 0x00117330 File Offset: 0x00115530
	private void ToggleColliders()
	{
		this.RaisedCollider.SetActive(!this.Lowered);
		this.LoweredCollider.SetActive(this.Lowered);
	}

	// Token: 0x06002BF3 RID: 11251 RVA: 0x00117358 File Offset: 0x00115558
	public bool CanBeRaised(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanRaiseSail", this, player);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return (!(player != null) || global::PlayerBoat.IsPlayerAuthedOnChildEntity(this, player, true)) && global::PlayerBoat.IsChildOfInteractablePlayerBoat(this) && !base.IsBusy() && this.Lowered;
	}

	// Token: 0x06002BF4 RID: 11252 RVA: 0x001173B8 File Offset: 0x001155B8
	public bool CanBeLowered(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanLowerSail", this, player);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return (!(player != null) || global::PlayerBoat.IsPlayerAuthedOnChildEntity(this, player, true)) && global::PlayerBoat.IsChildOfInteractablePlayerBoat(this) && !base.IsBusy() && !this.Lowered;
	}

	// Token: 0x06002BF5 RID: 11253 RVA: 0x00117418 File Offset: 0x00115618
	public bool CanRotate(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanRotateSail", this, player);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (base.IsBusy())
		{
			return false;
		}
		if (this.Lowered || this.Lowering)
		{
			return false;
		}
		if (!global::PlayerBoat.IsPlayerAuthedOnChildEntity(this, player, true))
		{
			return false;
		}
		global::DeployVolume[] volumes = global::PrefabAttribute.server.FindAll<global::DeployVolume>(this.prefabID);
		return global::DeployVolume.Check(base.transform.position, base.transform.rotation * Quaternion.AngleAxis(180f, Vector3.up), volumes, ~(1 << base.gameObject.layer));
	}

	// Token: 0x06002BF6 RID: 11254 RVA: 0x001174BC File Offset: 0x001156BC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	public void LowerSail(global::BaseEntity.RPCMessage msg)
	{
		this.Lower(msg.player);
	}

	// Token: 0x06002BF7 RID: 11255 RVA: 0x001174CC File Offset: 0x001156CC
	public void Lower(global::BasePlayer player)
	{
		if (!this.CanBeLowered(player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved12, true, false, true);
		this.WaitForLower();
	}

	// Token: 0x06002BF8 RID: 11256 RVA: 0x001174FC File Offset: 0x001156FC
	private void WaitForLower()
	{
		base.CancelInvoke(new Action(this.OnFullyLowered));
		this.timeUntilLoweredRaised = this.LowerDuration;
		base.Invoke(new Action(this.OnFullyLowered), this.LowerDuration);
	}

	// Token: 0x06002BF9 RID: 11257 RVA: 0x0011753C File Offset: 0x0011573C
	private void OnFullyLowered()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved13, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
		this.OnRaisedOrLowered();
	}

	// Token: 0x06002BFA RID: 11258 RVA: 0x0011757C File Offset: 0x0011577C
	private void OnRaisedOrLowered()
	{
		this.CacheIsWindBlocked();
		this.ToggleColliders();
	}

	// Token: 0x06002BFB RID: 11259 RVA: 0x0011758C File Offset: 0x0011578C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	public void RaiseSail(global::BaseEntity.RPCMessage msg)
	{
		this.Raise(msg.player, false);
	}

	// Token: 0x06002BFC RID: 11260 RVA: 0x0011759C File Offset: 0x0011579C
	public void Raise(global::BasePlayer player, bool instant = false)
	{
		if (instant)
		{
			this.OnFullyRaised();
			return;
		}
		if (!this.CanBeRaised(player))
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved13, true, false, true);
		this.WaitForRaise();
	}

	// Token: 0x06002BFD RID: 11261 RVA: 0x001175D4 File Offset: 0x001157D4
	private void WaitForRaise()
	{
		base.CancelInvoke(new Action(this.OnFullyRaised));
		this.timeUntilLoweredRaised = this.RaiseDuration;
		base.Invoke(new Action(this.OnFullyRaised), this.RaiseDuration);
	}

	// Token: 0x06002BFE RID: 11262 RVA: 0x00117614 File Offset: 0x00115814
	private void OnFullyRaised()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved13, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved12, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		this.OnRaisedOrLowered();
	}

	// Token: 0x06002BFF RID: 11263 RVA: 0x00117654 File Offset: 0x00115854
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	public void RotateSail(global::BaseEntity.RPCMessage msg)
	{
		this.RotateSail(msg.player);
	}

	// Token: 0x06002C00 RID: 11264 RVA: 0x00117664 File Offset: 0x00115864
	private void RotateSail(global::BasePlayer player)
	{
		if (!this.CanRotate(player))
		{
			return;
		}
		base.transform.localRotation *= Quaternion.AngleAxis(180f, Vector3.up);
		this.CacheIsWindBlocked();
		base.SendNetworkUpdateImmediate();
		if (this.sailRotateEffect.isValid)
		{
			global::Effect.server.Run(this.sailRotateEffect.resourcePath, this, 0U, default(Vector3), default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
		}
	}

	// Token: 0x06002C01 RID: 11265 RVA: 0x001176E4 File Offset: 0x001158E4
	void IBoatBuildingPiece.OnAddedToBoat(global::PlayerBoat boat)
	{
		this.Raise(null, false);
	}

	// Token: 0x06002C02 RID: 11266 RVA: 0x001176F0 File Offset: 0x001158F0
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (old.HasFlag(global::BaseEntity.Flags.Reserved3) != next.HasFlag(global::BaseEntity.Flags.Reserved3))
		{
			this.ToggleColliders();
		}
	}

	// Token: 0x06002C03 RID: 11267 RVA: 0x0011772C File Offset: 0x0011592C
	protected override bool ShouldDisplayPickupOption(global::BasePlayer player)
	{
		return base.ShouldDisplayPickupOption(player) && !global::PlayerBoat.IsChildOfFinishedPlayerBoat(this);
	}

	// Token: 0x04001853 RID: 6227
	[Header("Sail")]
	public float MaxThrust = 1000f;

	// Token: 0x04001854 RID: 6228
	public float RaiseDuration = 1.5f;

	// Token: 0x04001855 RID: 6229
	public float LowerDuration = 1.5f;

	// Token: 0x04001856 RID: 6230
	public GameObject LoweredCollider;

	// Token: 0x04001857 RID: 6231
	public GameObject RaisedCollider;

	// Token: 0x04001858 RID: 6232
	public List<Transform> WindBlockedCheckPoints;

	// Token: 0x04001859 RID: 6233
	public float WindBlockedCheckRadius = 0.5f;

	// Token: 0x0400185A RID: 6234
	public float WindBlockedCheckDistance = 1.5f;

	// Token: 0x0400185B RID: 6235
	[Header("Visuals")]
	public Transform SailVisualRoot;

	// Token: 0x0400185C RID: 6236
	public Animator Animator;

	// Token: 0x0400185D RID: 6237
	public global::GameObjectRef sailRotateEffect;

	// Token: 0x0400185E RID: 6238
	public const global::BaseEntity.Flags Flag_Lowered = global::BaseEntity.Flags.Reserved3;

	// Token: 0x0400185F RID: 6239
	public const global::BaseEntity.Flags Flag_Lowering = global::BaseEntity.Flags.Reserved12;

	// Token: 0x04001860 RID: 6240
	public const global::BaseEntity.Flags Flag_Raising = global::BaseEntity.Flags.Reserved13;

	// Token: 0x04001861 RID: 6241
	public const global::BaseEntity.Flags Flag_WindBlocked = global::BaseEntity.Flags.Reserved14;

	// Token: 0x04001862 RID: 6242
	private TimeUntil timeUntilLoweredRaised;
}
