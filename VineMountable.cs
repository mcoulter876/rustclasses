using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using Spatial;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200030A RID: 778
public class VineMountable : global::BaseMountable
{
	// Token: 0x060031FD RID: 12797 RVA: 0x0013FC00 File Offset: 0x0013DE00
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("VineMountable.OnRpcMessage", 0))
		{
			if (rpc == 2800581258U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_Descend ");
				}
				using (TimeWarning.New("SV_Descend", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2800581258U, "SV_Descend", this, player, 3f))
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
							this.SV_Descend(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SV_Descend", true);
					}
				}
				return true;
			}
			if (rpc == 2867502127U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_Swing ");
				}
				using (TimeWarning.New("SV_Swing", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(2867502127U, "SV_Swing", this, player, 3f))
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
							this.SV_Swing(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SV_Swing", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700038D RID: 909
	// (get) Token: 0x060031FE RID: 12798 RVA: 0x0013FF1C File Offset: 0x0013E11C
	public int DestinationCount
	{
		get
		{
			return this.destinations.Count;
		}
	}

	// Token: 0x1700038E RID: 910
	// (get) Token: 0x060031FF RID: 12799 RVA: 0x0013FF2C File Offset: 0x0013E12C
	// (set) Token: 0x06003200 RID: 12800 RVA: 0x0013FF34 File Offset: 0x0013E134
	public static Grid<global::VineMountable> pointGrid { get; private set; } = new Grid<global::VineMountable>(32, 8096f);

	// Token: 0x06003201 RID: 12801 RVA: 0x0013FF3C File Offset: 0x0013E13C
	public static void NotifyVinesLaunchSiteRemoved(global::VineLaunchPoint point)
	{
		using (PooledList<global::VineMountable> pooledList = Facepunch.Pool.Get<PooledList<global::VineMountable>>())
		{
			Vector3 position = point.transform.position;
			global::VineMountable.pointGrid.Query(position.x, position.z, 100f, pooledList);
			foreach (global::VineMountable vineMountable in pooledList)
			{
				if (vineMountable.origin.Get(true) == point)
				{
					vineMountable.Kill(global::BaseNetworkable.DestroyMode.None);
				}
				else
				{
					for (int i = 0; i < vineMountable.destinations.Count; i++)
					{
						if (vineMountable.destinations[i].Get(true) == point)
						{
							vineMountable.destinations.RemoveAt(i);
							if (vineMountable.HasFlag(global::BaseEntity.Flags.Reserved1) && vineMountable.destinations.Count > 0)
							{
								vineMountable.Swing(null, false, null);
							}
							i--;
						}
					}
					if (vineMountable.destinations.Count == 0)
					{
						vineMountable.Kill(global::BaseNetworkable.DestroyMode.None);
					}
					else
					{
						vineMountable.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
					}
				}
			}
		}
	}

	// Token: 0x06003202 RID: 12802 RVA: 0x00140094 File Offset: 0x0013E294
	public override void ServerInit()
	{
		base.ServerInit();
		global::VineMountable.pointGrid.Add(this, base.transform.position.x, base.transform.position.z);
	}

	// Token: 0x06003203 RID: 12803 RVA: 0x001400C8 File Offset: 0x0013E2C8
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::VineLaunchPoint vineLaunchPoint = this.origin.Get(true);
		if (vineLaunchPoint != null)
		{
			vineLaunchPoint.OnVineKilled();
		}
		global::VineMountable.pointGrid.Remove(this);
	}

	// Token: 0x06003204 RID: 12804 RVA: 0x00140104 File Offset: 0x0013E304
	public override void PlayerServerInput(global::InputState inputState, global::BasePlayer player)
	{
		base.PlayerServerInput(inputState, player);
		this.chainTarget = null;
		if (global::VineMountable.allowChaining && !this.isDescending && this.currentTime > 0.5f && this.activeDestinationPoint != null && inputState.IsDown(global::BUTTON.USE))
		{
			using (PooledList<global::VineMountable> pooledList = Facepunch.Pool.Get<PooledList<global::VineMountable>>())
			{
				Vector3 position = this.activeDestinationPoint.transform.position;
				global::VineMountable.pointGrid.Query(position.x, position.z, 5f, pooledList);
				foreach (global::VineMountable vineMountable in pooledList)
				{
					float num;
					if (vineMountable.isServer && vineMountable != this && vineMountable.Distance(position) < 5f && vineMountable.GetTargetDestination(base.transform.position, base.transform.forward, out num) != null && num < 90f)
					{
						this.chainTarget = vineMountable;
						break;
					}
				}
			}
		}
	}

	// Token: 0x06003205 RID: 12805 RVA: 0x00140240 File Offset: 0x0013E440
	public bool AttackedByPlayer(global::BasePlayer bp)
	{
		if (!ConVar.Server.allowVineSwinging)
		{
			return false;
		}
		float num = 2f;
		if (bp != null)
		{
			if (bp.Distance(this) < 2f)
			{
				return false;
			}
			if (!base.HasFlag(global::BaseEntity.Flags.Reserved1))
			{
				foreach (global::VineMountable.VinePoint vinePoint in this.destinations)
				{
					global::VineLaunchPoint vineLaunchPoint = vinePoint.Get(true);
					if (vineLaunchPoint != null && bp.Distance(vineLaunchPoint.transform.position) < num)
					{
						this.Swing(null, false, vineLaunchPoint);
						return true;
					}
				}
				return false;
			}
			global::VineLaunchPoint vineLaunchPoint2 = this.origin.Get(base.isServer);
			if (vineLaunchPoint2 != null && bp.Distance(vineLaunchPoint2.transform.position) < num)
			{
				this.Swing(null, false, null);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06003206 RID: 12806 RVA: 0x00140340 File Offset: 0x0013E540
	private void ProcessMovement()
	{
		this.lastPosition = base.transform.position;
		global::VineLaunchPoint vineLaunchPoint = this.activeDestinationPoint;
		global::VineLaunchPoint vineLaunchPoint2 = this.activeOriginPoint;
		if (base.HasFlag(global::BaseEntity.Flags.Reserved3))
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved3, false, false, true);
		}
		this.currentTime = Mathf.MoveTowards(this.currentTime, 1f, this.moveSpeed * UnityEngine.Time.deltaTime);
		float time = Mathf.SmoothStep(0f, 1f, this.currentTime);
		if (this.isDescending && vineLaunchPoint2 != null)
		{
			RaycastHit hit;
			if (global::GamePhysics.Trace(new Ray(base.transform.position, -Vector3.up), 0.2f, out hit, 50f, 1218519297, QueryTriggerInteraction.UseGlobal, this) && hit.distance < 1.5f && !(hit.GetEntity() is global::VineMountable))
			{
				if (Vector3.Distance(base.transform.position, vineLaunchPoint2.transform.position) < 2f)
				{
					base.transform.position = vineLaunchPoint2.transform.position;
				}
				this.isDescending = false;
				base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, false);
				base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, false);
				this.OnArrived(null);
				if (!base.HasFlag(global::BaseEntity.Flags.Reserved3))
				{
					base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
				}
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				base.transform.position = vineLaunchPoint2.transform.position;
				return;
			}
			base.transform.Translate(-Vector3.up * this.descendSpeed * UnityEngine.Time.deltaTime);
			return;
		}
		else
		{
			if (vineLaunchPoint == null || vineLaunchPoint2 == null)
			{
				this.DismountAllPlayers();
				global::VineLaunchPoint vineLaunchPoint3 = this.origin.Get(true);
				if (vineLaunchPoint3 != null)
				{
					this.OnArrived(vineLaunchPoint3);
				}
				return;
			}
			if (this.lastValidLocationTime > 0.1f)
			{
				this.lastValidLocation = base.transform.position;
				this.lastValidLocationTime = 0f;
			}
			Vector3 swingPointAtTime = vineLaunchPoint2.GetSwingPointAtTime(time, vineLaunchPoint);
			Vector3 position = base.transform.position;
			Vector3 normalized = (swingPointAtTime - position).normalized;
			using (PooledList<RaycastHit> pooledList = Facepunch.Pool.Get<PooledList<RaycastHit>>())
			{
				float num = this.ThisCollider.height * 0.5f;
				Vector3 position2 = swingPointAtTime.WithY(swingPointAtTime.y - num);
				Vector3 position3 = swingPointAtTime.WithY(swingPointAtTime.y + num);
				global::GamePhysics.CapsuleSweep(position2, position3, this.ThisCollider.radius, normalized, Vector3.Distance(base.transform.position, swingPointAtTime) * 2f, pooledList, 2097152, QueryTriggerInteraction.Ignore);
				if (pooledList.Count > 0)
				{
					if (Vector3.Distance(this.lastValidLocation, vineLaunchPoint2.transform.position) < 2f)
					{
						this.lastValidLocation = vineLaunchPoint2.transform.position;
					}
					base.transform.position = this.lastValidLocation;
					this.DismountAllPlayers();
				}
				else
				{
					base.transform.position = swingPointAtTime;
					Vector3 vector = swingPointAtTime - this.lastPosition;
					Quaternion rhs;
					if (vector.normalized.sqrMagnitude > Mathf.Epsilon)
					{
						rhs = Quaternion.LookRotation(vector.normalized, Vector3.up);
					}
					else
					{
						rhs = base.transform.rotation;
					}
					float value = Mathf.Abs((base.transform.position.y - this.lastPosition.y) / UnityEngine.Time.deltaTime);
					float num2 = Mathf.Clamp01(Mathf.InverseLerp(0f, 6f, value));
					Vector3 eulerAngles = base.transform.rotation.eulerAngles;
					float y = Mathf.Clamp(rhs.eulerAngles.y, -num2, num2);
					Quaternion lhs = Quaternion.Euler(eulerAngles.x, y, eulerAngles.z);
					Quaternion rotation = Quaternion.Slerp(base.transform.rotation, lhs * rhs, UnityEngine.Time.deltaTime * this.rotationSpeed);
					base.transform.rotation = rotation;
					if (this.currentTime >= 1f)
					{
						base.transform.position = vineLaunchPoint2.GetSwingPointAtTime(1f, vineLaunchPoint);
						this.OnArrived(vineLaunchPoint);
						if (!base.HasFlag(global::BaseEntity.Flags.Reserved3))
						{
							base.SetFlag(global::BaseEntity.Flags.Reserved3, true, false, true);
						}
						base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
					}
				}
			}
			return;
		}
	}

	// Token: 0x06003207 RID: 12807 RVA: 0x001407D8 File Offset: 0x0013E9D8
	public void Initialise(global::VineLaunchPoint originPoint, List<global::VineLaunchPoint> destinationPoints, Vector3 anchor)
	{
		this.origin.Set(originPoint);
		this.currentLocation.Set(originPoint);
		this.destinations.Clear();
		foreach (global::VineLaunchPoint launchPoint in destinationPoints)
		{
			global::VineMountable.VinePoint item = default(global::VineMountable.VinePoint);
			item.Set(launchPoint);
			this.destinations.Add(item);
		}
		this.WorldSpaceAnchorPoint = anchor;
		Vector3 normalized = (destinationPoints[0].transform.position - base.transform.position).normalized;
		base.transform.rotation = Quaternion.LookRotation(normalized, Vector3.up);
		base.transform.localEulerAngles = base.transform.localEulerAngles.WithX(0f);
	}

	// Token: 0x06003208 RID: 12808 RVA: 0x001408C8 File Offset: 0x0013EAC8
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.vineMountable = Facepunch.Pool.Get<ProtoBuf.VineMountable>();
		info.msg.vineMountable.anchorPoint = this.WorldSpaceAnchorPoint;
		info.msg.vineMountable.originPoint = this.origin.Save();
		info.msg.vineMountable.currentLocation = this.currentLocation.Save();
		info.msg.vineMountable.destinations = Facepunch.Pool.Get<List<VineDestination>>();
		foreach (global::VineMountable.VinePoint vinePoint in this.destinations)
		{
			info.msg.vineMountable.destinations.Add(vinePoint.Save());
		}
	}

	// Token: 0x06003209 RID: 12809 RVA: 0x001409A8 File Offset: 0x0013EBA8
	public override float AntiHackVelocity()
	{
		if (this.activeOriginPoint.IsUnityNull<global::VineLaunchPoint>() || this.activeDestinationPoint.IsUnityNull<global::VineLaunchPoint>())
		{
			return 1f;
		}
		float num = Vector3.Distance(this.activeOriginPoint.transform.position, this.activeDestinationPoint.transform.position);
		float num2 = (this.moveSpeed > 0f) ? (1f / this.moveSpeed) : 1f;
		return Mathf.Clamp(num / num2, 1f, 50f);
	}

	// Token: 0x0600320A RID: 12810 RVA: 0x00140A2C File Offset: 0x0013EC2C
	private float GetMaxVineDistance(Vector3 origin)
	{
		float num = 0f;
		foreach (global::VineMountable.VinePoint vinePoint in this.destinations)
		{
			global::VineLaunchPoint vineLaunchPoint = vinePoint.Get(base.isServer);
			if (vineLaunchPoint != null)
			{
				num = Mathf.Max(Vector3.Distance(vineLaunchPoint.transform.position, origin), num);
			}
		}
		if (num == 0f)
		{
			Debug.Log(" there are " + this.destinations.Count.ToString() + " destinations");
			foreach (global::VineMountable.VinePoint vinePoint2 in this.destinations)
			{
				global::VineLaunchPoint vineLaunchPoint2 = vinePoint2.Get(false);
				if (vineLaunchPoint2 != null)
				{
					float num2 = Vector3.Distance(vineLaunchPoint2.transform.position, origin);
					string str = "Detected broken distance between ";
					string str2 = vineLaunchPoint2.transform.position.ToString();
					string str3 = " and origin ";
					Vector3 vector = origin;
					Debug.LogWarning(str + str2 + str3 + vector.ToString());
					Debug.LogWarning("home " + base.transform.position.ToString());
					Debug.LogWarning("dist is  " + num2.ToString());
				}
			}
			return 5f;
		}
		return num;
	}

	// Token: 0x0600320B RID: 12811 RVA: 0x00140BD4 File Offset: 0x0013EDD4
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		global::VineLaunchPoint vineLaunchPoint = this.origin.Get(base.isServer);
		if (vineLaunchPoint != null)
		{
			base.transform.position = vineLaunchPoint.transform.position;
			base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
		}
	}

	// Token: 0x0600320C RID: 12812 RVA: 0x00140C28 File Offset: 0x0013EE28
	private void Descend(global::BasePlayer forPlayer)
	{
		if (forPlayer == null)
		{
			return;
		}
		if (forPlayer.isMounted)
		{
			return;
		}
		this.StartReplicatingPos();
		this.isDescending = true;
		this.activeOriginPoint = this.origin.Get(true);
		base.transform.forward = forPlayer.eyes.BodyForward().WithY(0f);
		this.currentTime = 0f;
		base.MountPlayer(forPlayer);
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, true, false, true);
	}

	// Token: 0x0600320D RID: 12813 RVA: 0x00140CB4 File Offset: 0x0013EEB4
	private void Swing(global::BasePlayer forPlayer, bool shouldMount, global::VineLaunchPoint overridePoint = null)
	{
		Vector3 forward = (forPlayer != null) ? forPlayer.eyes.BodyForward() : Vector3.forward;
		Vector3 playerPos = (forPlayer != null) ? forPlayer.transform.position : base.transform.position;
		global::VineLaunchPoint vineLaunchPoint;
		if (!base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			if (overridePoint != null)
			{
				vineLaunchPoint = overridePoint;
			}
			else
			{
				float num;
				vineLaunchPoint = this.GetTargetDestination(playerPos, forward, out num);
			}
		}
		else
		{
			vineLaunchPoint = this.origin.Get(base.isServer);
		}
		if (vineLaunchPoint == null)
		{
			Debug.Log("Could not find valid vine launch destination, should not happen");
			return;
		}
		Vector3 normalized = (vineLaunchPoint.transform.position - base.transform.position).normalized;
		base.transform.rotation = Quaternion.LookRotation(normalized, Vector3.up);
		this.activeOriginPoint = this.currentLocation.Get(base.isServer);
		this.activeDestinationPoint = vineLaunchPoint;
		if (forPlayer != null)
		{
			this.lastPosition = forPlayer.transform.position;
			if (shouldMount)
			{
				base.MountPlayer(forPlayer);
			}
		}
		this.lastValidLocation = base.transform.position;
		this.lastValidLocationTime = 0f;
		this.currentTime = 0f;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, !base.HasFlag(global::BaseEntity.Flags.Reserved1), false, true);
		this.currentLocation.Set(vineLaunchPoint);
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, false, false, true);
		this.StartReplicatingPos();
	}

	// Token: 0x0600320E RID: 12814 RVA: 0x00140E3C File Offset: 0x0013F03C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void SV_Swing(global::BaseEntity.RPCMessage msg)
	{
		if (base.IsMounted())
		{
			return;
		}
		if (!ConVar.Server.allowVineSwinging)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		bool flag = msg.read.Bool();
		if (flag && player != null && player.isMounted)
		{
			return;
		}
		this.Swing(player, flag, null);
	}

	// Token: 0x0600320F RID: 12815 RVA: 0x00140E8C File Offset: 0x0013F08C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	private void SV_Descend(global::BaseEntity.RPCMessage msg)
	{
		if (base.IsMounted())
		{
			return;
		}
		if (!ConVar.Server.allowVineSwinging)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		this.Descend(player);
	}

	// Token: 0x06003210 RID: 12816 RVA: 0x00140EB8 File Offset: 0x0013F0B8
	private void OnArrived(global::VineLaunchPoint point)
	{
		base.transform.forward = -base.transform.forward;
		base.transform.localEulerAngles = base.transform.localEulerAngles.WithX(0f);
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		Vector3 position;
		if (point != null && point.FindVacantArrivalPoint(this, out position))
		{
			base.transform.position = position;
		}
		this.DeferredStopReplicatingPos();
		global::BasePlayer mounted = this.GetMounted();
		this.DismountAllPlayers();
		if (this.chainTarget != null)
		{
			this.chainTarget.Swing(mounted, true, null);
		}
	}

	// Token: 0x06003211 RID: 12817 RVA: 0x00140F5C File Offset: 0x0013F15C
	private void StartReplicatingPos()
	{
		this.wantsToSyncPos = true;
		if (this.stopReplicatingPosCallback == null)
		{
			this.stopReplicatingPosCallback = new Action(this.StopReplcatingPos);
			base.ToggleNetworkPositionTick(true);
			return;
		}
		if (!base.IsInvoking(this.stopReplicatingPosCallback))
		{
			base.ToggleNetworkPositionTick(true);
		}
	}

	// Token: 0x06003212 RID: 12818 RVA: 0x00140F9C File Offset: 0x0013F19C
	private void StopReplcatingPos()
	{
		if (!this.wantsToSyncPos)
		{
			base.ToggleNetworkPositionTick(false);
		}
	}

	// Token: 0x06003213 RID: 12819 RVA: 0x00140FB0 File Offset: 0x0013F1B0
	private void DeferredStopReplicatingPos()
	{
		this.wantsToSyncPos = false;
		base.Invoke(this.stopReplicatingPosCallback, 0.5f);
	}

	// Token: 0x06003214 RID: 12820 RVA: 0x00140FCC File Offset: 0x0013F1CC
	public void Highlight(global::BasePlayer forPlayer)
	{
		Vector3 position = this.origin.Get(base.isServer).transform.position;
		foreach (global::VineMountable.VinePoint vinePoint in this.destinations)
		{
			Vector3 position2 = vinePoint.Get(base.isServer).transform.position;
			forPlayer.SendConsoleCommand("ddraw.arrow", new object[]
			{
				"60",
				Color.red,
				position,
				position2,
				25,
				0,
				0
			});
		}
	}

	// Token: 0x06003215 RID: 12821 RVA: 0x001410A0 File Offset: 0x0013F2A0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.vineMountable != null)
		{
			this.WorldSpaceAnchorPoint = info.msg.vineMountable.anchorPoint;
			this.origin.Load(info.msg.vineMountable.originPoint);
			this.currentLocation.Load(info.msg.vineMountable.currentLocation);
			this.destinations.Clear();
			foreach (VineDestination destination in info.msg.vineMountable.destinations)
			{
				global::VineMountable.VinePoint item = default(global::VineMountable.VinePoint);
				item.Load(destination);
				this.destinations.Add(item);
			}
		}
	}

	// Token: 0x06003216 RID: 12822 RVA: 0x00141180 File Offset: 0x0013F380
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer)
		{
			if (this.processMovementAction == null)
			{
				this.processMovementAction = new Action(this.ProcessMovement);
			}
			bool flag = base.IsOn();
			bool flag2 = base.IsInvoking(this.processMovementAction);
			if (flag != flag2)
			{
				if (flag)
				{
					base.InvokeRepeating(this.processMovementAction, 0f, 0f);
					return;
				}
				base.CancelInvoke(this.processMovementAction);
			}
		}
	}

	// Token: 0x06003217 RID: 12823 RVA: 0x001411F8 File Offset: 0x0013F3F8
	private global::VineLaunchPoint GetTargetDestination(Vector3 playerPos, Vector3 forward, out float foundAngle)
	{
		float num = float.MaxValue;
		global::VineLaunchPoint result = null;
		forward.y = 0f;
		foreach (global::VineMountable.VinePoint vinePoint in this.destinations)
		{
			global::VineLaunchPoint vineLaunchPoint = vinePoint.Get(base.isServer);
			if (vineLaunchPoint != null)
			{
				float num2 = Vector3.Angle(forward, (vineLaunchPoint.transform.position - playerPos).normalized.WithY(0f));
				if (num2 < num)
				{
					result = vineLaunchPoint;
					num = num2;
				}
			}
		}
		foundAngle = num;
		return result;
	}

	// Token: 0x04001D0F RID: 7439
	public float moveSpeed;

	// Token: 0x04001D10 RID: 7440
	[Header("Rotation Settings")]
	public float rotationSpeed = 0.5f;

	// Token: 0x04001D11 RID: 7441
	public float descendSpeed = 5f;

	// Token: 0x04001D12 RID: 7442
	public Vector3 WorldSpaceAnchorPoint;

	// Token: 0x04001D13 RID: 7443
	private List<global::VineMountable.VinePoint> destinations = new List<global::VineMountable.VinePoint>();

	// Token: 0x04001D14 RID: 7444
	private global::VineMountable.VinePoint origin;

	// Token: 0x04001D15 RID: 7445
	public global::VineMountable.VinePoint currentLocation;

	// Token: 0x04001D16 RID: 7446
	public const global::BaseEntity.Flags Away = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04001D17 RID: 7447
	public const global::BaseEntity.Flags Descending = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04001D18 RID: 7448
	public const global::BaseEntity.Flags Finished = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04001D19 RID: 7449
	public global::ViewModel VineViewModel;

	// Token: 0x04001D1A RID: 7450
	public float DismountViewmodelHoldTime = 0.2f;

	// Token: 0x04001D1B RID: 7451
	public global::GameObjectRef VineWorldModel;

	// Token: 0x04001D1C RID: 7452
	public Transform[] VineDirectionArrows;

	// Token: 0x04001D1D RID: 7453
	public CapsuleCollider ThisCollider;

	// Token: 0x04001D1E RID: 7454
	[ServerVar]
	public static bool allowChaining = true;

	// Token: 0x04001D1F RID: 7455
	private static readonly int DescendHash = Animator.StringToHash("descend");

	// Token: 0x04001D20 RID: 7456
	private static readonly int VineDescendingHash = Animator.StringToHash("vineDescending");

	// Token: 0x04001D22 RID: 7458
	private global::VineLaunchPoint activeOriginPoint;

	// Token: 0x04001D23 RID: 7459
	private global::VineLaunchPoint activeDestinationPoint;

	// Token: 0x04001D24 RID: 7460
	private float currentTime;

	// Token: 0x04001D25 RID: 7461
	private Vector3 lastPosition;

	// Token: 0x04001D26 RID: 7462
	private bool isDescending;

	// Token: 0x04001D27 RID: 7463
	private bool wantsToSyncPos;

	// Token: 0x04001D28 RID: 7464
	private global::VineMountable chainTarget;

	// Token: 0x04001D29 RID: 7465
	private Vector3 lastValidLocation = Vector3.zero;

	// Token: 0x04001D2A RID: 7466
	private TimeSince lastValidLocationTime;

	// Token: 0x04001D2B RID: 7467
	private Action processMovementAction;

	// Token: 0x04001D2C RID: 7468
	private Action stopReplicatingPosCallback;

	// Token: 0x04001D2D RID: 7469
	private Action syncVineAtEndAction;

	// Token: 0x0200030B RID: 779
	public struct VinePoint
	{
		// Token: 0x0600321A RID: 12826 RVA: 0x00141328 File Offset: 0x0013F528
		public global::VineLaunchPoint Get(bool isServer)
		{
			global::VineSwingingTree vineSwingingTree = this.TreeEntity.Get(isServer);
			if (vineSwingingTree != null)
			{
				return vineSwingingTree.LaunchPoints[this.PointIndex];
			}
			return null;
		}

		// Token: 0x0600321B RID: 12827 RVA: 0x0014135C File Offset: 0x0013F55C
		public void Set(global::VineLaunchPoint launchPoint)
		{
			this.TreeEntity.Set(launchPoint.ParentTree);
			this.PointIndex = launchPoint.Index();
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x0014137C File Offset: 0x0013F57C
		public VineDestination Save()
		{
			VineDestination vineDestination = Facepunch.Pool.Get<VineDestination>();
			vineDestination.index = this.PointIndex;
			vineDestination.targetTree = this.TreeEntity.uid;
			return vineDestination;
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x001413A0 File Offset: 0x0013F5A0
		public void Load(VineDestination destination)
		{
			this.PointIndex = destination.index;
			this.TreeEntity.uid = destination.targetTree;
		}

		// Token: 0x04001D2E RID: 7470
		public global::EntityRef<global::VineSwingingTree> TreeEntity;

		// Token: 0x04001D2F RID: 7471
		public int PointIndex;
	}
}
