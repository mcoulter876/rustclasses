using System;
using System.Collections.Generic;
using System.Linq;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000318 RID: 792
public class WireTool : global::HeldEntity
{
	// Token: 0x060032CF RID: 13007 RVA: 0x00146624 File Offset: 0x00144824
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("WireTool.OnRpcMessage", 0))
		{
			if (rpc == 2571821359U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_MakeConnection ");
				}
				using (TimeWarning.New("RPC_MakeConnection", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(2571821359U, "RPC_MakeConnection", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(2571821359U, "RPC_MakeConnection", this, player, false))
						{
							return true;
						}
						long position = msg.read.Position;
						using (WireConnectionMessage wireConnectionMessage = msg.read.Proto<WireConnectionMessage>(null))
						{
							using (List<Vector3>.Enumerator enumerator = wireConnectionMessage.linePoints.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									if (!global::BaseEntity.RPC_Server.InputValidation.Test(enumerator.Current))
									{
										return true;
									}
								}
							}
							using (List<WireLineAnchorInfo>.Enumerator enumerator2 = wireConnectionMessage.lineAnchors.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									if (!global::BaseEntity.RPC_Server.InputValidation.Test(enumerator2.Current.position))
									{
										return true;
									}
								}
							}
							using (List<float>.Enumerator enumerator3 = wireConnectionMessage.slackLevels.GetEnumerator())
							{
								while (enumerator3.MoveNext())
								{
									if (!global::BaseEntity.RPC_Server.InputValidation.Test(enumerator3.Current))
									{
										return true;
									}
								}
							}
							msg.read.Position = position;
							if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(2571821359U, "RPC_MakeConnection", this, player))
							{
								return true;
							}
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
							this.RPC_MakeConnection(rpc2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RPC_MakeConnection", true);
					}
				}
				return true;
			}
			if (rpc == 986119119U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RequestChangeColor ");
				}
				using (TimeWarning.New("RPC_RequestChangeColor", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(986119119U, "RPC_RequestChangeColor", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(986119119U, "RPC_RequestChangeColor", this, player, false))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(986119119U, "RPC_RequestChangeColor", this, player))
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
							this.RPC_RequestChangeColor(msg2);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in RPC_RequestChangeColor", true);
					}
				}
				return true;
			}
			if (rpc == 1514179840U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_RequestClear ");
				}
				using (TimeWarning.New("RPC_RequestClear", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(1514179840U, "RPC_RequestClear", this, player, 5UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1514179840U, "RPC_RequestClear", this, player, false))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(1514179840U, "RPC_RequestClear", this, player))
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
							this.RPC_RequestClear(msg3);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in RPC_RequestClear", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x170003A1 RID: 929
	// (get) Token: 0x060032D0 RID: 13008 RVA: 0x00146C9C File Offset: 0x00144E9C
	private bool CanChangeColours
	{
		get
		{
			global::IOEntity.IOType iotype = this.wireType;
			return iotype == global::IOEntity.IOType.Electric || iotype == global::IOEntity.IOType.Fluidic || iotype == global::IOEntity.IOType.Industrial;
		}
	}

	// Token: 0x060032D1 RID: 13009 RVA: 0x00146CC4 File Offset: 0x00144EC4
	public float GetMaxWireLength(global::BasePlayer forPlayer)
	{
		if (forPlayer == null || !forPlayer.IsInCreativeMode || !ConVar.Creative.unlimitedIo)
		{
			return 30f;
		}
		return 200f;
	}

	// Token: 0x060032D2 RID: 13010 RVA: 0x00146CEC File Offset: 0x00144EEC
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.InputValidation(new Type[]
	{
		typeof(WireConnectionMessage)
	})]
	public void RPC_MakeConnection(global::BaseEntity.RPCMessage rpc)
	{
		global::BasePlayer player = rpc.player;
		if (!global::WireTool.CanPlayerUseWires(player, false, 1f))
		{
			return;
		}
		WireConnectionMessage wireConnectionMessage = rpc.read.Proto<WireConnectionMessage>(null);
		List<Vector3> linePoints = wireConnectionMessage.linePoints;
		int inputIndex = wireConnectionMessage.inputIndex;
		int outputIndex = wireConnectionMessage.outputIndex;
		global::IOEntity ioentity = new global::EntityRef<global::IOEntity>(wireConnectionMessage.inputID).Get(true);
		global::IOEntity ioentity2 = new global::EntityRef<global::IOEntity>(wireConnectionMessage.outputID).Get(true);
		if (ioentity == null || ioentity2 == null)
		{
			return;
		}
		if (!this.ValidateLine(linePoints, ioentity, ioentity2, player, outputIndex))
		{
			return;
		}
		if (inputIndex >= ioentity.inputs.Length)
		{
			return;
		}
		if (outputIndex >= ioentity2.outputs.Length)
		{
			return;
		}
		if (ioentity.inputs[inputIndex].connectedTo.Get(true) != null)
		{
			return;
		}
		if (ioentity2.outputs[outputIndex].connectedTo.Get(true) != null)
		{
			return;
		}
		if (ioentity.inputs[inputIndex].rootConnectionsOnly && !ioentity2.IsRootEntity())
		{
			return;
		}
		if (!global::WireTool.CanModifyEntity(player, ioentity))
		{
			return;
		}
		if (!global::WireTool.CanModifyEntity(player, ioentity2))
		{
			return;
		}
		List<float> slackLevels = wireConnectionMessage.slackLevels;
		if (slackLevels.Count != linePoints.Count)
		{
			return;
		}
		for (int i = 0; i < slackLevels.Count; i++)
		{
			if (slackLevels[i] < 0f || slackLevels[i] > 2f)
			{
				return;
			}
		}
		global::IOEntity.LineAnchor[] array = new global::IOEntity.LineAnchor[wireConnectionMessage.lineAnchors.Count];
		if (!this.ValidateLineAnchors(ioentity, wireConnectionMessage.lineAnchors, array, linePoints, player))
		{
			return;
		}
		global::WireTool.WireColour wireColour = this.IntToColour(wireConnectionMessage.wireColor);
		if (Interface.CallHook("OnWireConnect", player, ioentity, inputIndex, ioentity2, outputIndex, wireConnectionMessage.linePoints, slackLevels) != null)
		{
			return;
		}
		if (wireColour == global::WireTool.WireColour.Invisible && !player.IsInCreativeMode)
		{
			wireColour = this.DefaultColor;
		}
		ioentity2.ConnectTo(ioentity, outputIndex, inputIndex, linePoints, slackLevels, array, wireColour);
		if (this.wireType == global::IOEntity.IOType.Industrial)
		{
			ioentity.NotifyIndustrialNetworkChanged();
			ioentity2.NotifyIndustrialNetworkChanged();
		}
	}

	// Token: 0x060032D3 RID: 13011 RVA: 0x00146EF8 File Offset: 0x001450F8
	private bool ValidateLineAnchors(global::IOEntity ioEnt, List<WireLineAnchorInfo> lineAnchors, global::IOEntity.LineAnchor[] receivedAnchors, List<Vector3> linePoints, global::BasePlayer ply)
	{
		for (int i = 0; i < lineAnchors.Count; i++)
		{
			WireLineAnchorInfo wireLineAnchorInfo = lineAnchors[i];
			if (wireLineAnchorInfo.index < 0L || wireLineAnchorInfo.index >= (long)linePoints.Count)
			{
				return false;
			}
			global::EntityRef<global::Door> entityRef = new global::EntityRef<global::Door>(wireLineAnchorInfo.parentID);
			global::Door door = entityRef.Get(true);
			if (door == null || door.model == null)
			{
				return false;
			}
			float num = 35f;
			if (Vector3.Distance(door.transform.position, ioEnt.transform.position) > num)
			{
				return false;
			}
			Transform transform;
			if (string.IsNullOrEmpty(wireLineAnchorInfo.boneName) || !door.model.HasBone(wireLineAnchorInfo.boneName, out transform))
			{
				return false;
			}
			Vector3 position = transform.TransformPoint(wireLineAnchorInfo.position);
			Vector3 point = door.transform.InverseTransformPoint(position);
			Bounds bounds = door.bounds;
			bounds.Expand(0.25f);
			if (!bounds.Contains(point))
			{
				return false;
			}
			receivedAnchors[i].entityRef = entityRef;
			receivedAnchors[i].boneName = wireLineAnchorInfo.boneName;
			receivedAnchors[i].index = (int)wireLineAnchorInfo.index;
			receivedAnchors[i].position = wireLineAnchorInfo.position;
		}
		return true;
	}

	// Token: 0x060032D4 RID: 13012 RVA: 0x00147040 File Offset: 0x00145240
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	public void RPC_RequestClear(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!global::WireTool.CanPlayerUseWires(player, false, 1f))
		{
			return;
		}
		NetworkableId uid = msg.read.EntityID();
		int num = msg.read.Int32();
		bool flag = msg.read.Bit();
		bool flag2 = msg.read.Bit();
		global::IOEntity ioentity = global::BaseNetworkable.serverEntities.Find(uid) as global::IOEntity;
		if (ioentity == null)
		{
			return;
		}
		WireReconnectMessage wireReconnectMessage = Facepunch.Pool.Get<WireReconnectMessage>();
		if (flag2)
		{
			global::IOEntity.IOSlot ioslot = (flag ? ioentity.inputs : ioentity.outputs)[num];
			global::IOEntity ioentity2 = ioslot.connectedTo.Get(true);
			if (ioentity2 == null)
			{
				return;
			}
			global::IOEntity.IOSlot ioslot2 = (flag ? ioentity2.outputs : ioentity2.inputs)[ioslot.connectedToSlot];
			wireReconnectMessage.isInput = !flag;
			wireReconnectMessage.slotIndex = ioslot.connectedToSlot;
			wireReconnectMessage.entityId = ioslot.connectedTo.Get(true).net.ID;
			wireReconnectMessage.wireColor = (int)ioslot.wireColour;
			wireReconnectMessage.linePoints = Facepunch.Pool.Get<List<Vector3>>();
			wireReconnectMessage.slackLevels = Facepunch.Pool.Get<List<float>>();
			wireReconnectMessage.lineAnchors = Facepunch.Pool.Get<List<WireLineAnchorInfo>>();
			global::IOEntity ioentity3 = ioentity;
			Vector3[] array = ioslot.linePoints;
			global::IOEntity.IOSlot ioslot3 = ioslot;
			if (array == null || array.Length == 0)
			{
				ioentity3 = ioentity2;
				array = ioslot2.linePoints;
				ioslot3 = ioslot2;
			}
			if (array == null)
			{
				array = Array.Empty<Vector3>();
			}
			bool flag3 = ioentity3 != ioentity;
			if (ioentity == ioentity3 && flag)
			{
				flag3 = true;
			}
			wireReconnectMessage.linePoints.AddRange(array);
			float[] slackLevels = ioslot.slackLevels;
			if (slackLevels == null || slackLevels.Length == 0)
			{
				slackLevels = ioslot2.slackLevels;
			}
			foreach (float item in slackLevels)
			{
				wireReconnectMessage.slackLevels.Add(item);
			}
			global::IOEntity.LineAnchor[] lineAnchors = ioslot.lineAnchors;
			if (lineAnchors == null || lineAnchors.Length == 0)
			{
				lineAnchors = ioslot2.lineAnchors;
			}
			if (lineAnchors != null)
			{
				foreach (global::IOEntity.LineAnchor lineAnchor in lineAnchors)
				{
					global::EntityRef<global::Door> entityRef = lineAnchor.entityRef;
					if (entityRef.Get(true).IsValid())
					{
						wireReconnectMessage.lineAnchors.Add(lineAnchor.ToInfo());
					}
				}
			}
			wireReconnectMessage.slackLevels.RemoveAt(wireReconnectMessage.slackLevels.Count - 1);
			if (flag3)
			{
				wireReconnectMessage.linePoints.Reverse();
				wireReconnectMessage.slackLevels.Reverse();
				int num2 = wireReconnectMessage.linePoints.Count - 1;
				foreach (WireLineAnchorInfo wireLineAnchorInfo in wireReconnectMessage.lineAnchors)
				{
					wireLineAnchorInfo.index = (long)num2 - wireLineAnchorInfo.index;
				}
			}
			if (wireReconnectMessage.lineAnchors.Count >= 0)
			{
				List<WireLineAnchorInfo> list = Facepunch.Pool.Get<List<WireLineAnchorInfo>>();
				foreach (WireLineAnchorInfo wireLineAnchorInfo2 in wireReconnectMessage.lineAnchors)
				{
					if (wireLineAnchorInfo2.index == 0L || wireLineAnchorInfo2.index == (long)(wireReconnectMessage.linePoints.Count - 1))
					{
						list.Add(wireLineAnchorInfo2);
					}
				}
				foreach (WireLineAnchorInfo item2 in list)
				{
					wireReconnectMessage.lineAnchors.Remove(item2);
				}
				Facepunch.Pool.Free<WireLineAnchorInfo>(ref list, false);
			}
			if (wireReconnectMessage.linePoints.Count >= 0)
			{
				wireReconnectMessage.linePoints.RemoveAt(0);
				wireReconnectMessage.linePoints.RemoveAt(wireReconnectMessage.linePoints.Count - 1);
			}
			if (wireReconnectMessage.slackLevels.Count >= 0)
			{
				wireReconnectMessage.slackLevels.RemoveAt(wireReconnectMessage.slackLevels.Count - 1);
			}
			for (int j = 0; j < wireReconnectMessage.linePoints.Count; j++)
			{
				Vector3 b = Quaternion.Euler(ioslot3.originRotation) * wireReconnectMessage.linePoints[j];
				Vector3 value = ioslot3.originPosition + b;
				wireReconnectMessage.linePoints[j] = value;
			}
		}
		if (global::WireTool.AttemptClearSlot(ioentity, player, num, flag) && flag2)
		{
			base.ClientRPC(global::RpcTarget.Player("RPC_OnWireDisconnected", player), wireReconnectMessage);
		}
	}

	// Token: 0x060032D5 RID: 13013 RVA: 0x001474D4 File Offset: 0x001456D4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(5UL)]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	[global::BaseEntity.RPC_Server.FromOwner(false)]
	public void RPC_RequestChangeColor(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		NetworkableId uid = msg.read.EntityID();
		global::IOEntity ioentity = global::BaseNetworkable.serverEntities.Find(uid) as global::IOEntity;
		if (ioentity == null)
		{
			return;
		}
		if (Vector3.Distance(player.transform.position, ioentity.transform.position) > 5f)
		{
			return;
		}
		if (!global::WireTool.CanModifyEntity(player, ioentity))
		{
			return;
		}
		int index = msg.read.Int32();
		bool flag = msg.read.Bit();
		global::WireTool.WireColour wireColour = this.IntToColour(msg.read.Int32());
		if (wireColour == global::WireTool.WireColour.Invisible && !player.IsInCreativeMode)
		{
			return;
		}
		global::IOEntity.IOSlot ioslot = flag ? ioentity.inputs.ElementAtOrDefault(index) : ioentity.outputs.ElementAtOrDefault(index);
		if (ioslot == null)
		{
			return;
		}
		global::IOEntity ioentity2 = ioslot.connectedTo.Get(true);
		if (ioentity2 == null)
		{
			return;
		}
		global::IOEntity.IOSlot ioslot2 = (flag ? ioentity2.outputs : ioentity2.inputs)[ioslot.connectedToSlot];
		ioslot.wireColour = wireColour;
		ioentity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		ioslot2.wireColour = wireColour;
		ioentity2.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060032D6 RID: 13014 RVA: 0x001475F4 File Offset: 0x001457F4
	public static bool AttemptClearSlot(global::BaseNetworkable clearEnt, global::BasePlayer ply, int clearIndex, bool isInput)
	{
		global::IOEntity ioentity = (clearEnt != null) ? clearEnt.GetComponent<global::IOEntity>() : null;
		global::IOEntity ioentity2 = isInput ? ioentity.inputs[clearIndex] : ioentity.outputs[clearIndex];
		if (ioentity2.connectedTo.Get(true) == null)
		{
			return false;
		}
		ioentity2 = ioentity2.connectedTo.Get(true);
		object obj = Interface.CallHook("OnWireClear", ply, ioentity, clearIndex, ioentity2, isInput);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return !(ioentity == null) && (!(ply != null) || global::WireTool.CanModifyEntity(ply, ioentity)) && ioentity.Disconnect(clearIndex, isInput);
	}

	// Token: 0x060032D7 RID: 13015 RVA: 0x001476A0 File Offset: 0x001458A0
	public global::WireTool.WireColour IntToColour(int i)
	{
		i %= 11;
		return (global::WireTool.WireColour)i;
	}

	// Token: 0x060032D8 RID: 13016 RVA: 0x001476AC File Offset: 0x001458AC
	public bool ValidateLine(List<Vector3> lineList, global::IOEntity inputEntity, global::IOEntity outputEntity, global::BasePlayer byPlayer, int outputIndex)
	{
		if (byPlayer != null && byPlayer.IsInCreativeMode && ConVar.Creative.unlimitedIo)
		{
			return true;
		}
		if (lineList.Count < 2 || lineList.Count > 18)
		{
			return false;
		}
		if (inputEntity == null || outputEntity == null)
		{
			return false;
		}
		Vector3 a = lineList[0];
		float num = 0f;
		int count = lineList.Count;
		float maxWireLength = this.GetMaxWireLength(byPlayer);
		for (int i = 1; i < count; i++)
		{
			Vector3 vector = lineList[i];
			num += Vector3.Distance(a, vector);
			if (num > maxWireLength)
			{
				return false;
			}
			a = vector;
		}
		Vector3 point = lineList[count - 1];
		Bounds bounds = outputEntity.bounds;
		bounds.Expand(0.5f);
		if (!bounds.Contains(point))
		{
			return false;
		}
		Vector3 position = outputEntity.transform.TransformPoint(lineList[0]);
		point = inputEntity.transform.InverseTransformPoint(position);
		Bounds bounds2 = inputEntity.bounds;
		bounds2.Expand(0.5f);
		if (!bounds2.Contains(point))
		{
			return false;
		}
		if (byPlayer == null)
		{
			return false;
		}
		Vector3 position2 = outputEntity.transform.TransformPoint(lineList[lineList.Count - 1]);
		return (byPlayer.Distance(position2) <= 5f || byPlayer.Distance(position) <= 5f) && (outputIndex < 0 || outputIndex >= outputEntity.outputs.Length || outputEntity.outputs[outputIndex].type != global::IOEntity.IOType.Industrial || this.VerifyLineOfSight(lineList, outputEntity.transform.localToWorldMatrix));
	}

	// Token: 0x060032D9 RID: 13017 RVA: 0x0014783C File Offset: 0x00145A3C
	public bool VerifyLineOfSight(List<Vector3> positions, Matrix4x4 localToWorldSpace)
	{
		Vector3 worldSpaceA = localToWorldSpace.MultiplyPoint3x4(positions[0]);
		for (int i = 1; i < positions.Count; i++)
		{
			Vector3 vector = localToWorldSpace.MultiplyPoint3x4(positions[i]);
			if (!this.VerifyLineOfSight(worldSpaceA, vector))
			{
				return false;
			}
			worldSpaceA = vector;
		}
		return true;
	}

	// Token: 0x060032DA RID: 13018 RVA: 0x00147888 File Offset: 0x00145A88
	public bool VerifyLineOfSight(Vector3 worldSpaceA, Vector3 worldSpaceB)
	{
		float maxDistance = Vector3.Distance(worldSpaceA, worldSpaceB);
		Vector3 normalized = (worldSpaceA - worldSpaceB).normalized;
		List<RaycastHit> list = Facepunch.Pool.Get<List<RaycastHit>>();
		global::GamePhysics.TraceAll(new Ray(worldSpaceB, normalized), 0.01f, list, maxDistance, 2162944, QueryTriggerInteraction.UseGlobal, null);
		bool result = true;
		foreach (RaycastHit hit in list)
		{
			global::BaseEntity entity = hit.GetEntity();
			if (entity != null && hit.IsOnLayer(Rust.Layer.Deployed))
			{
				if (entity is global::VendingMachine)
				{
					result = false;
					break;
				}
			}
			else if (!(entity != null) || !(entity is global::Door))
			{
				result = false;
				break;
			}
		}
		Facepunch.Pool.FreeUnmanaged<RaycastHit>(ref list);
		return result;
	}

	// Token: 0x060032DB RID: 13019 RVA: 0x00147958 File Offset: 0x00145B58
	public bool HasPendingPlug()
	{
		return this.pendingPlug.ent != null && this.pendingPlug.index != -1;
	}

	// Token: 0x060032DC RID: 13020 RVA: 0x00147980 File Offset: 0x00145B80
	public bool PendingPlugIsInput()
	{
		return this.pendingPlug.ent != null && this.pendingPlug.index != -1 && this.pendingPlug.isInput;
	}

	// Token: 0x060032DD RID: 13021 RVA: 0x001479B0 File Offset: 0x00145BB0
	public bool PendingPlugIsType(global::IOEntity.IOType type)
	{
		if (this.pendingPlug.ent == null || this.pendingPlug.index == -1)
		{
			return false;
		}
		global::IOEntity.IOSlot[] array = this.pendingPlug.isInput ? this.pendingPlug.ent.inputs : this.pendingPlug.ent.outputs;
		return this.pendingPlug.index >= 0 && this.pendingPlug.index < array.Length && array[this.pendingPlug.index].type == type;
	}

	// Token: 0x060032DE RID: 13022 RVA: 0x00147A48 File Offset: 0x00145C48
	public bool PendingPlugIsOutput()
	{
		return this.pendingPlug.ent != null && this.pendingPlug.index != -1 && !this.pendingPlug.isInput;
	}

	// Token: 0x060032DF RID: 13023 RVA: 0x00147A7C File Offset: 0x00145C7C
	public bool PendingPlugIsRoot()
	{
		return this.pendingPlug.ent != null && this.pendingPlug.ent.IsRootEntity();
	}

	// Token: 0x060032E0 RID: 13024 RVA: 0x00147AA4 File Offset: 0x00145CA4
	private void ResetPendingPlug()
	{
		this.pendingPlug.ent = null;
		this.pendingPlug.index = -1;
	}

	// Token: 0x060032E1 RID: 13025 RVA: 0x00147AC0 File Offset: 0x00145CC0
	public static bool CanPlayerUseWires(global::BasePlayer player, bool cached = false, float cacheDuration = 1f)
	{
		object obj = Interface.CallHook("CanUseWires", player, cached, cacheDuration);
		if (obj is bool)
		{
			return (bool)obj;
		}
		if (player != null && player.IsInCreativeMode && ConVar.Creative.unlimitedIo)
		{
			return true;
		}
		if (!player.CanBuild(cached, cacheDuration))
		{
			return false;
		}
		List<Collider> list = Facepunch.Pool.Get<List<Collider>>();
		global::GamePhysics.OverlapSphere(player.eyes.position, 0.1f, list, 536870912, QueryTriggerInteraction.Collide);
		bool result = true;
		using (List<Collider>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.gameObject.CompareTag("IgnoreWireCheck"))
				{
					result = false;
					break;
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<Collider>(ref list);
		return result;
	}

	// Token: 0x060032E2 RID: 13026 RVA: 0x00147B98 File Offset: 0x00145D98
	private static bool CanModifyEntity(global::BasePlayer player, global::IOEntity ent)
	{
		return ent.AllowWireConnections() && (player.CanBuild(ent.transform.position, ent.transform.rotation, ent.bounds) || (player.IsInCreativeMode && ConVar.Creative.unlimitedIo));
	}

	// Token: 0x04001DDD RID: 7645
	private const int maxLineNodes = 16;

	// Token: 0x04001DDE RID: 7646
	private const float industrialWallOffset = 0.04f;

	// Token: 0x04001DDF RID: 7647
	public global::IOEntity.IOType wireType;

	// Token: 0x04001DE0 RID: 7648
	public global::WireTool.WireColour DefaultColor;

	// Token: 0x04001DE1 RID: 7649
	public float radialMenuHoldTime = 0.25f;

	// Token: 0x04001DE2 RID: 7650
	public float disconnectDelay = 0.15f;

	// Token: 0x04001DE3 RID: 7651
	public float clearDelay = 0.65f;

	// Token: 0x04001DE4 RID: 7652
	private bool justCleared;

	// Token: 0x04001DE5 RID: 7653
	public global::GameObjectRef plugEffect;

	// Token: 0x04001DE6 RID: 7654
	public global::SoundDefinition clearStartSoundDef;

	// Token: 0x04001DE7 RID: 7655
	public global::SoundDefinition clearSoundDef;

	// Token: 0x04001DE8 RID: 7656
	public global::WireTool.PendingPlug pendingPlug;

	// Token: 0x04001DE9 RID: 7657
	private const float MIN_SLACK = 0f;

	// Token: 0x04001DEA RID: 7658
	private const float MAX_SLACK = 2f;

	// Token: 0x04001DEB RID: 7659
	private const float IndustrialThickness = 0.01f;

	// Token: 0x02000319 RID: 793
	public enum WireColour
	{
		// Token: 0x04001DED RID: 7661
		Gray,
		// Token: 0x04001DEE RID: 7662
		Red,
		// Token: 0x04001DEF RID: 7663
		Green,
		// Token: 0x04001DF0 RID: 7664
		Blue,
		// Token: 0x04001DF1 RID: 7665
		Yellow,
		// Token: 0x04001DF2 RID: 7666
		Pink,
		// Token: 0x04001DF3 RID: 7667
		Purple,
		// Token: 0x04001DF4 RID: 7668
		Orange,
		// Token: 0x04001DF5 RID: 7669
		White,
		// Token: 0x04001DF6 RID: 7670
		LightBlue,
		// Token: 0x04001DF7 RID: 7671
		Invisible,
		// Token: 0x04001DF8 RID: 7672
		Count
	}

	// Token: 0x0200031A RID: 794
	public struct PendingPlug
	{
		// Token: 0x04001DF9 RID: 7673
		public global::IOEntity ent;

		// Token: 0x04001DFA RID: 7674
		public bool isInput;

		// Token: 0x04001DFB RID: 7675
		public int index;
	}
}
