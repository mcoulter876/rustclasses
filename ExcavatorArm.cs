using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020001DF RID: 479
public class ExcavatorArm : global::BaseEntity
{
	// Token: 0x060020FC RID: 8444 RVA: 0x000CC8D0 File Offset: 0x000CAAD0
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ExcavatorArm.OnRpcMessage", 0))
		{
			if (rpc == 2059417170U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_SetResourceTarget ");
				}
				using (TimeWarning.New("RPC_SetResourceTarget", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2059417170U, "RPC_SetResourceTarget", this, player, 3f, false))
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
							this.RPC_SetResourceTarget(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_SetResourceTarget", true);
					}
				}
				return true;
			}
			if (rpc == 2882020740U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_StopMining ");
				}
				using (TimeWarning.New("RPC_StopMining", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2882020740U, "RPC_StopMining", this, player, 3f, false))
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
							this.RPC_StopMining(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_StopMining", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060020FD RID: 8445 RVA: 0x000CCBEC File Offset: 0x000CADEC
	public bool IsPowered()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved8);
	}

	// Token: 0x060020FE RID: 8446 RVA: 0x000CCBFC File Offset: 0x000CADFC
	public bool IsMining()
	{
		return base.IsOn();
	}

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x060020FF RID: 8447 RVA: 0x000CCC04 File Offset: 0x000CAE04
	protected override float PositionTickRate
	{
		get
		{
			return 0.05f;
		}
	}

	// Token: 0x06002100 RID: 8448 RVA: 0x000CCC0C File Offset: 0x000CAE0C
	public override float GetNetworkTime()
	{
		return UnityEngine.Time.fixedTime;
	}

	// Token: 0x06002101 RID: 8449 RVA: 0x000CCC14 File Offset: 0x000CAE14
	public void FixedUpdate()
	{
		if (base.isClient)
		{
			return;
		}
		bool flag = this.IsMining() && this.IsPowered();
		float num = flag ? 1f : 0f;
		this.currentTurnThrottle = Mathf.Lerp(this.currentTurnThrottle, num, UnityEngine.Time.fixedDeltaTime * (flag ? 0.333f : 1f));
		if (Mathf.Abs(num - this.currentTurnThrottle) < 0.025f)
		{
			this.currentTurnThrottle = num;
		}
		this.movedAmount += UnityEngine.Time.fixedDeltaTime * this.turnSpeed * this.currentTurnThrottle;
		float t = (Mathf.Sin(this.movedAmount) + 1f) / 2f;
		float num2 = Mathf.Lerp(this.yaw1, this.yaw2, t);
		if (num2 != this.lastMoveYaw)
		{
			this.lastMoveYaw = num2;
			base.transform.rotation = Quaternion.Euler(0f, num2, 0f);
			base.transform.hasChanged = true;
		}
	}

	// Token: 0x06002102 RID: 8450 RVA: 0x000CCD10 File Offset: 0x000CAF10
	public void BeginMining()
	{
		if (!this.IsPowered())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, true, false, true);
		base.InvokeRepeating(new Action(this.ProduceResources), this.resourceProductionTickRate, this.resourceProductionTickRate);
		if (UnityEngine.Time.time > this.nextNotificationTime)
		{
			if (ConVar.Global.legacymonumentnotifications)
			{
				base.ClientRPC(global::RpcTarget.NetworkGroup("Client_DoLegacyMonumentNotification"));
			}
			else
			{
				base.ClientRPC(global::RpcTarget.NetworkGroup("Client_DoMonumentNotification"));
			}
			this.nextNotificationTime = UnityEngine.Time.time + 60f;
		}
		global::ExcavatorServerEffects.SetMining(true, false);
		this.excavatorStartTime = this.GetNetworkTime();
		Interface.CallHook("OnExcavatorMiningToggled", this);
	}

	// Token: 0x06002103 RID: 8451 RVA: 0x000CCDB4 File Offset: 0x000CAFB4
	public void StopMining()
	{
		global::ExcavatorServerEffects.SetMining(false, false);
		base.CancelInvoke(new Action(this.ProduceResources));
		base.SetFlag(global::BaseEntity.Flags.On, false, false, true);
		Interface.CallHook("OnExcavatorMiningToggled", this);
	}

	// Token: 0x06002104 RID: 8452 RVA: 0x000CCDE8 File Offset: 0x000CAFE8
	public void ProduceResources()
	{
		float num = this.resourceProductionTickRate / this.timeForFullResources;
		float num2 = this.resourcesToMine[this.resourceMiningIndex].amount * num;
		this.pendingResources[this.resourceMiningIndex].amount += num2;
		foreach (global::ItemAmount itemAmount in this.pendingResources)
		{
			if (itemAmount.amount >= (float)this.outputPiles.Count)
			{
				int num3 = Mathf.FloorToInt(itemAmount.amount / (float)this.outputPiles.Count);
				itemAmount.amount -= (float)(num3 * 2);
				foreach (global::ExcavatorOutputPile excavatorOutputPile in this.outputPiles)
				{
					global::Item item = global::ItemManager.Create(this.resourcesToMine[this.resourceMiningIndex].itemDef, num3, 0UL, true);
					if (Interface.CallHook("OnExcavatorGather", this, item) != null)
					{
						return;
					}
					Facepunch.Rust.Analytics.Azure.OnExcavatorProduceItem(item, this);
					if (!item.MoveToContainer(excavatorOutputPile.inventory, -1, true, false, null, true))
					{
						item.Drop(excavatorOutputPile.GetDropPosition(), excavatorOutputPile.GetDropVelocity(), default(Quaternion));
					}
				}
			}
		}
	}

	// Token: 0x06002105 RID: 8453 RVA: 0x000CCF48 File Offset: 0x000CB148
	public override void OnEntityMessage(global::BaseEntity from, string msg)
	{
		base.OnEntityMessage(from, msg);
		if (msg == "DieselEngineOn")
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, true, false, true);
			return;
		}
		if (msg == "DieselEngineOff")
		{
			base.SetFlag(global::BaseEntity.Flags.Reserved8, false, false, true);
			this.StopMining();
		}
	}

	// Token: 0x06002106 RID: 8454 RVA: 0x000CCF9C File Offset: 0x000CB19C
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_SetResourceTarget(global::BaseEntity.RPCMessage msg)
	{
		string text = msg.read.String(256, false);
		if (Interface.CallHook("OnExcavatorResourceSet", this, text, msg.player) != null)
		{
			return;
		}
		if (text == "HQM")
		{
			this.resourceMiningIndex = 0;
		}
		else if (text == "Sulfur")
		{
			this.resourceMiningIndex = 1;
		}
		else if (text == "Stone")
		{
			this.resourceMiningIndex = 2;
		}
		else if (text == "Metal")
		{
			this.resourceMiningIndex = 3;
		}
		if (!base.IsOn())
		{
			this.BeginMining();
		}
	}

	// Token: 0x06002107 RID: 8455 RVA: 0x000CD038 File Offset: 0x000CB238
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	public void RPC_StopMining(global::BaseEntity.RPCMessage msg)
	{
	}

	// Token: 0x06002108 RID: 8456 RVA: 0x000CD03C File Offset: 0x000CB23C
	public override void Spawn()
	{
		base.Spawn();
	}

	// Token: 0x06002109 RID: 8457 RVA: 0x000CD044 File Offset: 0x000CB244
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.Init();
		if (base.IsOn() && this.IsPowered())
		{
			this.BeginMining();
			return;
		}
		this.StopMining();
	}

	// Token: 0x0600210A RID: 8458 RVA: 0x000CD070 File Offset: 0x000CB270
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity = Facepunch.Pool.Get<ProtoBuf.IOEntity>();
		info.msg.ioEntity.genericFloat1 = this.movedAmount;
		info.msg.ioEntity.genericInt1 = this.resourceMiningIndex;
	}

	// Token: 0x0600210B RID: 8459 RVA: 0x000CD0C0 File Offset: 0x000CB2C0
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity != null)
		{
			this.movedAmount = info.msg.ioEntity.genericFloat1;
			this.resourceMiningIndex = info.msg.ioEntity.genericInt1;
		}
	}

	// Token: 0x0600210C RID: 8460 RVA: 0x000CD110 File Offset: 0x000CB310
	public override void PostMapEntitySpawn()
	{
		base.PostMapEntitySpawn();
		this.Init();
	}

	// Token: 0x0600210D RID: 8461 RVA: 0x000CD120 File Offset: 0x000CB320
	public void Init()
	{
		this.pendingResources = new global::ItemAmount[this.resourcesToMine.Length];
		for (int i = 0; i < this.resourcesToMine.Length; i++)
		{
			this.pendingResources[i] = new global::ItemAmount(this.resourcesToMine[i].itemDef, 0f);
		}
		List<global::ExcavatorOutputPile> list = Facepunch.Pool.Get<List<global::ExcavatorOutputPile>>();
		global::Vis.Entities<global::ExcavatorOutputPile>(base.transform.position, 200f, list, 512, QueryTriggerInteraction.Collide);
		this.outputPiles = new List<global::ExcavatorOutputPile>();
		foreach (global::ExcavatorOutputPile excavatorOutputPile in list)
		{
			if (!excavatorOutputPile.isClient)
			{
				this.outputPiles.Add(excavatorOutputPile);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::ExcavatorOutputPile>(ref list);
	}

	// Token: 0x04001071 RID: 4209
	public float yaw1;

	// Token: 0x04001072 RID: 4210
	public float yaw2;

	// Token: 0x04001073 RID: 4211
	public Transform wheel;

	// Token: 0x04001074 RID: 4212
	public float wheelSpeed = 2f;

	// Token: 0x04001075 RID: 4213
	public float turnSpeed = 0.1f;

	// Token: 0x04001076 RID: 4214
	public Transform miningOffset;

	// Token: 0x04001077 RID: 4215
	public global::GameObjectRef bounceEffect;

	// Token: 0x04001078 RID: 4216
	public global::LightGroupAtTime lights;

	// Token: 0x04001079 RID: 4217
	public Material conveyorMaterial;

	// Token: 0x0400107A RID: 4218
	public float beltSpeedMax = 0.1f;

	// Token: 0x0400107B RID: 4219
	public const global::BaseEntity.Flags Flag_HasPower = global::BaseEntity.Flags.Reserved8;

	// Token: 0x0400107C RID: 4220
	public List<global::ExcavatorOutputPile> outputPiles;

	// Token: 0x0400107D RID: 4221
	public global::SoundDefinition miningStartButtonSoundDef;

	// Token: 0x0400107E RID: 4222
	public Translate.Phrase excavatorPhrase;

	// Token: 0x0400107F RID: 4223
	[Header("Production")]
	public global::ItemAmount[] resourcesToMine;

	// Token: 0x04001080 RID: 4224
	public float resourceProductionTickRate = 3f;

	// Token: 0x04001081 RID: 4225
	public float timeForFullResources = 120f;

	// Token: 0x04001082 RID: 4226
	public global::ItemAmount[] pendingResources;

	// Token: 0x04001083 RID: 4227
	public float movedAmount;

	// Token: 0x04001084 RID: 4228
	public float currentTurnThrottle;

	// Token: 0x04001085 RID: 4229
	public float lastMoveYaw;

	// Token: 0x04001086 RID: 4230
	private float excavatorStartTime;

	// Token: 0x04001087 RID: 4231
	private float nextNotificationTime;

	// Token: 0x04001088 RID: 4232
	public int resourceMiningIndex;
}
