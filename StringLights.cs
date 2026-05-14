using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002D4 RID: 724
public class StringLights : global::IOEntity
{
	// Token: 0x06002EFA RID: 12026 RVA: 0x0012AE18 File Offset: 0x00129018
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("StringLights.OnRpcMessage", 0))
		{
			if (rpc == 4045900594U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_AddPoint ");
				}
				using (TimeWarning.New("SERVER_AddPoint", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4045900594U, "SERVER_AddPoint", this, player, 3UL))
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
							this.SERVER_AddPoint(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in SERVER_AddPoint", true);
					}
				}
				return true;
			}
			if (rpc == 3733663691U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_RemovePoint ");
				}
				using (TimeWarning.New("SERVER_RemovePoint", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3733663691U, "SERVER_RemovePoint", this, player, 3UL))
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
							this.SERVER_RemovePoint(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SERVER_RemovePoint", true);
					}
				}
				return true;
			}
			if (rpc == 2400039444U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_StartDeploying ");
				}
				using (TimeWarning.New("SERVER_StartDeploying", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2400039444U, "SERVER_StartDeploying", this, player, 3f, false))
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
							this.SERVER_StartDeploying(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in SERVER_StartDeploying", true);
					}
				}
				return true;
			}
			if (rpc == 2702400742U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SERVER_StopDeploying ");
				}
				using (TimeWarning.New("SERVER_StopDeploying", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(2702400742U, "SERVER_StopDeploying", this, player, 3f, false))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg5 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SERVER_StopDeploying(msg5);
						}
					}
					catch (Exception exception4)
					{
						Debug.LogException(exception4);
						player.Kick("RPC Error in SERVER_StopDeploying", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002EFB RID: 12027 RVA: 0x0012B400 File Offset: 0x00129600
	public bool IsUsed()
	{
		return base.HasFlag(global::BaseEntity.Flags.Reserved5);
	}

	// Token: 0x06002EFC RID: 12028 RVA: 0x0012B410 File Offset: 0x00129610
	public void ClearPoints()
	{
		this.points.Clear();
	}

	// Token: 0x06002EFD RID: 12029 RVA: 0x0012B420 File Offset: 0x00129620
	public void AddPoint(Vector3 newPoint, Vector3 newNormal, float slackLevel, bool addFirstPoint = true)
	{
		if (addFirstPoint && base.isServer && this.points.Count == 0)
		{
			global::StringLights.PointEntry item = default(global::StringLights.PointEntry);
			item.point = this.wireOrigin.position;
			item.normal = newNormal;
			item.slack = slackLevel;
			this.points.Add(item);
		}
		global::StringLights.PointEntry item2 = default(global::StringLights.PointEntry);
		item2.point = newPoint;
		item2.normal = newNormal;
		item2.slack = slackLevel;
		this.points.Add(item2);
	}

	// Token: 0x06002EFE RID: 12030 RVA: 0x0012B4A8 File Offset: 0x001296A8
	public void RemoveLastPoint()
	{
		this.points.RemoveAt(this.points.Count - 1);
		if (this.points.Count == 1)
		{
			this.points.Clear();
		}
	}

	// Token: 0x06002EFF RID: 12031 RVA: 0x0012B4DC File Offset: 0x001296DC
	public override int ConsumptionAmount()
	{
		return 5;
	}

	// Token: 0x06002F00 RID: 12032 RVA: 0x0012B4E0 File Offset: 0x001296E0
	protected override int GetPickupCount()
	{
		return Mathf.Max(this.lengthUsed, 1);
	}

	// Token: 0x06002F01 RID: 12033 RVA: 0x0012B4F0 File Offset: 0x001296F0
	public void AddLengthUsed(int addLength)
	{
		this.lengthUsed += addLength;
	}

	// Token: 0x06002F02 RID: 12034 RVA: 0x0012B500 File Offset: 0x00129700
	public static bool CanPlayerUse(global::BasePlayer player)
	{
		return player.CanBuild() && !global::GamePhysics.CheckSphere(player.eyes.position, 0.1f, 536870912, QueryTriggerInteraction.Collide);
	}

	// Token: 0x06002F03 RID: 12035 RVA: 0x0012B52C File Offset: 0x0012972C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.lightString = Facepunch.Pool.Get<LightString>();
		info.msg.lightString.points = Facepunch.Pool.GetList<LightString.StringPoint>();
		info.msg.lightString.lengthUsed = this.lengthUsed;
		foreach (global::StringLights.PointEntry pointEntry in this.points)
		{
			LightString.StringPoint stringPoint = Facepunch.Pool.Get<LightString.StringPoint>();
			stringPoint.point = pointEntry.point;
			stringPoint.normal = pointEntry.normal;
			stringPoint.slack = pointEntry.slack;
			info.msg.lightString.points.Add(stringPoint);
		}
	}

	// Token: 0x06002F04 RID: 12036 RVA: 0x0012B5FC File Offset: 0x001297FC
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.lightString != null)
		{
			this.ClearPoints();
			foreach (LightString.StringPoint stringPoint in info.msg.lightString.points)
			{
				this.AddPoint(stringPoint.point, stringPoint.normal, stringPoint.slack, false);
			}
			this.lengthUsed = info.msg.lightString.lengthUsed;
		}
	}

	// Token: 0x06002F05 RID: 12037 RVA: 0x0012B69C File Offset: 0x0012989C
	protected global::Item GetOwnerItem()
	{
		global::BasePlayer basePlayer = null;
		if (base.isServer)
		{
			basePlayer = this.usingPlayer;
		}
		if (basePlayer == null || basePlayer.inventory == null)
		{
			return null;
		}
		return basePlayer.inventory.FindItemByItemID(this.itemToConsume.itemid);
	}

	// Token: 0x06002F06 RID: 12038 RVA: 0x0012B6EC File Offset: 0x001298EC
	public override global::Item GetItem()
	{
		return this.GetOwnerItem();
	}

	// Token: 0x06002F07 RID: 12039 RVA: 0x0012B6F4 File Offset: 0x001298F4
	private bool CheckValidPlacement(Vector3 position, float radius, int layerMask)
	{
		bool result = true;
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(position, radius, list, layerMask, QueryTriggerInteraction.Collide);
		using (List<global::BaseEntity>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current is global::AnimatedBuildingBlock)
				{
					result = false;
					break;
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		return result;
	}

	// Token: 0x06002F08 RID: 12040 RVA: 0x0012B760 File Offset: 0x00129960
	public override void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
		base.OnDeployed(parent, deployedBy, fromItem);
		if (base.isServer)
		{
			this.lengthUsed = 1;
			this.PlayerStartsDeploying(deployedBy);
		}
	}

	// Token: 0x06002F09 RID: 12041 RVA: 0x0012B784 File Offset: 0x00129984
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_StartDeploying(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (this.IsUsed() || !player.CanBuild())
		{
			return;
		}
		this.PlayerStartsDeploying(player);
	}

	// Token: 0x06002F0A RID: 12042 RVA: 0x0012B7B0 File Offset: 0x001299B0
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_StopDeploying(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!player.CanBuild())
		{
			return;
		}
		this.PlayerStopsDeploying(player);
	}

	// Token: 0x06002F0B RID: 12043 RVA: 0x0012B7D4 File Offset: 0x001299D4
	public void PlayerStartsDeploying(global::BasePlayer player)
	{
		if (this.IsUsed() || player == null)
		{
			return;
		}
		this.usingPlayer = player;
		base.SetFlag(global::BaseEntity.Flags.Reserved5, true, false, true);
		if (base.IsInvoking(new Action(this.ServerWireDeployingTick)))
		{
			base.CancelInvoke(new Action(this.ServerWireDeployingTick));
		}
		base.InvokeRepeating(new Action(this.ServerWireDeployingTick), 0f, 0f);
		base.ClientRPC(global::RpcTarget.Player("CLIENT_StartDeploying", player));
	}

	// Token: 0x06002F0C RID: 12044 RVA: 0x0012B85C File Offset: 0x00129A5C
	public void PlayerStopsDeploying(global::BasePlayer player)
	{
		this.usingPlayer = null;
		base.SetFlag(global::BaseEntity.Flags.Reserved5, false, false, true);
		base.CancelInvoke(new Action(this.ServerWireDeployingTick));
		base.ClientRPC(global::RpcTarget.Player("CLIENT_StopDeploying", player));
	}

	// Token: 0x06002F0D RID: 12045 RVA: 0x0012B898 File Offset: 0x00129A98
	public void ServerWireDeployingTick()
	{
		if (!this.usingPlayer.IsValid() || !this.usingPlayer.IsConnected)
		{
			this.PlayerStopsDeploying(this.usingPlayer);
		}
	}

	// Token: 0x06002F0E RID: 12046 RVA: 0x0012B8C0 File Offset: 0x00129AC0
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	public void SERVER_AddPoint(global::BaseEntity.RPCMessage msg)
	{
		Vector3 vector = msg.read.Vector3();
		Vector3 vector2 = msg.read.Vector3();
		float num = msg.read.Float();
		global::BasePlayer player = msg.player;
		if (vector.IsNaNOrInfinity())
		{
			return;
		}
		if (vector2.IsNaNOrInfinity())
		{
			return;
		}
		if (num.IsNaNOrInfinity())
		{
			return;
		}
		global::Item item = this.GetItem();
		if (item == null || item.amount < 1)
		{
			return;
		}
		if (!global::StringLights.CanPlayerUse(player))
		{
			return;
		}
		if (Vector3.Distance(vector, player.eyes.position) > this.maxPlaceDistance)
		{
			return;
		}
		if (!this.CheckValidPlacement(vector, 0.1f, 1084293121))
		{
			return;
		}
		if (Interface.CallHook("OnPoweredLightsPointAdd", this, player, vector, vector2) != null)
		{
			return;
		}
		Vector3 vector3 = (this.points.Count > 0) ? this.points[this.points.Count - 1].point : this.wireOrigin.position;
		float num2 = Vector3.Distance(vector, vector3);
		num2 = Mathf.Max(num2, this.lengthPerAmount);
		float num3 = (float)item.amount * this.lengthPerAmount;
		if (player.IsInCreativeMode && ConVar.Creative.unlimitedIo)
		{
			num3 = 200f;
		}
		if (num2 > num3)
		{
			num2 = num3;
			vector = vector3 + Vector3Ex.Direction(vector, vector3) * num2;
		}
		num2 = Mathf.Min(num3, num2);
		int num4 = Mathf.CeilToInt(num2 / this.lengthPerAmount);
		if (player.IsInCreativeMode && ConVar.Creative.unlimitedIo)
		{
			num4 = 0;
		}
		this.AddPoint(vector, vector2, num, true);
		this.UseItemAmount(num4);
		this.AddLengthUsed(num4);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002F0F RID: 12047 RVA: 0x0012BA70 File Offset: 0x00129C70
	[global::BaseEntity.RPC_Server.CallsPerSecond(3UL)]
	[global::BaseEntity.RPC_Server]
	public void SERVER_RemovePoint(global::BaseEntity.RPCMessage msg)
	{
		global::BasePlayer player = msg.player;
		if (!global::StringLights.CanPlayerUse(player))
		{
			return;
		}
		if (this.points.Count == 0)
		{
			return;
		}
		Vector3 point = this.points[this.points.Count - 1].point;
		Vector3 b = base.transform.position;
		if (this.points.Count > 1)
		{
			b = this.points[this.points.Count - 2].point;
		}
		int num = Mathf.CeilToInt(Vector3.Distance(point, b) / this.lengthPerAmount);
		this.RemoveLastPoint();
		if (!player.IsInCreativeMode || !ConVar.Creative.unlimitedIo)
		{
			this.GiveItemAmount(player, num);
			this.AddLengthUsed(-num);
		}
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06002F10 RID: 12048 RVA: 0x0012BB30 File Offset: 0x00129D30
	private void GiveItemAmount(global::BasePlayer player, int amount)
	{
		if (amount <= 0)
		{
			return;
		}
		global::Item item = this.GetOwnerItem();
		if (item == null)
		{
			item = global::ItemManager.Create(this.itemToConsume, amount, 0UL, true);
			player.GiveItem(item, global::BaseEntity.GiveItemReason.PickedUp, global::GiveItemOptions.None);
			return;
		}
		item.amount += amount;
		item.MarkDirty();
		item.ReduceItemOwnership(amount);
	}

	// Token: 0x06002F11 RID: 12049 RVA: 0x0012BB84 File Offset: 0x00129D84
	protected void UseItemAmount(int amount)
	{
		if (amount <= 0)
		{
			return;
		}
		global::Item ownerItem = this.GetOwnerItem();
		if (ownerItem == null)
		{
			return;
		}
		ownerItem.amount -= amount;
		ownerItem.MarkDirty();
		ownerItem.ReduceItemOwnership(amount);
		if (ownerItem.amount <= 0)
		{
			ownerItem.Remove(0f);
		}
	}

	// Token: 0x04001A86 RID: 6790
	[SerializeField]
	private float lengthPerAmount = 0.5f;

	// Token: 0x04001A87 RID: 6791
	[SerializeField]
	private float maxPlaceDistance = 5f;

	// Token: 0x04001A88 RID: 6792
	[SerializeField]
	private global::ItemDefinition itemToConsume;

	// Token: 0x04001A89 RID: 6793
	[Header("Line Generation Settings")]
	[SerializeField]
	protected global::StringLights.BulbSettings[] bulbSettings;

	// Token: 0x04001A8A RID: 6794
	[SerializeField]
	private global::GameObjectRef pointLightPrefab;

	// Token: 0x04001A8B RID: 6795
	[SerializeField]
	private Transform lightsParent;

	// Token: 0x04001A8C RID: 6796
	[SerializeField]
	private Transform wireOrigin;

	// Token: 0x04001A8D RID: 6797
	[SerializeField]
	protected float bulbSpacing = 0.25f;

	// Token: 0x04001A8E RID: 6798
	[SerializeField]
	protected float wireThickness = 0.02f;

	// Token: 0x04001A8F RID: 6799
	[SerializeField]
	protected float maxDeviation = 0.25f;

	// Token: 0x04001A90 RID: 6800
	[SerializeField]
	protected float deviationFactor = 1f;

	// Token: 0x04001A91 RID: 6801
	[SerializeField]
	protected bool bulbFaceNormal;

	// Token: 0x04001A92 RID: 6802
	[Space]
	[SerializeField]
	protected LineRenderer lineRenderer;

	// Token: 0x04001A93 RID: 6803
	[SerializeField]
	protected global::RendererLOD rendererLod;

	// Token: 0x04001A94 RID: 6804
	protected readonly List<global::StringLights.PointEntry> points = new List<global::StringLights.PointEntry>();

	// Token: 0x04001A95 RID: 6805
	protected readonly List<global::StringLightsBulb> bulbs = new List<global::StringLightsBulb>();

	// Token: 0x04001A96 RID: 6806
	protected readonly List<Light> pointLights = new List<Light>();

	// Token: 0x04001A97 RID: 6807
	private readonly Dictionary<int, GameObject> prefabLookup = new Dictionary<int, GameObject>();

	// Token: 0x04001A98 RID: 6808
	public bool useBatching;

	// Token: 0x04001A99 RID: 6809
	protected List<global::StringLightsBulb> lastBatchedMeshes = new List<global::StringLightsBulb>();

	// Token: 0x04001A9A RID: 6810
	private int lengthUsed;

	// Token: 0x04001A9B RID: 6811
	private const global::BaseEntity.Flags Flag_Used = global::BaseEntity.Flags.Reserved5;

	// Token: 0x04001A9C RID: 6812
	private const int PLACEMENT_LAYER = 1084293121;

	// Token: 0x04001A9D RID: 6813
	private global::BasePlayer usingPlayer;

	// Token: 0x020002D5 RID: 725
	public struct PointEntry
	{
		// Token: 0x04001A9E RID: 6814
		public Vector3 point;

		// Token: 0x04001A9F RID: 6815
		public Vector3 normal;

		// Token: 0x04001AA0 RID: 6816
		public float slack;
	}

	// Token: 0x020002D6 RID: 726
	[Serializable]
	public struct BulbSettings
	{
		// Token: 0x04001AA1 RID: 6817
		public global::GameObjectRef BulbPrefab;

		// Token: 0x04001AA2 RID: 6818
		public float Weight;
	}
}
