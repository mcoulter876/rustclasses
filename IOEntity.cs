using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000218 RID: 536
public class IOEntity : global::DecayEntity
{
	// Token: 0x060023D4 RID: 9172 RVA: 0x000DEC18 File Offset: 0x000DCE18
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("IOEntity.OnRpcMessage", 0))
		{
			if (rpc == 4161541566U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RequestData ");
				}
				using (TimeWarning.New("Server_RequestData", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4161541566U, "Server_RequestData", this, player, 10UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4161541566U, "Server_RequestData", this, player, 6f))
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
							this.Server_RequestData(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in Server_RequestData", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x060023D5 RID: 9173 RVA: 0x000DEDE8 File Offset: 0x000DCFE8
	public override void ResetState()
	{
		base.ResetState();
		if (base.isServer)
		{
			this.lastResetIndex = 0;
			this.cachedOutputsUsed = 0;
			this.lastPassthroughEnergy = 0;
			this.lastEnergy = 0;
			this.currentEnergy = 0;
			this.lastUpdateTime = 0f;
			this.ensureOutputsUpdated = false;
		}
		this.ClearIndustrialPreventBuilding();
	}

	// Token: 0x060023D6 RID: 9174 RVA: 0x000DEE40 File Offset: 0x000DD040
	public Translate.Phrase GetDisplayName()
	{
		if (!(this.sourceItem != null))
		{
			return base.ShortPrefabName;
		}
		return this.sourceItem.displayName;
	}

	// Token: 0x060023D7 RID: 9175 RVA: 0x000DEE68 File Offset: 0x000DD068
	public virtual bool ShowDisplayName()
	{
		return true;
	}

	// Token: 0x060023D8 RID: 9176 RVA: 0x000DEE6C File Offset: 0x000DD06C
	public virtual bool IsRootEntity()
	{
		return false;
	}

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x060023D9 RID: 9177 RVA: 0x000DEE70 File Offset: 0x000DD070
	public virtual bool IsGravitySource
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060023DA RID: 9178 RVA: 0x000DEE74 File Offset: 0x000DD074
	public global::IOEntity FindGravitySource(ref Vector3 worldHandlePosition, int depth, bool ignoreSelf)
	{
		if (depth <= 0)
		{
			return null;
		}
		if (!ignoreSelf && this.IsGravitySource)
		{
			worldHandlePosition = base.transform.TransformPoint(this.outputs[0].handlePosition);
			return this;
		}
		global::IOEntity.IOSlot[] array = this.inputs;
		for (int i = 0; i < array.Length; i++)
		{
			global::IOEntity ioentity = array[i].connectedTo.Get(base.isServer);
			if (ioentity != null)
			{
				if (ioentity.IsGravitySource)
				{
					worldHandlePosition = ioentity.transform.TransformPoint(ioentity.outputs[0].handlePosition);
					return ioentity;
				}
				ioentity = ioentity.FindGravitySource(ref worldHandlePosition, depth - 1, false);
				if (ioentity != null)
				{
					worldHandlePosition = ioentity.transform.TransformPoint(ioentity.outputs[0].handlePosition);
					return ioentity;
				}
			}
		}
		return null;
	}

	// Token: 0x060023DB RID: 9179 RVA: 0x000DEF48 File Offset: 0x000DD148
	public virtual void SetFuelType(global::ItemDefinition def, global::IOEntity source)
	{
	}

	// Token: 0x060023DC RID: 9180 RVA: 0x000DEF4C File Offset: 0x000DD14C
	public virtual bool WantsPower(int inputIndex)
	{
		return true;
	}

	// Token: 0x060023DD RID: 9181 RVA: 0x000DEF50 File Offset: 0x000DD150
	public virtual bool AllowWireConnections()
	{
		return !(base.GetComponentInParent<global::BaseVehicle>() != null) && !(global::BoatBuildingStation.GetStationOverlappingPosition(base.transform.position, base.isServer) != null);
	}

	// Token: 0x060023DE RID: 9182 RVA: 0x000DEF84 File Offset: 0x000DD184
	public virtual bool WantsPassthroughPower()
	{
		return true;
	}

	// Token: 0x060023DF RID: 9183 RVA: 0x000DEF88 File Offset: 0x000DD188
	public virtual int ConsumptionAmount()
	{
		return 1;
	}

	// Token: 0x060023E0 RID: 9184 RVA: 0x000DEF8C File Offset: 0x000DD18C
	public virtual bool ShouldDrainBattery(global::IOEntity battery)
	{
		return this.ioType == battery.ioType;
	}

	// Token: 0x060023E1 RID: 9185 RVA: 0x000DEF9C File Offset: 0x000DD19C
	public virtual bool ShouldBlockCircuit(global::IOEntity battery)
	{
		return false;
	}

	// Token: 0x060023E2 RID: 9186 RVA: 0x000DEFA0 File Offset: 0x000DD1A0
	public virtual int MaximalPowerOutput()
	{
		return 0;
	}

	// Token: 0x060023E3 RID: 9187 RVA: 0x000DEFA4 File Offset: 0x000DD1A4
	public virtual bool AllowDrainFrom(int outputSlot)
	{
		return true;
	}

	// Token: 0x060023E4 RID: 9188 RVA: 0x000DEFA8 File Offset: 0x000DD1A8
	public global::IOEntity.QueueType GetQueueType()
	{
		switch (this.ioType)
		{
		case global::IOEntity.IOType.Electric:
			if (this.sourceItem == null)
			{
				return global::IOEntity.QueueType.ElectricHighPriority;
			}
			return global::IOEntity.QueueType.ElectricLowPriority;
		case global::IOEntity.IOType.Fluidic:
			return global::IOEntity.QueueType.Fluidic;
		case global::IOEntity.IOType.Kinetic:
			return global::IOEntity.QueueType.Kinetic;
		case global::IOEntity.IOType.Generic:
			return global::IOEntity.QueueType.Generic;
		case global::IOEntity.IOType.Industrial:
			return global::IOEntity.QueueType.Industrial;
		default:
			return global::IOEntity.QueueType.ElectricLowPriority;
		}
	}

	// Token: 0x060023E5 RID: 9189 RVA: 0x000DEFF4 File Offset: 0x000DD1F4
	public static float GetFrameBudgetForQueue(global::IOEntity.QueueType type)
	{
		switch (type)
		{
		case global::IOEntity.QueueType.ElectricLowPriority:
			return global::IOEntity.frameBudgetElectricLowPriorityMs;
		case global::IOEntity.QueueType.ElectricHighPriority:
			return global::IOEntity.frameBudgetElectricHighPriorityMs;
		case global::IOEntity.QueueType.Fluidic:
			return global::IOEntity.frameBudgetFluidMs;
		case global::IOEntity.QueueType.Kinetic:
			return global::IOEntity.frameBudgetKineticMs;
		case global::IOEntity.QueueType.Generic:
			return global::IOEntity.frameBudgetGenericMs;
		case global::IOEntity.QueueType.Industrial:
			return global::IOEntity.frameBudgetIndustrialMs;
		default:
			return global::IOEntity.frameBudgetElectricLowPriorityMs;
		}
	}

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x060023E6 RID: 9190 RVA: 0x000DF04C File Offset: 0x000DD24C
	// (set) Token: 0x060023E7 RID: 9191 RVA: 0x000DF054 File Offset: 0x000DD254
	[ReplicatedVar(Help = "All player placed electrical entities will receive full power without needing to be plugged into anything")]
	public static bool infiniteIoPower
	{
		get
		{
			return global::IOEntity._infinitePower;
		}
		set
		{
			if (global::IOEntity._infinitePower == value)
			{
				return;
			}
			global::IOEntity._infinitePower = value;
			foreach (global::BaseNetworkable baseNetworkable in global::BaseNetworkable.serverEntities)
			{
				global::IOEntity ioentity = baseNetworkable as global::IOEntity;
				if (ioentity != null && (ioentity.GetQueueType() == global::IOEntity.QueueType.ElectricLowPriority || ioentity.GetQueueType() == global::IOEntity.QueueType.Industrial))
				{
					if (global::IOEntity.infiniteIoPower)
					{
						ioentity.ApplyInfinitePower();
					}
					else
					{
						ioentity.MarkDirtyForceUpdateOutputs();
						bool flag = false;
						global::IOEntity.IOSlot[] array = ioentity.inputs;
						for (int i = 0; i < array.Length; i++)
						{
							if (array[i].connectedTo.Get(true) != null)
							{
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							for (int j = 0; j < ioentity.inputs.Length; j++)
							{
								ioentity.UpdateFromInput(0, j);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x060023E8 RID: 9192 RVA: 0x000DF13C File Offset: 0x000DD33C
	public virtual bool IsPowered()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved8);
	}

	// Token: 0x060023E9 RID: 9193 RVA: 0x000DF14C File Offset: 0x000DD34C
	public bool IsConnectedToAnySlot(global::IOEntity entity, int slot, int depth, bool defaultReturn = false)
	{
		if (depth > 0 && slot < this.inputs.Length)
		{
			global::IOEntity ioentity = this.inputs[slot].connectedTo.Get(true);
			if (ioentity != null)
			{
				if (ioentity == entity)
				{
					return true;
				}
				if (this.ConsiderConnectedTo(entity))
				{
					return true;
				}
				if (ioentity.IsConnectedTo(entity, depth - 1, defaultReturn))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060023EA RID: 9194 RVA: 0x000DF1AC File Offset: 0x000DD3AC
	public bool IsConnectedTo(global::IOEntity entity, int slot, int depth, bool defaultReturn = false)
	{
		if (depth > 0 && slot < this.inputs.Length)
		{
			global::IOEntity.IOSlot ioslot = this.inputs[slot];
			if (ioslot.mainPowerSlot)
			{
				global::IOEntity ioentity = ioslot.connectedTo.Get(true);
				if (ioentity != null)
				{
					if (ioentity == entity)
					{
						return true;
					}
					if (this.ConsiderConnectedTo(entity))
					{
						return true;
					}
					if (ioentity.IsConnectedTo(entity, depth - 1, defaultReturn))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060023EB RID: 9195 RVA: 0x000DF218 File Offset: 0x000DD418
	public bool IsConnectedTo(global::IOEntity entity, int depth, bool defaultReturn = false)
	{
		if (depth > 0)
		{
			for (int i = 0; i < this.inputs.Length; i++)
			{
				global::IOEntity.IOSlot ioslot = this.inputs[i];
				if (ioslot.mainPowerSlot)
				{
					global::IOEntity ioentity = ioslot.connectedTo.Get(true);
					if (ioentity != null)
					{
						if (ioentity == entity)
						{
							return true;
						}
						if (this.ConsiderConnectedTo(entity))
						{
							return true;
						}
						if (ioentity.IsConnectedTo(entity, depth - 1, defaultReturn))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
		return defaultReturn;
	}

	// Token: 0x060023EC RID: 9196 RVA: 0x000DF290 File Offset: 0x000DD490
	protected virtual bool ConsiderConnectedTo(global::IOEntity entity)
	{
		return false;
	}

	// Token: 0x060023ED RID: 9197 RVA: 0x000DF294 File Offset: 0x000DD494
	[global::BaseEntity.RPC_Server.CallsPerSecond(10UL)]
	[global::BaseEntity.RPC_Server.IsVisible(6f)]
	[global::BaseEntity.RPC_Server]
	private void Server_RequestData(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		int slot = msg.read.Int32();
		bool input = msg.read.Int32() == 1;
		this.SendAdditionalData(player, slot, input);
	}

	// Token: 0x060023EE RID: 9198 RVA: 0x000DF2CC File Offset: 0x000DD4CC
	public virtual void SendAdditionalData(global::BasePlayer player, int slot, bool input)
	{
		int passthroughAmountForAnySlot = this.GetPassthroughAmountForAnySlot(slot, input);
		base.ClientRPC(global::RpcTarget.Player("Client_ReceiveAdditionalData", player), this.currentEnergy, passthroughAmountForAnySlot, 0f, 0f);
	}

	// Token: 0x060023EF RID: 9199 RVA: 0x000DF304 File Offset: 0x000DD504
	protected int GetPassthroughAmountForAnySlot(int slot, bool isInputSlot)
	{
		int result = 0;
		if (isInputSlot)
		{
			if (slot >= 0 && slot < this.inputs.Length)
			{
				global::IOEntity.IOSlot ioslot = this.inputs[slot];
				global::IOEntity ioentity = ioslot.connectedTo.Get(true);
				if (ioentity != null && ioslot.connectedToSlot >= 0 && ioslot.connectedToSlot < ioentity.outputs.Length)
				{
					result = ioentity.GetPassthroughAmount(this.inputs[slot].connectedToSlot);
				}
			}
		}
		else if (slot >= 0 && slot < this.outputs.Length)
		{
			result = this.GetPassthroughAmount(slot);
		}
		return result;
	}

	// Token: 0x060023F0 RID: 9200 RVA: 0x000DF38C File Offset: 0x000DD58C
	public static void ProcessQueue()
	{
		if (global::IOEntity.debugBudget)
		{
			global::IOEntity.timings.Clear();
		}
		double realtimeSinceStartupAsDouble = UnityEngine.Time.realtimeSinceStartupAsDouble;
		foreach (KeyValuePair<global::IOEntity.QueueType, Queue<global::IOEntity>> keyValuePair in global::IOEntity._processQueues)
		{
			double num = (double)UnityEngine.Time.realtimeSinceStartup;
			double num2 = (double)(global::IOEntity.GetFrameBudgetForQueue(keyValuePair.Key) / 1000f);
			while (keyValuePair.Value.Count > 0 && UnityEngine.Time.realtimeSinceStartupAsDouble < num + num2 && !keyValuePair.Value.Peek().HasBlockedUpdatedOutputsThisFrame)
			{
				double realtimeSinceStartupAsDouble2 = UnityEngine.Time.realtimeSinceStartupAsDouble;
				global::IOEntity ioentity = keyValuePair.Value.Dequeue();
				if (ioentity.IsValid())
				{
					ioentity.UpdateOutputs();
				}
				if (global::IOEntity.debugBudget)
				{
					global::IOEntity.timings.Add(new global::IOEntity.FrameTiming
					{
						PrefabName = ioentity.ShortPrefabName,
						Time = (UnityEngine.Time.realtimeSinceStartupAsDouble - realtimeSinceStartupAsDouble2) * 1000.0
					});
				}
			}
		}
		if (global::IOEntity.debugBudget)
		{
			double num3 = UnityEngine.Time.realtimeSinceStartupAsDouble - realtimeSinceStartupAsDouble;
			double num4 = (double)global::IOEntity.debugBudgetThreshold / 1000.0;
			if (num3 > num4)
			{
				using (TextTable textTable = Facepunch.Pool.Get<TextTable>())
				{
					textTable.AddColumns(new string[]
					{
						"Prefab Name",
						"Time (in ms)"
					});
					foreach (global::IOEntity.FrameTiming frameTiming in global::IOEntity.timings)
					{
						TextTable textTable2 = textTable;
						string[] array = new string[2];
						array[0] = frameTiming.PrefabName;
						int num5 = 1;
						double time = frameTiming.Time;
						array[num5] = time.ToString();
						textTable2.AddRow(array);
					}
					textTable.AddRow(new string[]
					{
						"Total time",
						(num3 * 1000.0).ToString()
					});
					Debug.Log(textTable.ToString());
				}
			}
		}
	}

	// Token: 0x060023F1 RID: 9201 RVA: 0x000DF5B8 File Offset: 0x000DD7B8
	[ServerVar(ServerAdmin = true)]
	public static void DebugQueue(ConsoleSystem.Arg arg)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<global::IOEntity.QueueType, Queue<global::IOEntity>> keyValuePair in global::IOEntity._processQueues)
		{
			global::IOEntity.QueueType key = keyValuePair.Key;
			Queue<global::IOEntity> value = keyValuePair.Value;
			stringBuilder.AppendLine(string.Format("{0} queue size: {1}", key, value.Count));
			if (value.Count != 0)
			{
				var list = (from e in value
				group e by e.PrefabName into g
				select new
				{
					PrefabName = g.Key,
					Count = g.Count<global::IOEntity>(),
					Entities = g.ToList<global::IOEntity>()
				} into g
				orderby g.Count descending
				select g).Take(10).ToList();
				stringBuilder.AppendLine("-----Top queue occupants-----");
				foreach (var <>f__AnonymousType in list)
				{
					global::IOEntity ioentity = <>f__AnonymousType.Entities.First<global::IOEntity>();
					stringBuilder.AppendLine(string.Format("[{0} times] {1} @ {2}", <>f__AnonymousType.Count, ioentity.PrefabName, ioentity.transform.position));
				}
				if (list.Count > 0)
				{
					global::IOEntity ioentity2 = list.First().Entities.First<global::IOEntity>();
					stringBuilder.AppendLine("-----Showing top entity-----");
					stringBuilder.AppendLine(string.Format("Entity type: {0}", ioentity2.ioType));
					stringBuilder.AppendLine("Entity prefab: " + ioentity2.PrefabName);
					stringBuilder.AppendLine(string.Format("Entity net id: {0}", ioentity2.net.ID));
					stringBuilder.AppendLine(string.Format("Entity position: teleportpos {0}", ioentity2.transform.position));
				}
			}
		}
		arg.ReplyWith(stringBuilder.ToString());
	}

	// Token: 0x060023F2 RID: 9202 RVA: 0x000DF81C File Offset: 0x000DDA1C
	public virtual void ResetIOState()
	{
	}

	// Token: 0x060023F3 RID: 9203 RVA: 0x000DF820 File Offset: 0x000DDA20
	public virtual void Init()
	{
		for (int i = 0; i < this.outputs.Length; i++)
		{
			global::IOEntity.IOSlot ioslot = this.outputs[i];
			ioslot.connectedTo.Init();
			if (ioslot.connectedTo.Get(true) != null)
			{
				int connectedToSlot = ioslot.connectedToSlot;
				if (connectedToSlot < 0 || connectedToSlot >= ioslot.connectedTo.Get(true).inputs.Length)
				{
					Debug.LogError(string.Concat(new string[]
					{
						"Slot IOR Error: ",
						base.name,
						" setting up inputs for ",
						ioslot.connectedTo.Get(true).name,
						" slot : ",
						ioslot.connectedToSlot.ToString()
					}));
				}
				else
				{
					ioslot.connectedTo.Get(true).inputs[ioslot.connectedToSlot].connectedTo.Set(this);
					ioslot.connectedTo.Get(true).inputs[ioslot.connectedToSlot].connectedToSlot = i;
					ioslot.connectedTo.Get(true).inputs[ioslot.connectedToSlot].connectedTo.Init();
				}
			}
		}
		this.UpdateUsedOutputs();
		if (this.IsRootEntity())
		{
			base.Invoke(new Action(this.MarkDirtyForceUpdateOutputs), UnityEngine.Random.Range(1f, 1f));
		}
		this.ApplyInfinitePower();
	}

	// Token: 0x060023F4 RID: 9204 RVA: 0x000DF980 File Offset: 0x000DDB80
	private void ApplyInfinitePower()
	{
		if (global::IOEntity.infiniteIoPower && (this.GetQueueType() == global::IOEntity.QueueType.ElectricLowPriority || this.GetQueueType() == global::IOEntity.QueueType.Industrial))
		{
			for (int i = 0; i < this.inputs.Length; i++)
			{
				if (this.inputs[i].mainPowerSlot)
				{
					this.UpdateFromInput(999, i);
				}
			}
		}
	}

	// Token: 0x060023F5 RID: 9205 RVA: 0x000DF9D4 File Offset: 0x000DDBD4
	internal override void DoServerDestroy()
	{
		if (base.isServer)
		{
			this.Shutdown();
		}
		base.DoServerDestroy();
	}

	// Token: 0x060023F6 RID: 9206 RVA: 0x000DF9EC File Offset: 0x000DDBEC
	public void ClearConnections()
	{
		List<global::IOEntity> list = Facepunch.Pool.Get<List<global::IOEntity>>();
		List<global::IOEntity> list2 = Facepunch.Pool.Get<List<global::IOEntity>>();
		foreach (global::IOEntity.IOSlot ioslot in this.inputs)
		{
			global::IOEntity ioentity = null;
			if (ioslot.connectedTo.Get(true) != null)
			{
				ioentity = ioslot.connectedTo.Get(true);
				if (ioslot.type == global::IOEntity.IOType.Industrial)
				{
					list2.Add(ioentity);
				}
				foreach (global::IOEntity.IOSlot ioslot2 in ioslot.connectedTo.Get(true).outputs)
				{
					if (ioslot2.connectedTo.Get(true) != null && ioslot2.connectedTo.Get(true).EqualNetID(this))
					{
						ioslot2.Clear();
					}
				}
			}
			ioslot.Clear();
			if (ioentity)
			{
				ioentity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
		foreach (global::IOEntity.IOSlot ioslot3 in this.outputs)
		{
			if (ioslot3.connectedTo.Get(true) != null)
			{
				list.Add(ioslot3.connectedTo.Get(true));
				if (ioslot3.type == global::IOEntity.IOType.Industrial)
				{
					list2.Add(list[list.Count - 1]);
				}
				foreach (global::IOEntity.IOSlot ioslot4 in ioslot3.connectedTo.Get(true).inputs)
				{
					if (ioslot4.connectedTo.Get(true) != null && ioslot4.connectedTo.Get(true).EqualNetID(this))
					{
						ioslot4.Clear();
					}
				}
			}
			if (ioslot3.connectedTo.Get(true))
			{
				ioslot3.connectedTo.Get(true).UpdateFromInput(0, ioslot3.connectedToSlot);
			}
			ioslot3.Clear();
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		foreach (global::IOEntity ioentity2 in list)
		{
			if (ioentity2 != null)
			{
				ioentity2.MarkDirty();
				ioentity2.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
		for (int k = 0; k < this.inputs.Length; k++)
		{
			this.UpdateFromInput(0, k);
		}
		foreach (global::IOEntity ioentity3 in list2)
		{
			if (ioentity3 != null)
			{
				ioentity3.NotifyIndustrialNetworkChanged();
			}
			ioentity3.RefreshIndustrialPreventBuilding();
		}
		Facepunch.Pool.FreeUnmanaged<global::IOEntity>(ref list);
		Facepunch.Pool.FreeUnmanaged<global::IOEntity>(ref list2);
		this.RefreshIndustrialPreventBuilding();
	}

	// Token: 0x060023F7 RID: 9207 RVA: 0x000DFCB8 File Offset: 0x000DDEB8
	public void Shutdown()
	{
		this.SendChangedToRoot(true);
		this.ClearConnections();
	}

	// Token: 0x060023F8 RID: 9208 RVA: 0x000DFCC8 File Offset: 0x000DDEC8
	public void MarkDirtyForceUpdateOutputs()
	{
		this.ensureOutputsUpdated = true;
		this.MarkDirty();
	}

	// Token: 0x060023F9 RID: 9209 RVA: 0x000DFCD8 File Offset: 0x000DDED8
	public void UpdateUsedOutputs()
	{
		this.cachedOutputsUsed = 0;
		global::IOEntity.IOSlot[] array = this.outputs;
		for (int i = 0; i < array.Length; i++)
		{
			global::IOEntity ioentity = array[i].connectedTo.Get(true);
			if (ioentity != null && !ioentity.IsDestroyed)
			{
				this.cachedOutputsUsed++;
			}
		}
	}

	// Token: 0x060023FA RID: 9210 RVA: 0x000DFD30 File Offset: 0x000DDF30
	public virtual void MarkDirty()
	{
		if (base.isClient)
		{
			return;
		}
		this.UpdateUsedOutputs();
		this.TouchIOState();
	}

	// Token: 0x060023FB RID: 9211 RVA: 0x000DFD48 File Offset: 0x000DDF48
	public virtual int DesiredPower(int inputIndex = 0)
	{
		if (!this.inputs[inputIndex].mainPowerSlot)
		{
			return 0;
		}
		int num = this.ConsumptionAmount();
		if (this.IsFlickering())
		{
			return num;
		}
		if (this.currentEnergy < num)
		{
			return 0;
		}
		return num;
	}

	// Token: 0x060023FC RID: 9212 RVA: 0x000DFD84 File Offset: 0x000DDF84
	public virtual int CalculateCurrentEnergy(int inputAmount, int inputSlot)
	{
		return inputAmount;
	}

	// Token: 0x060023FD RID: 9213 RVA: 0x000DFD88 File Offset: 0x000DDF88
	public virtual int GetCurrentEnergy()
	{
		return Mathf.Clamp(this.currentEnergy - this.ConsumptionAmount(), 0, this.currentEnergy);
	}

	// Token: 0x060023FE RID: 9214 RVA: 0x000DFDA4 File Offset: 0x000DDFA4
	public virtual int GetPassthroughAmount(int outputSlot = 0)
	{
		if (outputSlot < 0 || outputSlot >= this.outputs.Length)
		{
			return 0;
		}
		int num = (this.cachedOutputsUsed == 0) ? 1 : this.cachedOutputsUsed;
		return this.GetCurrentEnergy() / num;
	}

	// Token: 0x060023FF RID: 9215 RVA: 0x000DFDDC File Offset: 0x000DDFDC
	public virtual void UpdateHasPower(int inputAmount, int inputSlot)
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved8, inputAmount >= this.ConsumptionAmount() && inputAmount > 0, false, false);
	}

	// Token: 0x06002400 RID: 9216 RVA: 0x000DFDFC File Offset: 0x000DDFFC
	public void TouchInternal()
	{
		int num = this.GetPassthroughAmount(0);
		if (global::IOEntity.infiniteIoPower && this.GetQueueType() == global::IOEntity.QueueType.ElectricLowPriority)
		{
			num = 999;
		}
		bool flag = this.lastPassthroughEnergy != num;
		this.lastPassthroughEnergy = num;
		if (flag)
		{
			this.IOStateChanged(this.currentEnergy, 0);
			this.ensureOutputsUpdated = true;
		}
		if (!this.PreventDuplicatesInQueue || !global::IOEntity._processQueues[this.GetQueueType()].Contains(this))
		{
			global::IOEntity._processQueues[this.GetQueueType()].Enqueue(this);
		}
	}

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x06002401 RID: 9217 RVA: 0x000DFE88 File Offset: 0x000DE088
	protected virtual bool PreventDuplicatesInQueue
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06002402 RID: 9218 RVA: 0x000DFE8C File Offset: 0x000DE08C
	public virtual void UpdateFromInput(int inputAmount, int inputSlot)
	{
		if (Interface.CallHook("OnInputUpdate", this, inputAmount, inputSlot) != null)
		{
			return;
		}
		if (this.inputs[inputSlot].type != this.ioType || this.inputs[inputSlot].type == global::IOEntity.IOType.Industrial)
		{
			this.IOStateChanged(inputAmount, inputSlot);
			return;
		}
		this.UpdateHasPower(inputAmount, inputSlot);
		this.lastEnergy = this.currentEnergy;
		this.currentEnergy = this.CalculateCurrentEnergy(inputAmount, inputSlot);
		int num = this.GetPassthroughAmount(0);
		if (global::IOEntity.infiniteIoPower && this.GetQueueType() == global::IOEntity.QueueType.ElectricLowPriority)
		{
			num = 999;
		}
		bool flag = this.lastPassthroughEnergy != num;
		this.lastPassthroughEnergy = num;
		if (this.currentEnergy != this.lastEnergy || flag)
		{
			this.IOStateChanged(inputAmount, inputSlot);
			this.ensureOutputsUpdated = true;
		}
		global::IOEntity._processQueues[this.GetQueueType()].Enqueue(this);
	}

	// Token: 0x06002403 RID: 9219 RVA: 0x000DFF70 File Offset: 0x000DE170
	public virtual void TouchIOState()
	{
		if (base.isClient)
		{
			return;
		}
		this.TouchInternal();
	}

	// Token: 0x06002404 RID: 9220 RVA: 0x000DFF84 File Offset: 0x000DE184
	public virtual void SendIONetworkUpdate()
	{
		base.SendNetworkUpdate_Flags();
	}

	// Token: 0x06002405 RID: 9221 RVA: 0x000DFF8C File Offset: 0x000DE18C
	public bool IsFlickering()
	{
		return this.changedCount > 5 && UnityEngine.Time.realtimeSinceStartup - this.lastChangeTime < 1f;
	}

	// Token: 0x06002406 RID: 9222 RVA: 0x000DFFAC File Offset: 0x000DE1AC
	public virtual void IOStateChanged(int inputAmount, int inputSlot)
	{
		if (UnityEngine.Time.realtimeSinceStartup - this.lastChangeTime > 1f)
		{
			this.changedCount = 1;
		}
		else
		{
			this.changedCount++;
		}
		this.lastChangeTime = UnityEngine.Time.realtimeSinceStartup;
	}

	// Token: 0x06002407 RID: 9223 RVA: 0x000DFFE4 File Offset: 0x000DE1E4
	public virtual void OnCircuitChanged(bool forceUpdate)
	{
		if (forceUpdate)
		{
			this.MarkDirtyForceUpdateOutputs();
		}
	}

	// Token: 0x06002408 RID: 9224 RVA: 0x000DFFF0 File Offset: 0x000DE1F0
	public virtual void SendChangedToRoot(bool forceUpdate)
	{
		List<global::IOEntity> list = Facepunch.Pool.Get<List<global::IOEntity>>();
		this.SendChangedToRootRecursive(forceUpdate, ref list);
		Facepunch.Pool.FreeUnmanaged<global::IOEntity>(ref list);
	}

	// Token: 0x06002409 RID: 9225 RVA: 0x000E0014 File Offset: 0x000DE214
	public virtual void SendChangedToRootRecursive(bool forceUpdate, ref List<global::IOEntity> existing)
	{
		bool flag = this.IsRootEntity();
		if (!existing.Contains(this))
		{
			existing.Add(this);
			bool flag2 = false;
			for (int i = 0; i < this.inputs.Length; i++)
			{
				global::IOEntity.IOSlot ioslot = this.inputs[i];
				if (ioslot.mainPowerSlot)
				{
					global::IOEntity ioentity = ioslot.connectedTo.Get(true);
					if (!(ioentity == null) && !existing.Contains(ioentity))
					{
						flag2 = true;
						if (forceUpdate)
						{
							ioentity.ensureOutputsUpdated = true;
						}
						ioentity.SendChangedToRootRecursive(forceUpdate, ref existing);
					}
				}
			}
			if (flag)
			{
				forceUpdate = (forceUpdate && !flag2);
				this.OnCircuitChanged(forceUpdate);
			}
		}
	}

	// Token: 0x0600240A RID: 9226 RVA: 0x000E00B0 File Offset: 0x000DE2B0
	public void NotifyIndustrialNetworkChanged()
	{
		List<global::IOEntity> list = Facepunch.Pool.Get<List<global::IOEntity>>();
		this.OnIndustrialNetworkChanged();
		this.NotifyIndustrialNetworkChanged(list, true, 128);
		list.Clear();
		this.NotifyIndustrialNetworkChanged(list, false, 128);
		Facepunch.Pool.FreeUnmanaged<global::IOEntity>(ref list);
	}

	// Token: 0x0600240B RID: 9227 RVA: 0x000E00F0 File Offset: 0x000DE2F0
	private void NotifyIndustrialNetworkChanged(List<global::IOEntity> existing, bool input, int maxDepth)
	{
		if (maxDepth <= 0)
		{
			return;
		}
		if (!existing.Contains(this))
		{
			if (existing.Count != 0)
			{
				this.OnIndustrialNetworkChanged();
			}
			existing.Add(this);
			foreach (global::IOEntity.IOSlot ioslot in input ? this.inputs : this.outputs)
			{
				if (ioslot.type == global::IOEntity.IOType.Industrial && ioslot.connectedTo.Get(true) != null)
				{
					ioslot.connectedTo.Get(true).NotifyIndustrialNetworkChanged(existing, input, maxDepth - 1);
				}
			}
		}
	}

	// Token: 0x0600240C RID: 9228 RVA: 0x000E0178 File Offset: 0x000DE378
	protected virtual void OnIndustrialNetworkChanged()
	{
	}

	// Token: 0x0600240D RID: 9229 RVA: 0x000E017C File Offset: 0x000DE37C
	public bool ShouldUpdateOutputs()
	{
		if (UnityEngine.Time.realtimeSinceStartup - this.lastUpdateTime < global::IOEntity.responsetime)
		{
			this.lastUpdateBlockedFrame = UnityEngine.Time.frameCount;
			global::IOEntity._processQueues[this.GetQueueType()].Enqueue(this);
			return false;
		}
		this.lastUpdateTime = UnityEngine.Time.realtimeSinceStartup;
		this.SendIONetworkUpdate();
		if (this.outputs.Length == 0)
		{
			this.ensureOutputsUpdated = false;
			return false;
		}
		return true;
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x0600240E RID: 9230 RVA: 0x000E01E4 File Offset: 0x000DE3E4
	private bool HasBlockedUpdatedOutputsThisFrame
	{
		get
		{
			return UnityEngine.Time.frameCount == this.lastUpdateBlockedFrame;
		}
	}

	// Token: 0x0600240F RID: 9231 RVA: 0x000E01F4 File Offset: 0x000DE3F4
	public virtual void UpdateOutputs()
	{
		if (Interface.CallHook("OnOutputUpdate", this) != null)
		{
			return;
		}
		if (!this.ShouldUpdateOutputs())
		{
			return;
		}
		if (this.ensureOutputsUpdated)
		{
			this.ensureOutputsUpdated = false;
			using (TimeWarning.New("ProcessIOOutputs", 0))
			{
				for (int i = 0; i < this.outputs.Length; i++)
				{
					global::IOEntity.IOSlot ioslot = this.outputs[i];
					bool flag = true;
					global::IOEntity ioentity = ioslot.connectedTo.Get(true);
					if (ioentity != null)
					{
						if (ioslot.type == global::IOEntity.IOType.Fluidic && !this.DisregardGravityRestrictionsOnLiquid && !ioentity.DisregardGravityRestrictionsOnLiquid)
						{
							using (TimeWarning.New("FluidOutputProcessing", 0))
							{
								if (!ioentity.AllowLiquidPassthrough(this, base.transform.TransformPoint(ioslot.handlePosition), false))
								{
									flag = false;
								}
							}
						}
						int passthroughAmount = this.GetPassthroughAmount(i);
						ioentity.UpdateFromInput(flag ? passthroughAmount : 0, ioslot.connectedToSlot);
					}
				}
			}
		}
	}

	// Token: 0x06002410 RID: 9232 RVA: 0x000E030C File Offset: 0x000DE50C
	public override void Spawn()
	{
		base.Spawn();
		if (!Rust.Application.isLoadingSave)
		{
			this.Init();
		}
	}

	// Token: 0x06002411 RID: 9233 RVA: 0x000E0324 File Offset: 0x000DE524
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.Init();
	}

	// Token: 0x06002412 RID: 9234 RVA: 0x000E0334 File Offset: 0x000DE534
	public override void PostMapEntitySpawn()
	{
		base.PostMapEntitySpawn();
		this.Init();
	}

	// Token: 0x06002413 RID: 9235 RVA: 0x000E0344 File Offset: 0x000DE544
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity = Facepunch.Pool.Get<ProtoBuf.IOEntity>();
		info.msg.ioEntity.inputs = Facepunch.Pool.Get<List<ProtoBuf.IOEntity.IOConnection>>();
		info.msg.ioEntity.outputs = Facepunch.Pool.Get<List<ProtoBuf.IOEntity.IOConnection>>();
		foreach (global::IOEntity.IOSlot ioslot in this.inputs)
		{
			ProtoBuf.IOEntity.IOConnection ioconnection = Facepunch.Pool.Get<ProtoBuf.IOEntity.IOConnection>();
			ioconnection.connectedID = ioslot.connectedTo.entityRef.uid;
			ioconnection.connectedToSlot = ioslot.connectedToSlot;
			ioconnection.niceName = ioslot.niceName;
			ioconnection.type = (int)ioslot.type;
			ioconnection.inUse = ioconnection.connectedID.IsValid;
			ioconnection.colour = (int)ioslot.wireColour;
			ioconnection.lineThickness = ioslot.lineThickness;
			ioconnection.originPosition = ioslot.originPosition;
			ioconnection.originRotation = ioslot.originRotation;
			info.msg.ioEntity.inputs.Add(ioconnection);
		}
		foreach (global::IOEntity.IOSlot ioslot2 in this.outputs)
		{
			ProtoBuf.IOEntity.IOConnection ioconnection2 = Facepunch.Pool.Get<ProtoBuf.IOEntity.IOConnection>();
			ioconnection2.connectedID = ioslot2.connectedTo.entityRef.uid;
			ioconnection2.connectedToSlot = ioslot2.connectedToSlot;
			ioconnection2.niceName = ioslot2.niceName;
			ioconnection2.type = (int)ioslot2.type;
			ioconnection2.inUse = ioconnection2.connectedID.IsValid;
			ioconnection2.colour = (int)ioslot2.wireColour;
			ioconnection2.worldSpaceRotation = ioslot2.worldSpaceLineEndRotation;
			ioconnection2.lineThickness = ioslot2.lineThickness;
			ioconnection2.originPosition = ioslot2.originPosition;
			ioconnection2.originRotation = ioslot2.originRotation;
			if (ioslot2.linePoints != null)
			{
				ioconnection2.linePointList = Facepunch.Pool.Get<List<ProtoBuf.IOEntity.IOConnection.LineVec>>();
				for (int j = 0; j < ioslot2.linePoints.Length; j++)
				{
					Vector3 v = ioslot2.linePoints[j];
					ProtoBuf.IOEntity.IOConnection.LineVec lineVec = Facepunch.Pool.Get<ProtoBuf.IOEntity.IOConnection.LineVec>();
					lineVec.vec = v;
					if (ioslot2.slackLevels.Length > j)
					{
						lineVec.vec.w = ioslot2.slackLevels[j];
					}
					ioconnection2.linePointList.Add(lineVec);
				}
			}
			if (ioslot2.slackLevels != null)
			{
				ioconnection2.slackLevels = Facepunch.Pool.Get<List<float>>();
				ioconnection2.slackLevels.AddRange(ioslot2.slackLevels);
			}
			if (ioslot2.lineAnchors != null)
			{
				ioconnection2.lineAnchorList = Facepunch.Pool.Get<List<WireLineAnchorInfo>>();
				for (int k = 0; k < ioslot2.lineAnchors.Length; k++)
				{
					if (ioslot2.lineAnchors[k].entityRef.IsValid(true))
					{
						WireLineAnchorInfo item = ioslot2.lineAnchors[k].ToInfo();
						ioconnection2.lineAnchorList.Add(item);
					}
				}
			}
			info.msg.ioEntity.outputs.Add(ioconnection2);
		}
	}

	// Token: 0x06002414 RID: 9236 RVA: 0x000E0638 File Offset: 0x000DE838
	public virtual float IOInput(global::IOEntity from, global::IOEntity.IOType inputType, float inputAmount, int slot = 0)
	{
		foreach (global::IOEntity.IOSlot ioslot in this.outputs)
		{
			if (ioslot.connectedTo.Get(true) != null)
			{
				inputAmount = ioslot.connectedTo.Get(true).IOInput(this, ioslot.type, inputAmount, ioslot.connectedToSlot);
			}
		}
		return inputAmount;
	}

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x06002415 RID: 9237 RVA: 0x000E0694 File Offset: 0x000DE894
	public virtual bool BlockFluidDraining
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06002416 RID: 9238 RVA: 0x000E0698 File Offset: 0x000DE898
	public bool Disconnect(int index, bool isInput)
	{
		if (index >= (isInput ? this.inputs.Length : this.outputs.Length))
		{
			return false;
		}
		global::IOEntity.IOSlot ioslot = isInput ? this.inputs[index] : this.outputs[index];
		if (ioslot.connectedTo.Get(true) == null)
		{
			return false;
		}
		global::IOEntity ioentity = ioslot.connectedTo.Get(true);
		global::IOEntity.IOSlot ioslot2 = isInput ? ioentity.outputs[ioslot.connectedToSlot] : ioentity.inputs[ioslot.connectedToSlot];
		if (isInput)
		{
			this.UpdateFromInput(0, index);
		}
		else if (ioentity)
		{
			ioentity.UpdateFromInput(0, ioslot.connectedToSlot);
		}
		ioslot.Clear();
		ioslot2.Clear();
		this.MarkDirtyForceUpdateOutputs();
		base.SendNetworkUpdateImmediate();
		this.RefreshIndustrialPreventBuilding();
		if (ioentity != null)
		{
			ioentity.RefreshIndustrialPreventBuilding();
		}
		if (isInput && ioentity != null)
		{
			ioentity.SendChangedToRoot(true);
		}
		else if (!isInput)
		{
			foreach (global::IOEntity.IOSlot ioslot3 in this.inputs)
			{
				if (ioslot3.mainPowerSlot && ioslot3.connectedTo.Get(true))
				{
					ioslot3.connectedTo.Get(true).SendChangedToRoot(true);
				}
			}
		}
		ioentity.SendNetworkUpdateImmediate();
		if (this.ioType == global::IOEntity.IOType.Industrial)
		{
			this.NotifyIndustrialNetworkChanged();
		}
		if (ioentity != null && ioentity.ioType == global::IOEntity.IOType.Industrial)
		{
			ioentity.NotifyIndustrialNetworkChanged();
		}
		return true;
	}

	// Token: 0x06002417 RID: 9239 RVA: 0x000E07F8 File Offset: 0x000DE9F8
	public void DisconnectAll()
	{
		for (int i = 0; i < this.inputs.Length; i++)
		{
			this.Disconnect(i, true);
		}
		for (int j = 0; j < this.outputs.Length; j++)
		{
			this.Disconnect(j, false);
		}
	}

	// Token: 0x06002418 RID: 9240 RVA: 0x000E0840 File Offset: 0x000DEA40
	public void ConnectTo(global::IOEntity entity, int outputIndex, int inputIndex)
	{
		this.ConnectTo(entity, outputIndex, inputIndex, new List<Vector3>(), new List<float>(), new global::IOEntity.LineAnchor[0], global::WireTool.WireColour.Gray);
	}

	// Token: 0x06002419 RID: 9241 RVA: 0x000E085C File Offset: 0x000DEA5C
	public void ConnectTo(global::IOEntity entity, int outputIndex, int inputIndex, List<Vector3> points, List<float> slackLevels, global::IOEntity.LineAnchor[] lineAnchors, global::WireTool.WireColour colour = global::WireTool.WireColour.Gray)
	{
		global::IOEntity.IOSlot ioslot = entity.inputs[inputIndex];
		ioslot.connectedTo.Set(this);
		ioslot.connectedToSlot = outputIndex;
		ioslot.wireColour = colour;
		ioslot.connectedTo.Init();
		global::IOEntity.IOSlot ioslot2 = this.outputs[outputIndex];
		ioslot2.connectedTo.Set(entity);
		ioslot2.connectedToSlot = inputIndex;
		ioslot2.linePoints = points.ToArray();
		ioslot2.slackLevels = slackLevels.ToArray();
		ioslot2.lineAnchors = lineAnchors;
		ioslot2.wireColour = colour;
		ioslot2.connectedTo.Init();
		ioslot2.worldSpaceLineEndRotation = entity.transform.TransformDirection(entity.inputs[inputIndex].handleDirection);
		ioslot2.originPosition = base.transform.position;
		ioslot2.originRotation = base.transform.rotation.eulerAngles;
		this.MarkDirtyForceUpdateOutputs();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		entity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		this.SendChangedToRoot(true);
		this.RefreshIndustrialPreventBuilding();
	}

	// Token: 0x0600241A RID: 9242 RVA: 0x000E0950 File Offset: 0x000DEB50
	public void FindContainerSource(List<global::IOEntity.ContainerInputOutput> found, int depth, bool input, List<global::IOEntity> ignoreList, int parentId = -1, int stackSize = 0)
	{
		global::IOEntity.<>c__DisplayClass114_0 CS$<>8__locals1;
		CS$<>8__locals1.found = found;
		if (depth <= 0 || CS$<>8__locals1.found.Count >= 32)
		{
			return;
		}
		int num = 0;
		int num2 = 1;
		if (!input)
		{
			num2 = 0;
			global::IOEntity.IOSlot[] array = this.outputs;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].type == global::IOEntity.IOType.Industrial)
				{
					num2++;
				}
			}
		}
		List<int> list = Facepunch.Pool.Get<List<int>>();
		foreach (global::IOEntity.IOSlot ioslot in input ? this.inputs : this.outputs)
		{
			num++;
			if (ioslot.type == global::IOEntity.IOType.Industrial)
			{
				global::IOEntity ioentity = ioslot.connectedTo.Get(base.isServer);
				if (ioentity != null && !ignoreList.Contains(ioentity))
				{
					int num3 = -1;
					global::IIndustrialStorage industrialStorage = ioentity as global::IIndustrialStorage;
					if (industrialStorage != null)
					{
						num = ioslot.connectedToSlot;
						if (global::IOEntity.<FindContainerSource>g__GetExistingCount|114_0(industrialStorage, ref CS$<>8__locals1) < 2)
						{
							CS$<>8__locals1.found.Add(new global::IOEntity.ContainerInputOutput
							{
								SlotIndex = num,
								Storage = industrialStorage,
								ParentStorage = parentId,
								MaxStackSize = stackSize / num2
							});
							num3 = CS$<>8__locals1.found.Count - 1;
							list.Add(num3);
						}
					}
					else
					{
						ignoreList.Add(ioentity);
					}
					if ((!(ioentity is global::IIndustrialStorage) || ioentity is global::IndustrialStorageAdaptor) && !(ioentity is global::IndustrialConveyor) && ioentity != null)
					{
						ioentity.FindContainerSource(CS$<>8__locals1.found, depth - 1, input, ignoreList, (num3 == -1) ? parentId : num3, stackSize / num2);
					}
				}
			}
		}
		int count = list.Count;
		foreach (int index in list)
		{
			global::IOEntity.ContainerInputOutput value = CS$<>8__locals1.found[index];
			value.IndustrialSiblingCount = count;
			CS$<>8__locals1.found[index] = value;
		}
		Facepunch.Pool.FreeUnmanaged<int>(ref list);
	}

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x0600241B RID: 9243 RVA: 0x000E0B60 File Offset: 0x000DED60
	protected virtual float LiquidPassthroughGravityThreshold
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x0600241C RID: 9244 RVA: 0x000E0B68 File Offset: 0x000DED68
	protected virtual bool DisregardGravityRestrictionsOnLiquid
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600241D RID: 9245 RVA: 0x000E0B6C File Offset: 0x000DED6C
	public virtual bool AllowLiquidPassthrough(global::IOEntity fromSource, Vector3 sourceWorldPosition, bool forPlacement = false)
	{
		if (fromSource.DisregardGravityRestrictionsOnLiquid || this.DisregardGravityRestrictionsOnLiquid)
		{
			return true;
		}
		if (this.inputs.Length == 0)
		{
			return false;
		}
		Vector3 vector = base.transform.TransformPoint(this.inputs[0].handlePosition);
		float num = sourceWorldPosition.y - vector.y;
		return num > 0f || Mathf.Abs(num) < this.LiquidPassthroughGravityThreshold;
	}

	// Token: 0x0600241E RID: 9246 RVA: 0x000E0BD8 File Offset: 0x000DEDD8
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.ioEntity == null)
		{
			return;
		}
		if (!info.fromDisk && info.msg.ioEntity.inputs != null)
		{
			int count = info.msg.ioEntity.inputs.Count;
			if (this.inputs.Length != count)
			{
				this.inputs = new global::IOEntity.IOSlot[count];
			}
			for (int i = 0; i < count; i++)
			{
				if (this.inputs[i] == null)
				{
					this.inputs[i] = new global::IOEntity.IOSlot();
				}
				ProtoBuf.IOEntity.IOConnection ioconnection = info.msg.ioEntity.inputs[i];
				this.inputs[i].connectedTo = new global::IOEntity.IORef();
				this.inputs[i].connectedTo.entityRef.uid = ioconnection.connectedID;
				if (base.isClient)
				{
					this.inputs[i].connectedTo.InitClient();
				}
				this.inputs[i].connectedToSlot = ioconnection.connectedToSlot;
				this.inputs[i].niceName = ioconnection.niceName;
				this.inputs[i].type = (global::IOEntity.IOType)ioconnection.type;
				this.inputs[i].wireColour = (global::WireTool.WireColour)ioconnection.colour;
				this.inputs[i].lineThickness = ioconnection.lineThickness;
				this.inputs[i].originPosition = ioconnection.originPosition;
				this.inputs[i].originRotation = ioconnection.originRotation;
			}
		}
		if (info.msg.ioEntity.outputs != null)
		{
			int count2 = info.msg.ioEntity.outputs.Count;
			if (this.outputs.Length != count2 && count2 > 0)
			{
				global::IOEntity.IOSlot[] array = this.outputs;
				this.outputs = new global::IOEntity.IOSlot[count2];
				for (int j = 0; j < array.Length; j++)
				{
					if (j < count2)
					{
						this.outputs[j] = array[j];
					}
				}
			}
			for (int k = 0; k < count2; k++)
			{
				if (this.outputs[k] == null)
				{
					this.outputs[k] = new global::IOEntity.IOSlot();
				}
				ProtoBuf.IOEntity.IOConnection ioconnection2 = info.msg.ioEntity.outputs[k];
				if (ioconnection2.linePointList == null || ioconnection2.linePointList.Count == 0 || !ioconnection2.connectedID.IsValid)
				{
					this.outputs[k].Clear();
				}
				this.outputs[k].connectedTo = new global::IOEntity.IORef();
				this.outputs[k].connectedTo.entityRef.uid = ioconnection2.connectedID;
				if (base.isClient)
				{
					this.outputs[k].connectedTo.InitClient();
				}
				this.outputs[k].connectedToSlot = ioconnection2.connectedToSlot;
				this.outputs[k].niceName = ioconnection2.niceName;
				this.outputs[k].type = (global::IOEntity.IOType)ioconnection2.type;
				this.outputs[k].wireColour = (global::WireTool.WireColour)ioconnection2.colour;
				this.outputs[k].worldSpaceLineEndRotation = ioconnection2.worldSpaceRotation;
				this.outputs[k].lineThickness = ioconnection2.lineThickness;
				this.outputs[k].originPosition = (info.fromCopy ? base.transform.position : ioconnection2.originPosition);
				this.outputs[k].originRotation = (info.fromCopy ? base.transform.rotation.eulerAngles : ioconnection2.originRotation);
				if (info.fromDisk || base.isClient)
				{
					List<ProtoBuf.IOEntity.IOConnection.LineVec> list = ioconnection2.linePointList ?? new List<ProtoBuf.IOEntity.IOConnection.LineVec>();
					if (this.outputs[k].linePoints == null || this.outputs[k].linePoints.Length != list.Count)
					{
						this.outputs[k].linePoints = new Vector3[list.Count];
					}
					if (this.outputs[k].slackLevels == null || this.outputs[k].slackLevels.Length != list.Count)
					{
						this.outputs[k].slackLevels = new float[list.Count];
					}
					for (int l = 0; l < list.Count; l++)
					{
						this.outputs[k].linePoints[l] = list[l].vec;
						this.outputs[k].slackLevels[l] = list[l].vec.w;
					}
					List<WireLineAnchorInfo> list2 = ioconnection2.lineAnchorList ?? new List<WireLineAnchorInfo>();
					if (this.outputs[k].lineAnchors == null || this.outputs[k].lineAnchors.Length != list2.Count)
					{
						this.outputs[k].lineAnchors = new global::IOEntity.LineAnchor[list2.Count];
					}
					for (int m = 0; m < list2.Count; m++)
					{
						WireLineAnchorInfo wireLineAnchorInfo = list2[m];
						if (wireLineAnchorInfo.parentID.IsValid)
						{
							global::IOEntity.LineAnchor lineAnchor = new global::IOEntity.LineAnchor(wireLineAnchorInfo);
							this.outputs[k].lineAnchors[m] = lineAnchor;
						}
					}
				}
			}
		}
		this.RefreshIndustrialPreventBuilding();
	}

	// Token: 0x0600241F RID: 9247 RVA: 0x000E1128 File Offset: 0x000DF328
	public int GetConnectedInputCount()
	{
		int num = 0;
		global::IOEntity.IOSlot[] array = this.inputs;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].connectedTo.Get(base.isServer) != null)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06002420 RID: 9248 RVA: 0x000E116C File Offset: 0x000DF36C
	public int GetConnectedOutputCount()
	{
		int num = 0;
		global::IOEntity.IOSlot[] array = this.outputs;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].connectedTo.Get(base.isServer) != null)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06002421 RID: 9249 RVA: 0x000E11B0 File Offset: 0x000DF3B0
	public bool HasConnections()
	{
		return this.GetConnectedInputCount() > 0 || this.GetConnectedOutputCount() > 0;
	}

	// Token: 0x06002422 RID: 9250 RVA: 0x000E11C8 File Offset: 0x000DF3C8
	public override void DestroyShared()
	{
		base.DestroyShared();
		this.ClearIndustrialPreventBuilding();
	}

	// Token: 0x06002423 RID: 9251 RVA: 0x000E11D8 File Offset: 0x000DF3D8
	public void RefreshIndustrialPreventBuilding()
	{
		this.ClearIndustrialPreventBuilding();
		Matrix4x4 localToWorldMatrix = base.transform.localToWorldMatrix;
		for (int i = 0; i < this.outputs.Length; i++)
		{
			global::IOEntity.IOSlot ioslot = this.outputs[i];
			if (ioslot.type == global::IOEntity.IOType.Industrial && ioslot.linePoints != null && ioslot.linePoints.Length > 1)
			{
				Vector3 b = localToWorldMatrix.MultiplyPoint3x4(ioslot.linePoints[0]);
				for (int j = 1; j < ioslot.linePoints.Length; j++)
				{
					Vector3 vector = localToWorldMatrix.MultiplyPoint3x4(ioslot.linePoints[j]);
					Vector3 pos = Vector3.Lerp(vector, b, 0.5f);
					float num = Vector3.Distance(vector, b);
					Quaternion rot = ((vector - b).normalized != Vector3.zero) ? Quaternion.LookRotation((vector - b).normalized) : Quaternion.identity;
					GameObject gameObject = base.gameManager.CreatePrefab("assets/prefabs/misc/ioentitypreventbuilding.prefab", pos, rot, true);
					gameObject.transform.SetParent(base.transform);
					CapsuleCollider capsuleCollider;
					if (gameObject.TryGetComponent<CapsuleCollider>(out capsuleCollider))
					{
						capsuleCollider.height = num + capsuleCollider.radius;
						this.spawnedColliders.Add(capsuleCollider);
					}
					global::ColliderInfo_Pipe colliderInfo_Pipe;
					if (gameObject.TryGetComponent<global::ColliderInfo_Pipe>(out colliderInfo_Pipe))
					{
						colliderInfo_Pipe.OutputSlotIndex = i;
						colliderInfo_Pipe.ParentEntity = this;
					}
					b = vector;
				}
			}
		}
	}

	// Token: 0x06002424 RID: 9252 RVA: 0x000E1344 File Offset: 0x000DF544
	private void ClearIndustrialPreventBuilding()
	{
		foreach (Collider collider in this.spawnedColliders)
		{
			base.gameManager.Retire(collider.gameObject);
		}
		this.spawnedColliders.Clear();
	}

	// Token: 0x06002427 RID: 9255 RVA: 0x000E14E8 File Offset: 0x000DF6E8
	[CompilerGenerated]
	internal static int <FindContainerSource>g__GetExistingCount|114_0(global::IIndustrialStorage storage, ref global::IOEntity.<>c__DisplayClass114_0 A_1)
	{
		int num = 0;
		using (List<global::IOEntity.ContainerInputOutput>.Enumerator enumerator = A_1.found.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Storage == storage)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x0400127C RID: 4732
	[Header("IOEntity")]
	public Transform debugOrigin;

	// Token: 0x0400127D RID: 4733
	[global::ItemSelector]
	public global::ItemDefinition sourceItem;

	// Token: 0x0400127E RID: 4734
	[NonSerialized]
	public int lastResetIndex;

	// Token: 0x0400127F RID: 4735
	[ServerVar]
	[Help("How many milliseconds to budget for processing high priority electric io entities per server frame (monuments)")]
	public static float frameBudgetElectricHighPriorityMs = 1f;

	// Token: 0x04001280 RID: 4736
	[ServerVar]
	[Help("How many milliseconds to budget for processing low priority io entities per server frame (player placed)")]
	public static float frameBudgetElectricLowPriorityMs = 0.5f;

	// Token: 0x04001281 RID: 4737
	[ServerVar]
	[Help("How many milliseconds to budget for processing fluid io entities per server frame")]
	public static float frameBudgetFluidMs = 0.25f;

	// Token: 0x04001282 RID: 4738
	[ServerVar]
	[Help("How many milliseconds to budget for processing kinetic io entities per server frame (monuments)")]
	public static float frameBudgetKineticMs = 1f;

	// Token: 0x04001283 RID: 4739
	[ServerVar]
	[Help("How many milliseconds to budget for processing generic io entities per server frame (unused for now)")]
	public static float frameBudgetGenericMs = 1f;

	// Token: 0x04001284 RID: 4740
	[ServerVar]
	[Help("How many milliseconds to budget for processing industrial entities per server frame")]
	public static float frameBudgetIndustrialMs = 0.25f;

	// Token: 0x04001285 RID: 4741
	[ServerVar]
	public static float responsetime = 0.1f;

	// Token: 0x04001286 RID: 4742
	[ServerVar]
	public static int backtracking = 8;

	// Token: 0x04001287 RID: 4743
	[ServerVar(Help = "Print out what is taking so long in the IO frame budget")]
	public static bool debugBudget = false;

	// Token: 0x04001288 RID: 4744
	[ServerVar(Help = "Ignore frames with a lower ms than this while debugBudget is active")]
	public static float debugBudgetThreshold = 2f;

	// Token: 0x04001289 RID: 4745
	private static bool _infinitePower = false;

	// Token: 0x0400128A RID: 4746
	public const global::BaseEntity.Flags Flag_ShortCircuit = global::BaseEntity.Flags.Reserved7;

	// Token: 0x0400128B RID: 4747
	public const global::BaseEntity.Flags Flag_HasPower = global::BaseEntity.Flags.Reserved8;

	// Token: 0x0400128C RID: 4748
	public global::IOEntity.IOSlot[] inputs;

	// Token: 0x0400128D RID: 4749
	public global::IOEntity.IOSlot[] outputs;

	// Token: 0x0400128E RID: 4750
	public global::IOEntity.IOType ioType;

	// Token: 0x0400128F RID: 4751
	public static Dictionary<global::IOEntity.QueueType, Queue<global::IOEntity>> _processQueues = new Dictionary<global::IOEntity.QueueType, Queue<global::IOEntity>>
	{
		{
			global::IOEntity.QueueType.ElectricHighPriority,
			new Queue<global::IOEntity>()
		},
		{
			global::IOEntity.QueueType.ElectricLowPriority,
			new Queue<global::IOEntity>()
		},
		{
			global::IOEntity.QueueType.Fluidic,
			new Queue<global::IOEntity>()
		},
		{
			global::IOEntity.QueueType.Kinetic,
			new Queue<global::IOEntity>()
		},
		{
			global::IOEntity.QueueType.Generic,
			new Queue<global::IOEntity>()
		},
		{
			global::IOEntity.QueueType.Industrial,
			new Queue<global::IOEntity>()
		}
	};

	// Token: 0x04001290 RID: 4752
	public static Dictionary<global::IOEntity.QueueType, string> _processQueueProfilerString = new Dictionary<global::IOEntity.QueueType, string>
	{
		{
			global::IOEntity.QueueType.ElectricHighPriority,
			"HighPriorityElectric"
		},
		{
			global::IOEntity.QueueType.ElectricLowPriority,
			"LowPriorityElectric"
		},
		{
			global::IOEntity.QueueType.Fluidic,
			"Fluid"
		},
		{
			global::IOEntity.QueueType.Kinetic,
			"Kinetic"
		},
		{
			global::IOEntity.QueueType.Generic,
			"Generic"
		},
		{
			global::IOEntity.QueueType.Industrial,
			"Industrial"
		}
	};

	// Token: 0x04001291 RID: 4753
	private static List<global::IOEntity.FrameTiming> timings = new List<global::IOEntity.FrameTiming>();

	// Token: 0x04001292 RID: 4754
	public int cachedOutputsUsed;

	// Token: 0x04001293 RID: 4755
	public int lastPassthroughEnergy = -1;

	// Token: 0x04001294 RID: 4756
	public int lastEnergy;

	// Token: 0x04001295 RID: 4757
	public int currentEnergy;

	// Token: 0x04001296 RID: 4758
	private int changedCount;

	// Token: 0x04001297 RID: 4759
	private float lastChangeTime;

	// Token: 0x04001298 RID: 4760
	public float lastUpdateTime;

	// Token: 0x04001299 RID: 4761
	public int lastUpdateBlockedFrame;

	// Token: 0x0400129A RID: 4762
	public bool ensureOutputsUpdated;

	// Token: 0x0400129B RID: 4763
	public const int MaxContainerSourceCount = 32;

	// Token: 0x0400129C RID: 4764
	private List<Collider> spawnedColliders = new List<Collider>();

	// Token: 0x02000219 RID: 537
	public enum IOType
	{
		// Token: 0x0400129E RID: 4766
		Electric,
		// Token: 0x0400129F RID: 4767
		Fluidic,
		// Token: 0x040012A0 RID: 4768
		Kinetic,
		// Token: 0x040012A1 RID: 4769
		Generic,
		// Token: 0x040012A2 RID: 4770
		Industrial
	}

	// Token: 0x0200021A RID: 538
	public enum QueueType
	{
		// Token: 0x040012A4 RID: 4772
		ElectricLowPriority,
		// Token: 0x040012A5 RID: 4773
		ElectricHighPriority,
		// Token: 0x040012A6 RID: 4774
		Fluidic,
		// Token: 0x040012A7 RID: 4775
		Kinetic,
		// Token: 0x040012A8 RID: 4776
		Generic,
		// Token: 0x040012A9 RID: 4777
		Industrial
	}

	// Token: 0x0200021B RID: 539
	[Serializable]
	public class IORef
	{
		// Token: 0x06002428 RID: 9256 RVA: 0x000E1544 File Offset: 0x000DF744
		public void Init()
		{
			if (this.ioEnt != null && !this.entityRef.IsValid(true))
			{
				this.entityRef.Set(this.ioEnt);
			}
			if (this.entityRef.IsValid(true))
			{
				this.ioEnt = this.entityRef.Get(true).GetComponent<global::IOEntity>();
			}
		}

		// Token: 0x06002429 RID: 9257 RVA: 0x000E15A4 File Offset: 0x000DF7A4
		public void InitClient()
		{
			if (this.entityRef.IsValid(false) && this.ioEnt == null)
			{
				this.ioEnt = this.entityRef.Get(false).GetComponent<global::IOEntity>();
			}
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x000E15DC File Offset: 0x000DF7DC
		public global::IOEntity Get(bool isServer = true)
		{
			if (this.ioEnt == null && this.entityRef.IsValid(isServer))
			{
				this.ioEnt = (this.entityRef.Get(isServer) as global::IOEntity);
			}
			return this.ioEnt;
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x000E1618 File Offset: 0x000DF818
		public void Clear()
		{
			global::IOEntity obj = this.ioEnt;
			this.ioEnt = null;
			this.entityRef.Set(null);
			Interface.CallHook("OnIORefCleared", this, obj);
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x000E164C File Offset: 0x000DF84C
		public void Set(global::IOEntity newIOEnt)
		{
			this.entityRef.Set(newIOEnt);
		}

		// Token: 0x040012AA RID: 4778
		public global::EntityRef entityRef;

		// Token: 0x040012AB RID: 4779
		public global::IOEntity ioEnt;
	}

	// Token: 0x0200021C RID: 540
	[Serializable]
	public class IOSlot
	{
		// Token: 0x0600242E RID: 9262 RVA: 0x000E1664 File Offset: 0x000DF864
		public void Clear()
		{
			if (this.connectedTo == null)
			{
				this.connectedTo = new global::IOEntity.IORef();
			}
			else
			{
				this.connectedTo.Clear();
			}
			this.connectedToSlot = 0;
			this.linePoints = null;
			this.lineAnchors = null;
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x000E169C File Offset: 0x000DF89C
		public void Preserve(ref global::SprayCan.IOPreserveInfo target)
		{
			target.connectedTo = this.connectedTo.Get(true);
			target.connectedToSlot = this.connectedToSlot;
			target.linePoints = this.linePoints;
			target.slackLevels = this.slackLevels;
			target.lineAnchors = this.lineAnchors;
			target.worldSpaceLineEndRotation = this.worldSpaceLineEndRotation;
			target.originPosition = this.originPosition;
			target.originRotation = this.originRotation;
			target.wireColour = this.wireColour;
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x000E171C File Offset: 0x000DF91C
		public void Restore(global::SprayCan.IOPreserveInfo from)
		{
			this.connectedTo.Set(from.connectedTo);
			this.connectedToSlot = from.connectedToSlot;
			this.linePoints = from.linePoints;
			this.slackLevels = from.slackLevels;
			this.lineAnchors = from.lineAnchors;
			this.worldSpaceLineEndRotation = from.worldSpaceLineEndRotation;
			this.originPosition = from.originPosition;
			this.originRotation = from.originRotation;
			this.wireColour = from.wireColour;
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x000E179C File Offset: 0x000DF99C
		public bool IsConnected()
		{
			return this.connectedTo.Get(true) != null;
		}

		// Token: 0x040012AC RID: 4780
		public string niceName;

		// Token: 0x040012AD RID: 4781
		public global::IOEntity.IOType type;

		// Token: 0x040012AE RID: 4782
		public global::IOEntity.IORef connectedTo;

		// Token: 0x040012AF RID: 4783
		public int connectedToSlot;

		// Token: 0x040012B0 RID: 4784
		public global::IOHandlePriority importance;

		// Token: 0x040012B1 RID: 4785
		public float ArrowOffset;

		// Token: 0x040012B2 RID: 4786
		public Vector3[] linePoints;

		// Token: 0x040012B3 RID: 4787
		public global::IOEntity.LineAnchor[] lineAnchors;

		// Token: 0x040012B4 RID: 4788
		public float[] slackLevels;

		// Token: 0x040012B5 RID: 4789
		public Vector3 worldSpaceLineEndRotation;

		// Token: 0x040012B6 RID: 4790
		[HideInInspector]
		public Vector3 originPosition;

		// Token: 0x040012B7 RID: 4791
		[HideInInspector]
		public Vector3 originRotation;

		// Token: 0x040012B8 RID: 4792
		public global::ClientIOLine line;

		// Token: 0x040012B9 RID: 4793
		public Vector3 handlePosition;

		// Token: 0x040012BA RID: 4794
		public Vector3 handleDirection;

		// Token: 0x040012BB RID: 4795
		public bool rootConnectionsOnly;

		// Token: 0x040012BC RID: 4796
		public bool mainPowerSlot;

		// Token: 0x040012BD RID: 4797
		public global::WireTool.WireColour wireColour;

		// Token: 0x040012BE RID: 4798
		public float lineThickness;
	}

	// Token: 0x0200021D RID: 541
	private struct FrameTiming
	{
		// Token: 0x040012BF RID: 4799
		public string PrefabName;

		// Token: 0x040012C0 RID: 4800
		public double Time;
	}

	// Token: 0x0200021E RID: 542
	public struct LineAnchor
	{
		// Token: 0x06002433 RID: 9267 RVA: 0x000E17B8 File Offset: 0x000DF9B8
		public LineAnchor(WireLineAnchorInfo info)
		{
			this.entityRef = new global::EntityRef<global::Door>(info.parentID);
			this.boneName = info.boneName;
			this.index = (int)info.index;
			this.position = info.position;
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x000E17F0 File Offset: 0x000DF9F0
		public WireLineAnchorInfo ToInfo()
		{
			return new WireLineAnchorInfo
			{
				parentID = this.entityRef.Get(true).net.ID,
				boneName = this.boneName,
				index = (long)this.index,
				position = this.position
			};
		}

		// Token: 0x040012C1 RID: 4801
		public global::EntityRef<global::Door> entityRef;

		// Token: 0x040012C2 RID: 4802
		public string boneName;

		// Token: 0x040012C3 RID: 4803
		public int index;

		// Token: 0x040012C4 RID: 4804
		public Vector3 position;
	}

	// Token: 0x0200021F RID: 543
	public struct ContainerInputOutput : IEquatable<global::IOEntity.ContainerInputOutput>
	{
		// Token: 0x06002435 RID: 9269 RVA: 0x000E1844 File Offset: 0x000DFA44
		public bool Equals(global::IOEntity.ContainerInputOutput other)
		{
			return object.Equals(this.Storage, other.Storage) && this.SlotIndex == other.SlotIndex && this.MaxStackSize == other.MaxStackSize && this.ParentStorage == other.ParentStorage && this.IndustrialSiblingCount == other.IndustrialSiblingCount;
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x000E18A0 File Offset: 0x000DFAA0
		public override bool Equals(object obj)
		{
			if (obj is global::IOEntity.ContainerInputOutput)
			{
				global::IOEntity.ContainerInputOutput other = (global::IOEntity.ContainerInputOutput)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x000E18C8 File Offset: 0x000DFAC8
		public override int GetHashCode()
		{
			return HashCode.Combine<global::IIndustrialStorage, int, int, int, int>(this.Storage, this.SlotIndex, this.MaxStackSize, this.ParentStorage, this.IndustrialSiblingCount);
		}

		// Token: 0x040012C5 RID: 4805
		public global::IIndustrialStorage Storage;

		// Token: 0x040012C6 RID: 4806
		public int SlotIndex;

		// Token: 0x040012C7 RID: 4807
		public int MaxStackSize;

		// Token: 0x040012C8 RID: 4808
		public int ParentStorage;

		// Token: 0x040012C9 RID: 4809
		public int IndustrialSiblingCount;
	}
}
