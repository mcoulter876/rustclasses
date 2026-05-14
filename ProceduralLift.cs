using System;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200027A RID: 634
public class ProceduralLift : global::BaseEntity
{
	// Token: 0x06002990 RID: 10640 RVA: 0x0010704C File Offset: 0x0010524C
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ProceduralLift.OnRpcMessage", 0))
		{
			if (rpc == 2657791441U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_UseLift ");
				}
				using (TimeWarning.New("RPC_UseLift", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2657791441U, "RPC_UseLift", this, player, 3f, false))
						{
							return true;
						}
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
							this.RPC_UseLift(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_UseLift", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002991 RID: 10641 RVA: 0x00107200 File Offset: 0x00105400
	public override void Spawn()
	{
		base.Spawn();
		if (!Rust.Application.isLoadingSave)
		{
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.triggerPrefab.resourcePath, Vector3.zero, Quaternion.identity, true);
			baseEntity.Spawn();
			baseEntity.SetParent(this, this.triggerBone, false, false);
		}
	}

	// Token: 0x06002992 RID: 10642 RVA: 0x00107250 File Offset: 0x00105450
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	private void RPC_UseLift(global::BaseEntity.RPCMessage rpc)
	{
		if (!rpc.player.CanInteract())
		{
			return;
		}
		if (Interface.CallHook("OnLiftUse", this, rpc.player) != null)
		{
			return;
		}
		if (base.IsBusy())
		{
			return;
		}
		this.MoveToFloor((this.floorIndex + 1) % this.stops.Length);
	}

	// Token: 0x06002993 RID: 10643 RVA: 0x001072A0 File Offset: 0x001054A0
	public override void ServerInit()
	{
		base.ServerInit();
		this.SnapToFloor(0);
	}

	// Token: 0x06002994 RID: 10644 RVA: 0x001072B0 File Offset: 0x001054B0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.lift = Facepunch.Pool.Get<ProtoBuf.Lift>();
		info.msg.lift.floor = this.floorIndex;
	}

	// Token: 0x06002995 RID: 10645 RVA: 0x001072E0 File Offset: 0x001054E0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		if (info.msg.lift != null)
		{
			if (this.floorIndex == -1)
			{
				this.SnapToFloor(info.msg.lift.floor);
			}
			else
			{
				this.MoveToFloor(info.msg.lift.floor);
			}
		}
		base.Load(info);
	}

	// Token: 0x06002996 RID: 10646 RVA: 0x00107338 File Offset: 0x00105538
	private void ResetLift()
	{
		this.MoveToFloor(0);
	}

	// Token: 0x06002997 RID: 10647 RVA: 0x00107344 File Offset: 0x00105544
	private void MoveToFloor(int floor)
	{
		this.floorIndex = Mathf.Clamp(floor, 0, this.stops.Length - 1);
		if (base.isServer)
		{
			base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
			base.SendNetworkUpdateImmediate();
			base.CancelInvoke(new Action(this.ResetLift));
		}
	}

	// Token: 0x06002998 RID: 10648 RVA: 0x00107398 File Offset: 0x00105598
	private void SnapToFloor(int floor)
	{
		this.floorIndex = Mathf.Clamp(floor, 0, this.stops.Length - 1);
		global::ProceduralLiftStop proceduralLiftStop = this.stops[this.floorIndex];
		this.cabin.transform.position = proceduralLiftStop.transform.position;
		if (base.isServer)
		{
			base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
			base.SendNetworkUpdateImmediate();
			base.CancelInvoke(new Action(this.ResetLift));
		}
	}

	// Token: 0x06002999 RID: 10649 RVA: 0x00107414 File Offset: 0x00105614
	private void OnFinishedMoving()
	{
		if (base.isServer)
		{
			base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
			base.SendNetworkUpdateImmediate();
			if (this.floorIndex != 0)
			{
				base.Invoke(new Action(this.ResetLift), this.resetDelay);
			}
		}
	}

	// Token: 0x0600299A RID: 10650 RVA: 0x00107454 File Offset: 0x00105654
	protected void Update()
	{
		if (this.floorIndex < 0 || this.floorIndex > this.stops.Length - 1)
		{
			return;
		}
		global::ProceduralLiftStop proceduralLiftStop = this.stops[this.floorIndex];
		if (this.cabin.transform.position == proceduralLiftStop.transform.position)
		{
			return;
		}
		this.cabin.transform.position = Vector3.MoveTowards(this.cabin.transform.position, proceduralLiftStop.transform.position, this.movementSpeed * UnityEngine.Time.deltaTime);
		if (this.cabin.transform.position == proceduralLiftStop.transform.position)
		{
			this.OnFinishedMoving();
		}
	}

	// Token: 0x0600299B RID: 10651 RVA: 0x00107514 File Offset: 0x00105714
	public void StartMovementSounds()
	{
	}

	// Token: 0x0600299C RID: 10652 RVA: 0x00107518 File Offset: 0x00105718
	public void StopMovementSounds()
	{
	}

	// Token: 0x040016A1 RID: 5793
	public float movementSpeed = 1f;

	// Token: 0x040016A2 RID: 5794
	public float resetDelay = 5f;

	// Token: 0x040016A3 RID: 5795
	public global::ProceduralLiftCabin cabin;

	// Token: 0x040016A4 RID: 5796
	public global::ProceduralLiftStop[] stops;

	// Token: 0x040016A5 RID: 5797
	public global::GameObjectRef triggerPrefab;

	// Token: 0x040016A6 RID: 5798
	public string triggerBone;

	// Token: 0x040016A7 RID: 5799
	private int floorIndex = -1;

	// Token: 0x040016A8 RID: 5800
	public global::SoundDefinition startSoundDef;

	// Token: 0x040016A9 RID: 5801
	public global::SoundDefinition stopSoundDef;

	// Token: 0x040016AA RID: 5802
	public global::SoundDefinition movementLoopSoundDef;

	// Token: 0x040016AB RID: 5803
	private global::Sound movementLoopSound;
}
