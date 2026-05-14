using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Math;
using Facepunch.Rust.Profiling;
using Network;
using Network.Visibility;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Registry;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020007CD RID: 1997
public abstract class BaseNetworkable : global::BaseMonoBehaviour, IEntity, NetworkHandler, IPrefabPostProcess
{
	// Token: 0x1700053B RID: 1339
	// (get) Token: 0x0600465F RID: 18015 RVA: 0x0019FF20 File Offset: 0x0019E120
	// (set) Token: 0x06004660 RID: 18016 RVA: 0x0019FF28 File Offset: 0x0019E128
	public bool IsDestroyed { get; private set; }

	// Token: 0x1700053C RID: 1340
	// (get) Token: 0x06004661 RID: 18017 RVA: 0x0019FF34 File Offset: 0x0019E134
	public string PrefabName
	{
		get
		{
			if (this._prefabName == null)
			{
				this._prefabName = global::StringPool.Get(this.prefabID);
			}
			return this._prefabName;
		}
	}

	// Token: 0x1700053D RID: 1341
	// (get) Token: 0x06004662 RID: 18018 RVA: 0x0019FF58 File Offset: 0x0019E158
	public string ShortPrefabName
	{
		get
		{
			if (this._prefabNameWithoutExtension == null)
			{
				this._prefabNameWithoutExtension = Path.GetFileNameWithoutExtension(this.PrefabName);
			}
			return this._prefabNameWithoutExtension;
		}
	}

	// Token: 0x06004663 RID: 18019 RVA: 0x0019FF7C File Offset: 0x0019E17C
	public virtual Vector3 GetNetworkPosition()
	{
		return base.transform.localPosition;
	}

	// Token: 0x06004664 RID: 18020 RVA: 0x0019FF8C File Offset: 0x0019E18C
	public virtual Quaternion GetNetworkRotation()
	{
		return base.transform.localRotation;
	}

	// Token: 0x06004665 RID: 18021 RVA: 0x0019FF9C File Offset: 0x0019E19C
	public string InvokeString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		List<InvokeAction> list = Facepunch.Pool.Get<List<InvokeAction>>();
		InvokeHandler.FindInvokes(this, list);
		foreach (InvokeAction invokeAction in list)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(", ");
			}
			stringBuilder.Append(invokeAction.action.Method.Name);
		}
		Facepunch.Pool.FreeUnmanaged<InvokeAction>(ref list);
		return stringBuilder.ToString();
	}

	// Token: 0x06004666 RID: 18022 RVA: 0x001A0030 File Offset: 0x0019E230
	public global::BaseEntity LookupPrefab()
	{
		if (this._prefab == null)
		{
			this._prefab = this.gameManager.FindPrefab(this.PrefabName).ToBaseEntity(false);
		}
		return this._prefab;
	}

	// Token: 0x06004667 RID: 18023 RVA: 0x001A0064 File Offset: 0x0019E264
	public T LookupPrefab<T>() where T : global::BaseEntity
	{
		return this.LookupPrefab() as T;
	}

	// Token: 0x06004668 RID: 18024 RVA: 0x001A0078 File Offset: 0x0019E278
	public bool EqualNetID(global::BaseNetworkable other)
	{
		return !other.IsRealNull() && other.net != null && this.net != null && other.net.ID == this.net.ID;
	}

	// Token: 0x06004669 RID: 18025 RVA: 0x001A00B0 File Offset: 0x0019E2B0
	public bool EqualNetID(NetworkableId otherID)
	{
		return this.net != null && otherID == this.net.ID;
	}

	// Token: 0x0600466A RID: 18026 RVA: 0x001A00D0 File Offset: 0x0019E2D0
	public virtual void ResetState()
	{
		if (this.children.Count > 0)
		{
			this.children.Clear();
		}
		global::ILootableEntity lootableEntity = this as global::ILootableEntity;
		if (lootableEntity != null)
		{
			lootableEntity.LastLootedBy = 0UL;
		}
	}

	// Token: 0x0600466B RID: 18027 RVA: 0x001A0108 File Offset: 0x0019E308
	public virtual void InitShared()
	{
	}

	// Token: 0x0600466C RID: 18028 RVA: 0x001A010C File Offset: 0x0019E30C
	public virtual void PreInitShared()
	{
	}

	// Token: 0x0600466D RID: 18029 RVA: 0x001A0110 File Offset: 0x0019E310
	public virtual void PostInitShared()
	{
	}

	// Token: 0x0600466E RID: 18030 RVA: 0x001A0114 File Offset: 0x0019E314
	public virtual void DestroyShared()
	{
	}

	// Token: 0x0600466F RID: 18031 RVA: 0x001A0118 File Offset: 0x0019E318
	public virtual void OnNetworkGroupEnter(Group group)
	{
		Interface.CallHook("OnNetworkGroupEntered", this, group);
		if (global::ServerOcclusion.OcclusionEnabled && this.SupportsServerOcclusion())
		{
			this.OcclusionSubscribedTo(group);
		}
	}

	// Token: 0x06004670 RID: 18032 RVA: 0x001A0140 File Offset: 0x0019E340
	public virtual void OnNetworkGroupLeave(Group group)
	{
		Interface.CallHook("OnNetworkGroupLeft", this, group);
		if (global::ServerOcclusion.OcclusionEnabled && this.SupportsServerOcclusion())
		{
			this.OcclusionUnsubscribedFrom(group);
		}
	}

	// Token: 0x06004671 RID: 18033 RVA: 0x001A0168 File Offset: 0x0019E368
	public void OnNetworkGroupChange(Group oldGroup)
	{
		if (this.isServer)
		{
			this.InvalidateNetworkCache();
		}
		if (this.children != null && this.net.group != null)
		{
			foreach (global::BaseEntity baseEntity in this.children)
			{
				if (baseEntity.IsRealNull())
				{
					Debug.LogError("Child is null when switching groups", this);
				}
				else if (baseEntity.net != null)
				{
					if (baseEntity.ShouldInheritNetworkGroup() && this.ShouldChildrenInheritNetworkGroup())
					{
						baseEntity.net.SwitchGroup(this.net.group);
					}
					else if (this.isServer)
					{
						baseEntity.UpdateNetworkGroup();
					}
				}
			}
		}
		if (this.isServer && global::ServerOcclusion.OcclusionEnabled && this.SupportsServerOcclusion())
		{
			this.OcclusionTransitionNetGroup(oldGroup, this.net.group);
		}
	}

	// Token: 0x06004672 RID: 18034 RVA: 0x001A025C File Offset: 0x0019E45C
	public virtual bool ShouldChildrenInheritNetworkGroup()
	{
		return true;
	}

	// Token: 0x06004673 RID: 18035 RVA: 0x001A0260 File Offset: 0x0019E460
	public void OnNetworkSubscribersEnter(List<Connection> connections)
	{
		if (!Network.Net.sv.IsConnected() || !this.isServer || connections.IsEmpty<Connection>())
		{
			return;
		}
		foreach (Connection connection in connections)
		{
			global::BasePlayer basePlayer = connection.player as global::BasePlayer;
			if (!(basePlayer == null))
			{
				basePlayer.QueueUpdate(global::BasePlayer.NetworkQueue.Update, this as global::BaseEntity);
			}
		}
	}

	// Token: 0x06004674 RID: 18036 RVA: 0x001A02E4 File Offset: 0x0019E4E4
	public void OnNetworkSubscribersLeave(List<Connection> connections)
	{
		if (!Network.Net.sv.IsConnected() || !this.isServer || connections.IsEmpty<Connection>())
		{
			return;
		}
		base.LogEntry(global::RustLog.EntryType.Network, 2, "LeaveVisibility");
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.EntityDestroy);
		netWrite.EntityID(this.net.ID);
		netWrite.UInt8(0);
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(this.net.ID) as global::BaseEntity;
			PacketProfiler.LogDetailedOutbound(Message.Type.EntityDestroy, this.net.ID, (baseEntity != null) ? baseEntity.PrefabName : null, (int)netWrite.Length, null, Epoch.Current, true, "");
		}
		netWrite.Send(new SendInfo(connections));
	}

	// Token: 0x06004675 RID: 18037 RVA: 0x001A03AC File Offset: 0x0019E5AC
	public void EntityDestroy()
	{
		if (base.gameObject)
		{
			this.ResetState();
			this.gameManager.Retire(base.gameObject);
		}
	}

	// Token: 0x06004676 RID: 18038 RVA: 0x001A03D4 File Offset: 0x0019E5D4
	private void DoEntityDestroy()
	{
		if (this.IsDestroyed)
		{
			return;
		}
		this.IsDestroyed = true;
		if (Rust.Application.isQuitting)
		{
			return;
		}
		this.DestroyShared();
		if (this.isServer)
		{
			this.DoServerDestroy();
		}
		using (TimeWarning.New("Registry.Entity.Unregister", 0))
		{
			Rust.Registry.Entity.Unregister(base.gameObject);
		}
	}

	// Token: 0x06004677 RID: 18039 RVA: 0x001A0440 File Offset: 0x0019E640
	private void SpawnShared()
	{
		this.IsDestroyed = false;
		using (TimeWarning.New("Registry.Entity.Register", 0))
		{
			Rust.Registry.Entity.Register(base.gameObject, this);
		}
	}

	// Token: 0x06004678 RID: 18040 RVA: 0x001A0488 File Offset: 0x0019E688
	public virtual void Save(global::BaseNetworkable.SaveInfo info)
	{
		if (this.prefabID == 0U)
		{
			Debug.LogError("PrefabID is 0! " + base.transform.GetRecursiveName(""), base.gameObject);
		}
		info.msg.baseNetworkable = Facepunch.Pool.Get<ProtoBuf.BaseNetworkable>();
		info.msg.baseNetworkable.uid = this.net.ID;
		info.msg.baseNetworkable.prefabID = this.prefabID;
		if (this.net.group != null)
		{
			info.msg.baseNetworkable.group = this.net.group.ID;
		}
		if (!info.forDisk)
		{
			info.msg.createdThisFrame = (this.creationFrame == UnityEngine.Time.frameCount);
		}
	}

	// Token: 0x06004679 RID: 18041 RVA: 0x001A0550 File Offset: 0x0019E750
	public virtual void PostSave(global::BaseNetworkable.SaveInfo info)
	{
	}

	// Token: 0x0600467A RID: 18042 RVA: 0x001A0554 File Offset: 0x0019E754
	public void InitLoad(NetworkableId entityID)
	{
		this.net = Network.Net.sv.CreateNetworkable(entityID);
		global::BaseNetworkable.serverEntities.RegisterID(this);
	}

	// Token: 0x0600467B RID: 18043 RVA: 0x001A0574 File Offset: 0x0019E774
	public virtual void PreServerLoad()
	{
	}

	// Token: 0x0600467C RID: 18044 RVA: 0x001A0578 File Offset: 0x0019E778
	public virtual void Load(global::BaseNetworkable.LoadInfo info)
	{
		if (info.msg.baseNetworkable == null)
		{
			return;
		}
		Interface.CallHook("OnEntityLoaded", this, info);
		ProtoBuf.BaseNetworkable baseNetworkable = info.msg.baseNetworkable;
		if (this.prefabID != baseNetworkable.prefabID)
		{
			string[] array = new string[6];
			array[0] = "Prefab IDs don't match! ";
			array[1] = this.prefabID.ToString();
			array[2] = "/";
			array[3] = baseNetworkable.prefabID.ToString();
			array[4] = " -> ";
			int num = 5;
			GameObject gameObject = base.gameObject;
			array[num] = ((gameObject != null) ? gameObject.ToString() : null);
			Debug.LogError(string.Concat(array), base.gameObject);
		}
	}

	// Token: 0x0600467D RID: 18045 RVA: 0x001A0620 File Offset: 0x0019E820
	public virtual void PostServerLoad()
	{
		base.gameObject.SendOnSendNetworkUpdate(this as global::BaseEntity);
	}

	// Token: 0x1700053E RID: 1342
	// (get) Token: 0x0600467E RID: 18046 RVA: 0x001A0634 File Offset: 0x0019E834
	public bool isServer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700053F RID: 1343
	// (get) Token: 0x0600467F RID: 18047 RVA: 0x001A0638 File Offset: 0x0019E838
	public bool isClient
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06004680 RID: 18048 RVA: 0x001A063C File Offset: 0x0019E83C
	public T ToServer<T>() where T : global::BaseNetworkable
	{
		if (this.isServer)
		{
			return this as T;
		}
		return default(T);
	}

	// Token: 0x06004681 RID: 18049 RVA: 0x001A0668 File Offset: 0x0019E868
	public virtual bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		return false;
	}

	// Token: 0x06004682 RID: 18050 RVA: 0x001A066C File Offset: 0x0019E86C
	protected virtual bool OnSyncVar(byte syncVar, NetRead reader, bool fromAutoSave = false)
	{
		return false;
	}

	// Token: 0x06004683 RID: 18051 RVA: 0x001A0670 File Offset: 0x0019E870
	protected virtual bool WriteSyncVar(byte id, NetWrite writer)
	{
		return false;
	}

	// Token: 0x06004684 RID: 18052 RVA: 0x001A0674 File Offset: 0x0019E874
	protected virtual void WriteAutoSaveSyncVars(NetWrite writer)
	{
	}

	// Token: 0x06004685 RID: 18053 RVA: 0x001A0678 File Offset: 0x0019E878
	protected virtual void ReadAutoSaveSyncVars(NetRead reader)
	{
	}

	// Token: 0x06004686 RID: 18054 RVA: 0x001A067C File Offset: 0x0019E87C
	protected virtual bool AutoSaveSyncVars(global::BaseNetworkable.SaveInfo save)
	{
		return false;
	}

	// Token: 0x06004687 RID: 18055 RVA: 0x001A0680 File Offset: 0x0019E880
	protected virtual bool AutoLoadSyncVars(global::BaseNetworkable.LoadInfo load)
	{
		return false;
	}

	// Token: 0x06004688 RID: 18056 RVA: 0x001A0684 File Offset: 0x0019E884
	protected virtual void ResetSyncVars()
	{
	}

	// Token: 0x06004689 RID: 18057 RVA: 0x001A0688 File Offset: 0x0019E888
	protected virtual bool ShouldInvalidateCache(byte id)
	{
		return false;
	}

	// Token: 0x0600468A RID: 18058 RVA: 0x001A068C File Offset: 0x0019E88C
	protected virtual bool IsSyncVarEqual<T>(T oldValue, T newValue)
	{
		return EqualityComparer<T>.Default.Equals(oldValue, newValue);
	}

	// Token: 0x0600468B RID: 18059 RVA: 0x001A069C File Offset: 0x0019E89C
	public unsafe static List<Connection> GetConnectionsWithin(Vector3 position, float distance, bool addSecondaryConnections = false, bool useRcEntityPosition = true, bool includeInvisPlayers = false)
	{
		global::BaseNetworkable.connectionsInSphereList.Clear();
		List<Connection> result;
		using (PooledList<global::BasePlayer> pooledList = Facepunch.Pool.Get<PooledList<global::BasePlayer>>())
		{
			global::BaseEntity.Query.Server.GetPlayersInSphere(position, distance, pooledList, global::BaseEntity.Query.DistanceCheckType.OnlyCenter, false);
			float num = distance * distance;
			foreach (global::BasePlayer basePlayer in pooledList)
			{
				if (!(basePlayer == null) && !basePlayer.isClient && basePlayer.Connection != null)
				{
					if (addSecondaryConnections)
					{
						if (useRcEntityPosition)
						{
							if (basePlayer.RcEntityPosition != null)
							{
								global::BaseNetworkable.AddSecondaryConnectionsWithin(basePlayer.RcEntityPosition.Value, num, basePlayer);
							}
						}
						else
						{
							global::BaseNetworkable.AddSecondaryConnectionsWithin(position, num, basePlayer);
						}
					}
					global::BaseNetworkable.connectionsInSphereList.Add(basePlayer.Connection);
					if (basePlayer.IsBeingSpectated)
					{
						ReadOnlySpan<global::BasePlayer> spectators = basePlayer.GetSpectators();
						for (int i = 0; i < spectators.Length; i++)
						{
							global::BasePlayer basePlayer2 = *spectators[i];
							global::BaseNetworkable.connectionsInSphereList.Add(basePlayer2.Connection);
						}
					}
				}
			}
			if (includeInvisPlayers)
			{
				foreach (global::BasePlayer basePlayer3 in global::BasePlayer.invisPlayers)
				{
					if ((basePlayer3.transform.position - position).sqrMagnitude <= num)
					{
						global::BaseNetworkable.connectionsInSphereList.Add(basePlayer3.Connection);
					}
				}
			}
			result = global::BaseNetworkable.connectionsInSphereList;
		}
		return result;
	}

	// Token: 0x0600468C RID: 18060 RVA: 0x001A086C File Offset: 0x0019EA6C
	private static void AddSecondaryConnectionsWithin(Vector3 position, float sqrDistance, global::BasePlayer player)
	{
		if (position == Vector3.zero)
		{
			return;
		}
		if (player.net.secondaryGroup != null)
		{
			foreach (Connection connection in player.net.secondaryGroup.subscribers)
			{
				global::BasePlayer basePlayer = connection.player as global::BasePlayer;
				if (!(basePlayer == null) && basePlayer.SqrDistance(position) <= sqrDistance)
				{
					global::BaseNetworkable.connectionsInSphereList.Add(player.Connection);
				}
			}
		}
	}

	// Token: 0x0600468D RID: 18061 RVA: 0x001A090C File Offset: 0x0019EB0C
	public static void GetCloseConnections(Vector3 position, float distance, List<Connection> foundConnections)
	{
		if (Network.Net.sv == null)
		{
			return;
		}
		if (Network.Net.sv.visibility == null)
		{
			return;
		}
		global::BaseNetworkable.GetCloseConnections(Network.Net.sv.visibility.GetGroup(position), position, distance, foundConnections);
	}

	// Token: 0x0600468E RID: 18062 RVA: 0x001A093C File Offset: 0x0019EB3C
	public static void GetCloseConnections(Group group, Vector3 position, float distance, List<Connection> foundConnections)
	{
		if (Network.Net.sv == null)
		{
			return;
		}
		if (Network.Net.sv.visibility == null)
		{
			return;
		}
		float num = distance * distance;
		if (group == null)
		{
			return;
		}
		List<Connection> subscribers = group.subscribers;
		for (int i = 0; i < subscribers.Count; i++)
		{
			Connection connection = subscribers[i];
			if (connection.active)
			{
				global::BasePlayer basePlayer = connection.player as global::BasePlayer;
				if (!(basePlayer == null) && basePlayer.SqrDistance(position) <= num)
				{
					foundConnections.Add(basePlayer.Connection);
				}
			}
		}
	}

	// Token: 0x0600468F RID: 18063 RVA: 0x001A09C0 File Offset: 0x0019EBC0
	public static void GetCloseConnections(Vector3 position, float distance, List<global::BasePlayer> players)
	{
		if (Network.Net.sv == null)
		{
			return;
		}
		if (Network.Net.sv.visibility == null)
		{
			return;
		}
		global::BaseNetworkable.GetCloseConnections(Network.Net.sv.visibility.GetGroup(position), position, distance, players);
	}

	// Token: 0x06004690 RID: 18064 RVA: 0x001A09F0 File Offset: 0x0019EBF0
	public static void GetCloseConnections(Group group, Vector3 position, float distance, List<global::BasePlayer> players)
	{
		if (Network.Net.sv == null)
		{
			return;
		}
		if (Network.Net.sv.visibility == null)
		{
			return;
		}
		float num = distance * distance;
		if (group == null)
		{
			return;
		}
		List<Connection> subscribers = group.subscribers;
		for (int i = 0; i < subscribers.Count; i++)
		{
			Connection connection = subscribers[i];
			if (connection.active)
			{
				global::BasePlayer basePlayer = connection.player as global::BasePlayer;
				if (!(basePlayer == null) && basePlayer.SqrDistance(position) <= num)
				{
					players.Add(basePlayer);
				}
			}
		}
	}

	// Token: 0x06004691 RID: 18065 RVA: 0x001A0A6C File Offset: 0x0019EC6C
	public static bool HasCloseConnections(Vector3 position, float distance)
	{
		return Network.Net.sv != null && Network.Net.sv.visibility != null && global::BaseNetworkable.HasCloseConnections(Network.Net.sv.visibility.GetGroup(position), position, distance);
	}

	// Token: 0x06004692 RID: 18066 RVA: 0x001A0A9C File Offset: 0x0019EC9C
	public static bool HasCloseConnections(Group group, Vector3 position, float distance)
	{
		if (Network.Net.sv == null)
		{
			return false;
		}
		if (Network.Net.sv.visibility == null)
		{
			return false;
		}
		float num = distance * distance;
		if (group == null)
		{
			return false;
		}
		List<Connection> subscribers = group.subscribers;
		for (int i = 0; i < subscribers.Count; i++)
		{
			Connection connection = subscribers[i];
			if (connection.active)
			{
				global::BasePlayer basePlayer = connection.player as global::BasePlayer;
				if (!(basePlayer == null) && basePlayer.SqrDistance(position) <= num)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06004693 RID: 18067 RVA: 0x001A0B18 File Offset: 0x0019ED18
	public static bool HasConnections(Vector3 position)
	{
		return Network.Net.sv != null && Network.Net.sv.visibility != null && global::BaseNetworkable.HasConnections(Network.Net.sv.visibility.GetGroup(position), position);
	}

	// Token: 0x06004694 RID: 18068 RVA: 0x001A0B48 File Offset: 0x0019ED48
	public static bool HasConnections(Group group, Vector3 position)
	{
		if (Network.Net.sv == null)
		{
			return false;
		}
		if (Network.Net.sv.visibility == null)
		{
			return false;
		}
		if (group == null)
		{
			return false;
		}
		List<Connection> subscribers = group.subscribers;
		for (int i = 0; i < subscribers.Count; i++)
		{
			Connection connection = subscribers[i];
			if (connection.active && !(connection.player as global::BasePlayer == null))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06004695 RID: 18069 RVA: 0x001A0BB0 File Offset: 0x0019EDB0
	public void BroadcastOnPostNetworkUpdate(global::BaseEntity entity)
	{
		foreach (Component component in this.postNetworkUpdateComponents)
		{
			global::IOnPostNetworkUpdate onPostNetworkUpdate = component as global::IOnPostNetworkUpdate;
			if (onPostNetworkUpdate != null)
			{
				onPostNetworkUpdate.OnPostNetworkUpdate(entity);
			}
		}
		foreach (global::BaseEntity baseEntity in this.children)
		{
			baseEntity.BroadcastOnPostNetworkUpdate(entity);
		}
	}

	// Token: 0x06004696 RID: 18070 RVA: 0x001A0C4C File Offset: 0x0019EE4C
	public virtual void PostProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (serverside)
		{
			return;
		}
		this.postNetworkUpdateComponents = base.GetComponentsInChildren<global::IOnPostNetworkUpdate>(true).Cast<Component>().ToList<Component>();
	}

	// Token: 0x17000540 RID: 1344
	// (get) Token: 0x06004697 RID: 18071 RVA: 0x001A0C6C File Offset: 0x0019EE6C
	// (set) Token: 0x06004698 RID: 18072 RVA: 0x001A0C74 File Offset: 0x0019EE74
	public bool limitNetworking
	{
		get
		{
			return this._limitedNetworking;
		}
		set
		{
			if (value == this._limitedNetworking)
			{
				return;
			}
			this._limitedNetworking = value;
			if (this._limitedNetworking)
			{
				this.OnNetworkLimitStart();
			}
			else
			{
				this.OnNetworkLimitEnd();
			}
			this.UpdateNetworkGroup();
		}
	}

	// Token: 0x06004699 RID: 18073 RVA: 0x001A0CA4 File Offset: 0x0019EEA4
	private void OnNetworkLimitStart()
	{
		base.LogEntry(global::RustLog.EntryType.Network, 2, "OnNetworkLimitStart");
		List<Connection> list = this.GetSubscribers();
		if (list == null)
		{
			return;
		}
		list = list.ToList<Connection>();
		list.RemoveAll((Connection x) => this.ShouldNetworkTo(x.player as global::BasePlayer));
		this.OnNetworkSubscribersLeave(list);
		if (this.children != null)
		{
			foreach (global::BaseEntity baseEntity in this.children)
			{
				baseEntity.OnNetworkLimitStart();
			}
		}
	}

	// Token: 0x0600469A RID: 18074 RVA: 0x001A0D38 File Offset: 0x0019EF38
	private void OnNetworkLimitEnd()
	{
		base.LogEntry(global::RustLog.EntryType.Network, 2, "OnNetworkLimitEnd");
		List<Connection> subscribers = this.GetSubscribers();
		if (subscribers == null)
		{
			return;
		}
		this.OnNetworkSubscribersEnter(subscribers);
		if (this.children != null)
		{
			foreach (global::BaseEntity baseEntity in this.children)
			{
				baseEntity.OnNetworkLimitEnd();
			}
		}
	}

	// Token: 0x0600469B RID: 18075 RVA: 0x001A0DB0 File Offset: 0x0019EFB0
	public global::BaseEntity GetParentEntity()
	{
		return this.parentEntity.Get(this.isServer);
	}

	// Token: 0x0600469C RID: 18076 RVA: 0x001A0DC4 File Offset: 0x0019EFC4
	public global::BaseEntity GetRootParentEntity()
	{
		global::BaseEntity baseEntity = this as global::BaseEntity;
		global::BaseEntity baseEntity2 = this.GetParentEntity();
		while (baseEntity2 != null)
		{
			baseEntity = baseEntity2;
			baseEntity2 = baseEntity.GetParentEntity();
		}
		return baseEntity;
	}

	// Token: 0x0600469D RID: 18077 RVA: 0x001A0DF4 File Offset: 0x0019EFF4
	public bool HasParent()
	{
		return this.parentEntity.IsValid(this.isServer);
	}

	// Token: 0x0600469E RID: 18078 RVA: 0x001A0E08 File Offset: 0x0019F008
	public void AddChild(global::BaseEntity child)
	{
		if (this.children.Contains(child))
		{
			return;
		}
		this.children.Add(child);
		this.OnChildAdded(child);
	}

	// Token: 0x0600469F RID: 18079 RVA: 0x001A0E2C File Offset: 0x0019F02C
	protected virtual void OnChildAdded(global::BaseEntity child)
	{
	}

	// Token: 0x060046A0 RID: 18080 RVA: 0x001A0E30 File Offset: 0x0019F030
	public void RemoveChild(global::BaseEntity child)
	{
		this.children.Remove(child);
		this.OnChildRemoved(child);
	}

	// Token: 0x060046A1 RID: 18081 RVA: 0x001A0E48 File Offset: 0x0019F048
	protected virtual void OnChildRemoved(global::BaseEntity child)
	{
	}

	// Token: 0x17000541 RID: 1345
	// (get) Token: 0x060046A2 RID: 18082 RVA: 0x001A0E4C File Offset: 0x0019F04C
	public global::GameManager gameManager
	{
		get
		{
			if (this.isServer)
			{
				return global::GameManager.server;
			}
			throw new NotImplementedException("Missing gameManager path");
		}
	}

	// Token: 0x17000542 RID: 1346
	// (get) Token: 0x060046A3 RID: 18083 RVA: 0x001A0E68 File Offset: 0x0019F068
	public global::PrefabAttribute.Library prefabAttribute
	{
		get
		{
			if (this.isServer)
			{
				return global::PrefabAttribute.server;
			}
			throw new NotImplementedException("Missing prefabAttribute path");
		}
	}

	// Token: 0x060046A4 RID: 18084 RVA: 0x001A0E84 File Offset: 0x0019F084
	public static Group GetGlobalNetworkGroup(global::GlobalNetworkBehavior mode)
	{
		switch (mode)
		{
		default:
			return global::BaseNetworkable.GlobalNetworkGroup;
		case global::GlobalNetworkBehavior.MainIsland:
			return global::BaseNetworkable.MainIslandGroup;
		case global::GlobalNetworkBehavior.DeepSea:
			return global::BaseNetworkable.DeepSeaGroup;
		}
	}

	// Token: 0x17000543 RID: 1347
	// (get) Token: 0x060046A5 RID: 18085 RVA: 0x001A0EAC File Offset: 0x0019F0AC
	public static Group GlobalNetworkGroup
	{
		get
		{
			return Network.Net.sv.visibility.Get(0U);
		}
	}

	// Token: 0x17000544 RID: 1348
	// (get) Token: 0x060046A6 RID: 18086 RVA: 0x001A0EC0 File Offset: 0x0019F0C0
	public static Group LimboNetworkGroup
	{
		get
		{
			return Network.Net.sv.visibility.Get(1U);
		}
	}

	// Token: 0x17000545 RID: 1349
	// (get) Token: 0x060046A7 RID: 18087 RVA: 0x001A0ED4 File Offset: 0x0019F0D4
	public static Group MainIslandGroup
	{
		get
		{
			return Network.Net.sv.visibility.Get(2U);
		}
	}

	// Token: 0x17000546 RID: 1350
	// (get) Token: 0x060046A8 RID: 18088 RVA: 0x001A0EE8 File Offset: 0x0019F0E8
	public static Group DeepSeaGroup
	{
		get
		{
			return Network.Net.sv.visibility.Get(3U);
		}
	}

	// Token: 0x060046A9 RID: 18089 RVA: 0x001A0EFC File Offset: 0x0019F0FC
	public virtual float GetNetworkTime()
	{
		return UnityEngine.Time.time;
	}

	// Token: 0x060046AA RID: 18090 RVA: 0x001A0F04 File Offset: 0x0019F104
	public virtual void Spawn()
	{
		Facepunch.Rust.Profiling.EntityProfiler.spawned++;
		if (Facepunch.Rust.Profiling.EntityProfiler.mode >= 2)
		{
			Facepunch.Rust.Profiling.EntityProfiler.OnSpawned(this);
		}
		this.SpawnShared();
		if (this.net == null)
		{
			this.net = Network.Net.sv.CreateNetworkable();
		}
		this.creationFrame = UnityEngine.Time.frameCount;
		this.PreInitShared();
		this.InitShared();
		this.ServerInit();
		this.PostInitShared();
		this.UpdateNetworkGroup();
		this.ServerInitPostNetworkGroupAssign();
		this.isSpawned = true;
		Interface.CallHook("OnEntitySpawned", this);
		this.SendNetworkUpdateImmediate();
		base.Invoke(new Action(this.SendGlobalNetworkUpdate), 0f);
		if (Rust.Application.isLoading && !Rust.Application.isLoadingSave)
		{
			base.gameObject.SendOnSendNetworkUpdate(this as global::BaseEntity);
		}
	}

	// Token: 0x060046AB RID: 18091 RVA: 0x001A0FC8 File Offset: 0x0019F1C8
	private void SendGlobalNetworkUpdate()
	{
		global::GlobalNetworkHandler server = global::GlobalNetworkHandler.server;
		if (server == null)
		{
			return;
		}
		server.TrySendNetworkUpdate(this);
	}

	// Token: 0x060046AC RID: 18092 RVA: 0x001A0FDC File Offset: 0x0019F1DC
	public bool IsFullySpawned()
	{
		return this.isSpawned;
	}

	// Token: 0x060046AD RID: 18093 RVA: 0x001A0FE4 File Offset: 0x0019F1E4
	public virtual void ServerInit()
	{
		global::BaseNetworkable.serverEntities.RegisterID(this);
		if (this.net != null)
		{
			this.net.handler = this;
		}
		this.lastDemoIndex = -1;
	}

	// Token: 0x060046AE RID: 18094 RVA: 0x001A100C File Offset: 0x0019F20C
	public virtual void ServerInitPostNetworkGroupAssign()
	{
	}

	// Token: 0x060046AF RID: 18095 RVA: 0x001A1010 File Offset: 0x0019F210
	public List<Connection> GetSubscribers()
	{
		if (this.net == null)
		{
			return null;
		}
		if (this.net.group == null)
		{
			return null;
		}
		return this.net.group.subscribers;
	}

	// Token: 0x060046B0 RID: 18096 RVA: 0x001A103C File Offset: 0x0019F23C
	public void KillMessage()
	{
		this.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060046B1 RID: 18097 RVA: 0x001A1048 File Offset: 0x0019F248
	public virtual void AdminKill()
	{
		this.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x060046B2 RID: 18098 RVA: 0x001A1054 File Offset: 0x0019F254
	public virtual void OnKilled()
	{
	}

	// Token: 0x060046B3 RID: 18099 RVA: 0x001A1058 File Offset: 0x0019F258
	public void Kill(global::BaseNetworkable.DestroyMode mode = global::BaseNetworkable.DestroyMode.None)
	{
		if (this.IsDestroyed)
		{
			Debug.LogWarning("Calling kill - but already IsDestroyed!? " + ((this != null) ? this.ToString() : null));
			return;
		}
		if (Interface.CallHook("OnEntityKill", this) != null)
		{
			return;
		}
		Facepunch.Rust.Profiling.EntityProfiler.killed++;
		if (Facepunch.Rust.Profiling.EntityProfiler.mode >= 2)
		{
			Facepunch.Rust.Profiling.EntityProfiler.OnKilled(this);
		}
		base.gameObject.BroadcastOnParentDestroying();
		this.OnKilled();
		this.DoEntityDestroy();
		this.TerminateOnClient(mode);
		this.TerminateOnServer();
		this.EntityDestroy();
	}

	// Token: 0x060046B4 RID: 18100 RVA: 0x001A10E0 File Offset: 0x0019F2E0
	public void KillAsMapEntity()
	{
		if (this.IsFullySpawned())
		{
			this.Kill(global::BaseNetworkable.DestroyMode.None);
			return;
		}
		this.IsDestroyed = true;
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x060046B5 RID: 18101 RVA: 0x001A1104 File Offset: 0x0019F304
	public void TerminateOnClient(global::BaseNetworkable.DestroyMode mode)
	{
		if (this.net == null)
		{
			return;
		}
		if (this.net.group == null)
		{
			return;
		}
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		base.LogEntry<global::BaseNetworkable.DestroyMode>(global::RustLog.EntryType.Network, 2, "Term {0}", mode);
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.EntityDestroy);
		netWrite.EntityID(this.net.ID);
		netWrite.UInt8((byte)mode);
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(this.net.ID) as global::BaseEntity;
			PacketProfiler.LogDetailedOutbound(Message.Type.EntityDestroy, this.net.ID, (baseEntity != null) ? baseEntity.PrefabName : null, (int)netWrite.Length, null, Epoch.Current, true, "");
		}
		netWrite.Send(new SendInfo(this.net.group.subscribers));
		global::GlobalNetworkHandler server = global::GlobalNetworkHandler.server;
		if (server == null)
		{
			return;
		}
		server.OnEntityKilled(this);
	}

	// Token: 0x060046B6 RID: 18102 RVA: 0x001A11F0 File Offset: 0x0019F3F0
	public void TerminateOnServer()
	{
		if (this.net == null)
		{
			return;
		}
		this.InvalidateNetworkCache();
		global::BaseNetworkable.serverEntities.UnregisterID(this);
		Network.Net.sv.DestroyNetworkable(ref this.net);
		base.StopAllCoroutines();
		base.gameObject.SetActive(false);
	}

	// Token: 0x060046B7 RID: 18103 RVA: 0x001A1230 File Offset: 0x0019F430
	internal virtual void DoServerDestroy()
	{
		this.isSpawned = false;
	}

	// Token: 0x060046B8 RID: 18104 RVA: 0x001A123C File Offset: 0x0019F43C
	public virtual bool ShouldNetworkTo(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanNetworkTo", this, player);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.net.group == null || player.net.subscriber.IsSubscribed(this.net.group);
	}

	// Token: 0x060046B9 RID: 18105 RVA: 0x001A1290 File Offset: 0x0019F490
	public void SendNetworkGroupChange()
	{
		if (!this.isSpawned)
		{
			return;
		}
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net.group == null)
		{
			Debug.LogWarning(this.ToString() + " changed its network group to null");
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.GroupChange);
		netWrite.EntityID(this.net.ID);
		netWrite.GroupID(this.net.group.ID);
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(this.net.ID) as global::BaseEntity;
			PacketProfiler.LogDetailedOutbound(Message.Type.GroupChange, this.net.ID, (baseEntity != null) ? baseEntity.PrefabName : null, (int)netWrite.Length, null, Epoch.Current, true, "Group: " + this.net.group.ID.ToString());
		}
		netWrite.Send(new SendInfo(this.net.group.subscribers));
	}

	// Token: 0x060046BA RID: 18106 RVA: 0x001A139C File Offset: 0x0019F59C
	public void SendAsSnapshot(Connection connection, bool ordered = true)
	{
		if (Interface.CallHook("OnEntitySnapshot", this, connection) != null)
		{
			return;
		}
		NetWrite netWrite = Network.Net.sv.StartWrite();
		uint num;
		if (!ordered)
		{
			num = uint.MaxValue;
		}
		else
		{
			uint num2 = connection.validate.entityUpdates + 1U;
			connection.validate.entityUpdates = num2;
			num = num2;
		}
		uint val = num;
		global::BaseNetworkable.SaveInfo saveInfo = new global::BaseNetworkable.SaveInfo
		{
			forConnection = connection,
			forDisk = false
		};
		netWrite.PacketID(Message.Type.Entities);
		netWrite.UInt32(val);
		this.ToStreamForNetwork(netWrite, saveInfo);
		netWrite.Send(new SendInfo(connection));
		if (DemoConVars.ServerDemosEnabled)
		{
			this.lastDemoIndex = Network.Net.sv.serverDemos.DemoCount;
		}
	}

	// Token: 0x060046BB RID: 18107 RVA: 0x001A1438 File Offset: 0x0019F638
	public void SendAsSnapshot(Connection connection, NetWrite write, bool ordered = true)
	{
		uint num;
		if (!ordered)
		{
			num = uint.MaxValue;
		}
		else
		{
			uint num2 = connection.validate.entityUpdates + 1U;
			connection.validate.entityUpdates = num2;
			num = num2;
		}
		uint val = num;
		if (Interface.CallHook("OnEntitySnapshot", this, connection) != null)
		{
			return;
		}
		global::BaseNetworkable.SaveInfo saveInfo = new global::BaseNetworkable.SaveInfo
		{
			forConnection = connection,
			forDisk = false
		};
		write.PacketID(Message.Type.Entities);
		write.UInt32(val);
		this.ToStreamForNetwork(write, saveInfo);
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(this.net.ID) as global::BaseEntity;
			PacketProfiler.LogDetailedOutbound(Message.Type.Entities, this.net.ID, (baseEntity != null) ? baseEntity.PrefabName : null, (int)write.Length, null, Epoch.Current, true, "");
		}
		write.Send(new SendInfo(connection));
		if (DemoConVars.ServerDemosEnabled)
		{
			this.lastDemoIndex = Network.Net.sv.serverDemos.DemoCount;
		}
	}

	// Token: 0x060046BC RID: 18108 RVA: 0x001A1524 File Offset: 0x0019F724
	public void SendAsSnapshotWithChildren(global::BasePlayer player, bool ordered = true)
	{
		Connection connection = player.net.connection;
		this.SendAsSnapshot(connection, ordered);
		global::BaseNetworkable.<SendAsSnapshotWithChildren>g__SendChildren|129_0(this.children, player, ordered);
	}

	// Token: 0x060046BD RID: 18109 RVA: 0x001A1554 File Offset: 0x0019F754
	public void SendDemoTransientEntity()
	{
		if (!DemoConVars.ServerDemosEnabled)
		{
			return;
		}
		global::BaseEntity baseEntity = this as global::BaseEntity;
		if (!baseEntity.enableSaving && this.lastDemoIndex != Network.Net.sv.serverDemos.DemoCount)
		{
			this.lastDemoIndex = Network.Net.sv.serverDemos.DemoCount;
			NetWrite netWrite = Network.Net.sv.StartWrite();
			netWrite.PacketID(Message.Type.DemoTransientEntities);
			global::BaseNetworkable.SaveInfo saveInfo = new global::BaseNetworkable.SaveInfo
			{
				forDisk = true
			};
			bool flag = true;
			try
			{
				this.ToStream(netWrite, saveInfo);
			}
			catch (Exception exception)
			{
				Debug.LogError(string.Format("ServerDemo: Failed to take a snapshot of transient ${0}[${1}]", baseEntity.ShortPrefabName, this.net.ID), baseEntity);
				Debug.LogException(exception, this);
				flag = false;
			}
			if (flag)
			{
				Network.Net.sv.EnqueueToDemoThread(new DemoQueueItem(netWrite)
				{
					IgnoreNoConnections = true
				});
			}
			netWrite.RemoveReference();
		}
	}

	// Token: 0x060046BE RID: 18110 RVA: 0x001A1644 File Offset: 0x0019F844
	public void SendNetworkUpdate(global::BasePlayer.NetworkQueue queue = global::BasePlayer.NetworkQueue.Update)
	{
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		if (this.IsDestroyed)
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (!this.isSpawned)
		{
			return;
		}
		using (TimeWarning.New("SendNetworkUpdate", 0))
		{
			base.LogEntry(global::RustLog.EntryType.Network, 3, "SendNetworkUpdate");
			this.InvalidateNetworkCache();
			List<Connection> subscribers = this.GetSubscribers();
			if (subscribers != null && subscribers.Count > 0)
			{
				for (int i = 0; i < subscribers.Count; i++)
				{
					global::BasePlayer basePlayer = subscribers[i].player as global::BasePlayer;
					if (!(basePlayer == null) && this.ShouldNetworkTo(basePlayer))
					{
						basePlayer.QueueUpdate(queue, this);
					}
				}
			}
		}
		base.gameObject.SendOnSendNetworkUpdate(this as global::BaseEntity);
	}

	// Token: 0x060046BF RID: 18111 RVA: 0x001A1718 File Offset: 0x0019F918
	public void SendNetworkUpdateImmediate()
	{
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		if (this.IsDestroyed)
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (!this.isSpawned)
		{
			return;
		}
		using (TimeWarning.New("SendNetworkUpdateImmediate", 0))
		{
			base.LogEntry(global::RustLog.EntryType.Network, 3, "SendNetworkUpdateImmediate");
			this.InvalidateNetworkCache();
			List<Connection> subscribers = this.GetSubscribers();
			if (subscribers != null && subscribers.Count > 0)
			{
				for (int i = 0; i < subscribers.Count; i++)
				{
					Connection connection = subscribers[i];
					global::BasePlayer basePlayer = connection.player as global::BasePlayer;
					if (!(basePlayer == null) && this.ShouldNetworkTo(basePlayer))
					{
						this.SendAsSnapshot(connection, true);
					}
				}
			}
		}
		base.gameObject.SendOnSendNetworkUpdate(this as global::BaseEntity);
	}

	// Token: 0x060046C0 RID: 18112 RVA: 0x001A17F4 File Offset: 0x0019F9F4
	public void SendNetworkUpdate_Position()
	{
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		if (this.IsDestroyed)
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (!this.isSpawned)
		{
			return;
		}
		using (TimeWarning.New("SendNetworkUpdate_Position", 0))
		{
			base.LogEntry(global::RustLog.EntryType.Network, 3, "SendNetworkUpdate_Position");
			List<Connection> list = this.GetSubscribers();
			if (list != null && list.Count > 0)
			{
				if (global::ServerOcclusion.OcclusionEnabled && this.SupportsServerOcclusion())
				{
					List<Connection> list2 = Facepunch.Pool.Get<List<Connection>>();
					foreach (Connection connection in list)
					{
						global::BasePlayer basePlayer = connection.player as global::BasePlayer;
						if (!(basePlayer == null) && this.ShouldNetworkTo(basePlayer))
						{
							list2.Add(connection);
						}
					}
					list = list2;
				}
				if (list.Count > 0)
				{
					this.SendDemoTransientEntity();
					NetWrite netWrite = Network.Net.sv.StartWrite();
					netWrite.PacketID(Message.Type.EntityPosition);
					netWrite.EntityID(this.net.ID);
					NetWrite netWrite2 = netWrite;
					Vector3 vector = this.GetNetworkPosition();
					netWrite2.Vector3(vector);
					NetWrite netWrite3 = netWrite;
					vector = this.GetNetworkRotation().eulerAngles;
					netWrite3.Vector3(vector);
					netWrite.Float(this.GetNetworkTime());
					NetworkableId uid = this.parentEntity.uid;
					if (uid.IsValid)
					{
						netWrite.EntityID(uid);
					}
					SendInfo info = new SendInfo(list)
					{
						method = SendMethod.ReliableUnordered,
						priority = Priority.Immediate
					};
					netWrite.Send(info);
				}
				if (global::ServerOcclusion.OcclusionEnabled && this.SupportsServerOcclusion())
				{
					Facepunch.Pool.FreeUnmanaged<Connection>(ref list);
				}
			}
		}
	}

	// Token: 0x060046C1 RID: 18113 RVA: 0x001A19D8 File Offset: 0x0019FBD8
	public void ToStream(Stream stream, global::BaseNetworkable.SaveInfo saveInfo)
	{
		using (saveInfo.msg = Facepunch.Pool.Get<ProtoBuf.Entity>())
		{
			this.Save(saveInfo);
			if (saveInfo.msg.baseEntity == null)
			{
				Debug.LogError(((this != null) ? this.ToString() : null) + ": ToStream - no BaseEntity!?");
			}
			if (saveInfo.msg.baseNetworkable == null)
			{
				Debug.LogError(((this != null) ? this.ToString() : null) + ": ToStream - no baseNetworkable!?");
			}
			Interface.CallHook("IOnEntitySaved", this, saveInfo);
			saveInfo.msg.WriteToStream(stream, false, 2097152);
			this.PostSave(saveInfo);
		}
	}

	// Token: 0x060046C2 RID: 18114 RVA: 0x001A1A98 File Offset: 0x0019FC98
	public virtual bool CanUseNetworkCache(Connection connection)
	{
		return ConVar.Server.netcache;
	}

	// Token: 0x17000547 RID: 1351
	// (get) Token: 0x060046C3 RID: 18115 RVA: 0x001A1AA0 File Offset: 0x0019FCA0
	public bool HasNetworkCache
	{
		get
		{
			return this._NetworkCache != null;
		}
	}

	// Token: 0x060046C4 RID: 18116 RVA: 0x001A1AAC File Offset: 0x0019FCAC
	public void ToStreamForNetwork(Stream stream, global::BaseNetworkable.SaveInfo saveInfo)
	{
		if (!this.CanUseNetworkCache(saveInfo.forConnection))
		{
			this.ToStream(stream, saveInfo);
			return;
		}
		if (this._NetworkCache == null)
		{
			this._NetworkCache = ((global::BaseNetworkable.EntityMemoryStreamPool.Count > 0) ? (this._NetworkCache = global::BaseNetworkable.EntityMemoryStreamPool.Dequeue()) : new MemoryStream(8));
			this.ToStream(this._NetworkCache, saveInfo);
			ConVar.Server.netcachesize += (int)this._NetworkCache.Length;
		}
		this._NetworkCache.WriteTo(stream);
	}

	// Token: 0x060046C5 RID: 18117 RVA: 0x001A1B38 File Offset: 0x0019FD38
	public void InvalidateNetworkCache()
	{
		using (TimeWarning.New("InvalidateNetworkCache", 0))
		{
			if (this._SaveCache != null)
			{
				ConVar.Server.savecachesize -= (int)this._SaveCache.Length;
				this._SaveCache.SetLength(0L);
				this._SaveCache.Position = 0L;
				global::BaseNetworkable.EntityMemoryStreamPool.Enqueue(this._SaveCache);
				this._SaveCache = null;
			}
			if (this._NetworkCache != null)
			{
				ConVar.Server.netcachesize -= (int)this._NetworkCache.Length;
				this._NetworkCache.SetLength(0L);
				this._NetworkCache.Position = 0L;
				global::BaseNetworkable.EntityMemoryStreamPool.Enqueue(this._NetworkCache);
				this._NetworkCache = null;
			}
			base.LogEntry(global::RustLog.EntryType.Network, 3, "InvalidateNetworkCache");
		}
	}

	// Token: 0x060046C6 RID: 18118 RVA: 0x001A1C1C File Offset: 0x0019FE1C
	public MemoryStream GetSaveCache()
	{
		if (this._SaveCache == null)
		{
			if (global::BaseNetworkable.EntityMemoryStreamPool.Count > 0)
			{
				this._SaveCache = global::BaseNetworkable.EntityMemoryStreamPool.Dequeue();
			}
			else
			{
				this._SaveCache = new MemoryStream(8);
			}
			global::BaseNetworkable.SaveInfo saveInfo = new global::BaseNetworkable.SaveInfo
			{
				forDisk = true
			};
			this.ToStream(this._SaveCache, saveInfo);
			ConVar.Server.savecachesize += (int)this._SaveCache.Length;
		}
		return this._SaveCache;
	}

	// Token: 0x060046C7 RID: 18119 RVA: 0x001A1C98 File Offset: 0x0019FE98
	public virtual void UpdateNetworkGroup()
	{
		Assert.IsTrue(this.isServer, "UpdateNetworkGroup called on clientside entity!");
		if (this.net == null)
		{
			return;
		}
		using (TimeWarning.New("UpdateGroups", 0))
		{
			if (this.net.UpdateGroups(base.transform.position))
			{
				this.SendNetworkGroupChange();
			}
		}
	}

	// Token: 0x17000548 RID: 1352
	// (get) Token: 0x060046C8 RID: 18120 RVA: 0x001A1D04 File Offset: 0x0019FF04
	public global::ServerOcclusion.Group OcclusionGroup
	{
		get
		{
			return this.occlusionGroup;
		}
	}

	// Token: 0x17000549 RID: 1353
	// (get) Token: 0x060046C9 RID: 18121 RVA: 0x001A1D0C File Offset: 0x0019FF0C
	public ListHashSet<global::BaseNetworkable> OcclusionGroupRefs
	{
		get
		{
			return this.occlusionGroupRefs;
		}
	}

	// Token: 0x060046CA RID: 18122 RVA: 0x001A1D14 File Offset: 0x0019FF14
	public virtual bool SupportsServerOcclusion()
	{
		return false;
	}

	// Token: 0x060046CB RID: 18123 RVA: 0x001A1D18 File Offset: 0x0019FF18
	protected void OcclusionInitGroup(bool canBeInAGroup)
	{
		Debug.Assert(!global::ServerOcclusion.DisableNewOcclusionGroups);
		if (this.occlusionGroup != null)
		{
			return;
		}
		this.occlusionGroup = Facepunch.Pool.Get<global::ServerOcclusion.Group>();
		this.occlusionGroup.Add(this);
		this.OcclusionAddGroupRef(this);
		global::ServerOcclusion.Group group;
		if (!global::ServerOcclusion.Occludees.TryGetValue(this.net.group, out group) || !group.Contains(this))
		{
			this.OcclusionEnterGroup(this.net.group);
			foreach (Connection connection in this.net.group.subscribers)
			{
				if (connection != this.net.connection)
				{
					global::BaseNetworkable baseNetworkable = connection.player as global::BaseNetworkable;
					baseNetworkable.occlusionGroup.Add(this);
					this.OcclusionAddGroupRef(baseNetworkable);
				}
			}
		}
	}

	// Token: 0x060046CC RID: 18124 RVA: 0x001A1E08 File Offset: 0x001A0008
	protected void OcclusionTransitionNetGroup(Group oldGroup, Group newGroup)
	{
		if (global::ServerOcclusion.DisableNewOcclusionGroups)
		{
			global::BaseNetworkable.<OcclusionTransitionNetGroup>g__OldFlow|154_0(this);
			return;
		}
		global::BaseNetworkable.<OcclusionTransitionNetGroup>g__NewFlow|154_1(this, oldGroup, newGroup);
	}

	// Token: 0x060046CD RID: 18125 RVA: 0x001A1E20 File Offset: 0x001A0020
	private void OcclusionEnterGroup(Group newGroup)
	{
		global::ServerOcclusion.Group group;
		if (!global::ServerOcclusion.Occludees.TryGetValue(newGroup, out group))
		{
			group = Facepunch.Pool.Get<global::ServerOcclusion.Group>();
			global::ServerOcclusion.Occludees[newGroup] = group;
		}
		group.TryAdd(this);
	}

	// Token: 0x060046CE RID: 18126 RVA: 0x001A1E58 File Offset: 0x001A0058
	private void OcclusionLeaveGroup(Group oldGroup)
	{
		if (oldGroup == null)
		{
			return;
		}
		global::ServerOcclusion.Group group;
		if (global::ServerOcclusion.Occludees.TryGetValue(oldGroup, out group))
		{
			this.OcclusionLeaveOcclGroup(group);
			if (group.IsEmpty<global::BaseNetworkable>())
			{
				global::ServerOcclusion.Occludees.Remove(oldGroup);
				Facepunch.Pool.Free<global::ServerOcclusion.Group>(ref group);
			}
		}
	}

	// Token: 0x060046CF RID: 18127 RVA: 0x001A1E9C File Offset: 0x001A009C
	private void OcclusionOnDestroy(Group oldGroup)
	{
		this.OcclusionLeaveGroup(oldGroup);
		this.occlusionGroup.Remove(this);
		this.OcclusionRemoveGroupRef(this);
		foreach (global::BaseNetworkable baseNetworkable in this.occlusionGroup)
		{
			baseNetworkable.OcclusionRemoveGroupRef(this);
		}
		Facepunch.Pool.Free<global::ServerOcclusion.Group>(ref this.occlusionGroup);
		while (this.occlusionGroupRefs != null && !this.occlusionGroupRefs.IsEmpty<global::BaseNetworkable>())
		{
			this.occlusionGroupRefs[0].OcclusionLeavePlayersGroup(this);
		}
	}

	// Token: 0x060046D0 RID: 18128 RVA: 0x001A1F40 File Offset: 0x001A0140
	private bool OcclusionLeaveOcclGroup(global::ServerOcclusion.Group globalGroup)
	{
		return globalGroup.Remove(this);
	}

	// Token: 0x060046D1 RID: 18129 RVA: 0x001A1F4C File Offset: 0x001A014C
	public void OcclusionSubscribedTo(Group group)
	{
		if (global::ServerOcclusion.DisableNewOcclusionGroups)
		{
			global::BaseNetworkable.<OcclusionSubscribedTo>g__OldFlow|159_0(this, group);
			return;
		}
		global::BaseNetworkable.<OcclusionSubscribedTo>g__NewFlow|159_1(this, group);
	}

	// Token: 0x060046D2 RID: 18130 RVA: 0x001A1F64 File Offset: 0x001A0164
	private void OcclusionUnsubscribedFrom(Group group)
	{
		if (global::ServerOcclusion.DisableNewOcclusionGroups)
		{
			global::BaseNetworkable.<OcclusionUnsubscribedFrom>g__OldFlow|160_0(this, group);
			return;
		}
		global::BaseNetworkable.<OcclusionUnsubscribedFrom>g__NewFlow|160_1(this, group);
	}

	// Token: 0x060046D3 RID: 18131 RVA: 0x001A1F7C File Offset: 0x001A017C
	protected virtual bool OcclusionLeavePlayersGroup(global::BaseNetworkable other)
	{
		bool flag = this.occlusionGroup.Remove(other);
		if (flag)
		{
			other.OcclusionRemoveGroupRef(this);
		}
		return flag;
	}

	// Token: 0x060046D4 RID: 18132 RVA: 0x001A1F94 File Offset: 0x001A0194
	private void OcclusionAddGroupRef(global::BaseNetworkable other)
	{
		if (this.occlusionGroupRefs == null)
		{
			this.occlusionGroupRefs = Facepunch.Pool.Get<ListHashSet<global::BaseNetworkable>>();
		}
		this.occlusionGroupRefs.TryAdd(other);
	}

	// Token: 0x060046D5 RID: 18133 RVA: 0x001A1FB8 File Offset: 0x001A01B8
	private void OcclusionRemoveGroupRef(global::BaseNetworkable other)
	{
		this.occlusionGroupRefs.Remove(other);
		if (this.occlusionGroupRefs.IsEmpty<global::BaseNetworkable>())
		{
			Facepunch.Pool.FreeUnmanaged<global::BaseNetworkable>(ref this.occlusionGroupRefs);
		}
	}

	// Token: 0x060046D6 RID: 18134 RVA: 0x001A1FE0 File Offset: 0x001A01E0
	protected void OcclusionOldRemoveFromOcclusion()
	{
		if (this.occlusionGroup != null && this.net.group != null)
		{
			ulong value = this.net.ID.Value;
			foreach (global::BaseNetworkable baseNetworkable in this.occlusionGroup)
			{
				global::BasePlayer basePlayer = baseNetworkable as global::BasePlayer;
				if (basePlayer != null)
				{
					basePlayer.lastPlayerVisibility.Remove(value);
				}
			}
			this.occlusionGroup = null;
			ListHashSet<Group> listHashSet = Facepunch.Pool.Get<ListHashSet<Group>>();
			this.net.SubStrategy.GatherSubscriptions(this.net, listHashSet);
			foreach (Group key in listHashSet)
			{
				global::ServerOcclusion.Group group;
				if (global::ServerOcclusion.Occludees.TryGetValue(key, out group))
				{
					group.Remove(this);
					if (group.Count == 0)
					{
						global::ServerOcclusion.Occludees.Remove(key);
					}
				}
			}
			Facepunch.Pool.FreeUnmanaged<Group>(ref listHashSet);
		}
		global::BasePlayer basePlayer2 = this as global::BasePlayer;
		basePlayer2.lastPlayerVisibility.Clear();
		if (basePlayer2.unoccludedSubscribers != null)
		{
			Facepunch.Pool.FreeUnmanaged<Connection>(ref basePlayer2.unoccludedSubscribers);
		}
	}

	// Token: 0x060046D7 RID: 18135 RVA: 0x001A2130 File Offset: 0x001A0330
	protected void OcclusionOnDisconnect()
	{
		foreach (global::BaseNetworkable baseNetworkable in this.occlusionGroup)
		{
			if (!(baseNetworkable == this))
			{
				baseNetworkable.OcclusionRemoveGroupRef(this);
			}
		}
		this.occlusionGroup.Clear();
		this.occlusionGroup.Add(this);
	}

	// Token: 0x060046DB RID: 18139 RVA: 0x001A2204 File Offset: 0x001A0404
	[CompilerGenerated]
	internal static void <SendAsSnapshotWithChildren>g__SendChildren|129_0(List<global::BaseEntity> children, global::BasePlayer player, bool ordered)
	{
		Connection connection = player.net.connection;
		foreach (global::BaseEntity baseEntity in children)
		{
			if (baseEntity.ShouldNetworkTo(player))
			{
				baseEntity.SendAsSnapshot(connection, ordered);
				global::BaseNetworkable.<SendAsSnapshotWithChildren>g__SendChildren|129_0(baseEntity.children, player, ordered);
			}
		}
	}

	// Token: 0x060046DC RID: 18140 RVA: 0x001A2278 File Offset: 0x001A0478
	[CompilerGenerated]
	internal static void <OcclusionTransitionNetGroup>g__OldFlow|154_0(global::BaseNetworkable networkable)
	{
		if (networkable.net.group == null)
		{
			networkable.occlusionGroup = null;
			return;
		}
		global::ServerOcclusion.Group group;
		if (global::ServerOcclusion.Occludees.TryGetValue(networkable.net.group, out group))
		{
			networkable.occlusionGroup = group;
			return;
		}
		networkable.occlusionGroup = null;
	}

	// Token: 0x060046DD RID: 18141 RVA: 0x001A22C4 File Offset: 0x001A04C4
	[CompilerGenerated]
	internal static void <OcclusionTransitionNetGroup>g__NewFlow|154_1(global::BaseNetworkable networkable, Group oldGroup, Group newGroup)
	{
		if (newGroup == null)
		{
			if (networkable.occlusionGroup != null)
			{
				networkable.OcclusionOnDestroy(oldGroup);
			}
			return;
		}
		networkable.OcclusionLeaveGroup(oldGroup);
		networkable.OcclusionEnterGroup(newGroup);
		List<Connection> list = null;
		List<Connection> list2 = null;
		bool flag = !oldGroup.subscribers.IsEmpty<Connection>();
		bool flag2 = !newGroup.subscribers.IsEmpty<Connection>();
		if (flag && flag2)
		{
			list = Facepunch.Pool.Get<List<Connection>>();
			list2 = Facepunch.Pool.Get<List<Connection>>();
			oldGroup.subscribers.Compare(newGroup.subscribers, list, list2, null);
		}
		else if (flag)
		{
			list2 = oldGroup.subscribers;
		}
		else if (flag2)
		{
			list = newGroup.subscribers;
		}
		if (list != null)
		{
			foreach (Connection connection in list)
			{
				if (connection != networkable.net.connection)
				{
					global::BaseNetworkable baseNetworkable = connection.player as global::BaseNetworkable;
					baseNetworkable.occlusionGroup.Add(networkable);
					networkable.OcclusionAddGroupRef(baseNetworkable);
				}
			}
			if (list != newGroup.subscribers)
			{
				Facepunch.Pool.FreeUnmanaged<Connection>(ref list);
			}
		}
		if (list2 != null)
		{
			foreach (Connection connection2 in list2)
			{
				if (connection2 != networkable.net.connection)
				{
					(connection2.player as global::BaseNetworkable).OcclusionLeavePlayersGroup(networkable);
				}
			}
			if (list2 != oldGroup.subscribers)
			{
				Facepunch.Pool.FreeUnmanaged<Connection>(ref list2);
			}
		}
	}

	// Token: 0x060046DE RID: 18142 RVA: 0x001A2440 File Offset: 0x001A0640
	[CompilerGenerated]
	internal static void <OcclusionSubscribedTo>g__OldFlow|159_0(global::BaseNetworkable networkable, Group group)
	{
		global::ServerOcclusion.Group group2;
		if (global::ServerOcclusion.Occludees.TryGetValue(group, out group2))
		{
			group2.TryAdd(networkable);
			return;
		}
		global::ServerOcclusion.Occludees[group] = new global::ServerOcclusion.Group
		{
			networkable
		};
	}

	// Token: 0x060046DF RID: 18143 RVA: 0x001A247C File Offset: 0x001A067C
	[CompilerGenerated]
	internal static void <OcclusionSubscribedTo>g__NewFlow|159_1(global::BaseNetworkable networkable, Group group)
	{
		global::ServerOcclusion.Group group2;
		if (global::ServerOcclusion.Occludees.TryGetValue(group, out group2))
		{
			foreach (global::BaseNetworkable baseNetworkable in group2)
			{
				if (networkable != baseNetworkable)
				{
					networkable.occlusionGroup.Add(baseNetworkable);
					baseNetworkable.OcclusionAddGroupRef(networkable);
				}
			}
		}
	}

	// Token: 0x060046E0 RID: 18144 RVA: 0x001A24EC File Offset: 0x001A06EC
	[CompilerGenerated]
	internal static void <OcclusionUnsubscribedFrom>g__OldFlow|160_0(global::BaseNetworkable networkable, Group group)
	{
		global::ServerOcclusion.Group group2;
		if (global::ServerOcclusion.Occludees.TryGetValue(group, out group2))
		{
			group2.Remove(networkable);
			int count = group2.Count;
			if (count == 0)
			{
				global::ServerOcclusion.Occludees.Remove(group);
			}
			if (global::BasePlayer.UseOcclusionV2 && count > 0)
			{
				ulong value = networkable.net.ID.Value;
				global::BasePlayer basePlayer = networkable as global::BasePlayer;
				foreach (global::BaseNetworkable baseNetworkable in group2)
				{
					global::BasePlayer basePlayer2 = baseNetworkable as global::BasePlayer;
					if (!(basePlayer2 == null))
					{
						basePlayer2.lastPlayerVisibility.Remove(value);
						basePlayer.lastPlayerVisibility.Remove(basePlayer2.net.ID.Value);
					}
				}
			}
		}
	}

	// Token: 0x060046E1 RID: 18145 RVA: 0x001A25C8 File Offset: 0x001A07C8
	[CompilerGenerated]
	internal static void <OcclusionUnsubscribedFrom>g__NewFlow|160_1(global::BaseNetworkable networkable, Group group)
	{
		global::ServerOcclusion.Group group2;
		if (global::ServerOcclusion.Occludees.TryGetValue(group, out group2))
		{
			foreach (global::BaseNetworkable baseNetworkable in group2)
			{
				if (networkable != baseNetworkable)
				{
					networkable.OcclusionLeavePlayersGroup(baseNetworkable);
				}
			}
		}
	}

	// Token: 0x0400337A RID: 13178
	[Header("BaseNetworkable")]
	[ReadOnly]
	public uint prefabID;

	// Token: 0x0400337B RID: 13179
	[Tooltip("If enabled the entity will send to everyone on the server - regardless of position")]
	public bool globalBroadcast;

	// Token: 0x0400337C RID: 13180
	[Tooltip("What region of the server should the entity globally network to")]
	public global::GlobalNetworkBehavior globalNetworkBehavior;

	// Token: 0x0400337D RID: 13181
	[Tooltip("Global broadcast a cut down version of the entity to show buildings across the map")]
	public bool globalBuildingBlock;

	// Token: 0x0400337E RID: 13182
	[NonSerialized]
	public Networkable net;

	// Token: 0x0400337F RID: 13183
	[NonSerialized]
	private global::BaseEntity _prefab;

	// Token: 0x04003381 RID: 13185
	private string _prefabName;

	// Token: 0x04003382 RID: 13186
	private string _prefabNameWithoutExtension;

	// Token: 0x04003383 RID: 13187
	public static global::BaseNetworkable.EntityRealm serverEntities = new global::BaseNetworkable.EntityRealmServer();

	// Token: 0x04003384 RID: 13188
	private const bool isServersideEntity = true;

	// Token: 0x04003385 RID: 13189
	public static List<Connection> connectionsInSphereList = new List<Connection>();

	// Token: 0x04003386 RID: 13190
	public List<Component> postNetworkUpdateComponents = new List<Component>();

	// Token: 0x04003387 RID: 13191
	public bool _limitedNetworking;

	// Token: 0x04003388 RID: 13192
	[NonSerialized]
	public global::EntityRef parentEntity;

	// Token: 0x04003389 RID: 13193
	[NonSerialized]
	public readonly List<global::BaseEntity> children = new List<global::BaseEntity>();

	// Token: 0x0400338A RID: 13194
	[NonSerialized]
	public bool canTriggerParent = true;

	// Token: 0x0400338B RID: 13195
	public int creationFrame;

	// Token: 0x0400338C RID: 13196
	public bool isSpawned;

	// Token: 0x0400338D RID: 13197
	private int lastDemoIndex = -1;

	// Token: 0x0400338E RID: 13198
	public MemoryStream _NetworkCache;

	// Token: 0x0400338F RID: 13199
	public static Queue<MemoryStream> EntityMemoryStreamPool = new Queue<MemoryStream>();

	// Token: 0x04003390 RID: 13200
	private MemoryStream _SaveCache;

	// Token: 0x04003391 RID: 13201
	private global::ServerOcclusion.Group occlusionGroup;

	// Token: 0x04003392 RID: 13202
	private ListHashSet<global::BaseNetworkable> occlusionGroupRefs;

	// Token: 0x020007CE RID: 1998
	public struct SaveInfo
	{
		// Token: 0x060046E2 RID: 18146 RVA: 0x001A262C File Offset: 0x001A082C
		internal bool SendingTo(Connection ownerConnection)
		{
			return ownerConnection != null && this.forConnection != null && this.forConnection == ownerConnection;
		}

		// Token: 0x04003393 RID: 13203
		public ProtoBuf.Entity msg;

		// Token: 0x04003394 RID: 13204
		public bool forDisk;

		// Token: 0x04003395 RID: 13205
		public bool forTransfer;

		// Token: 0x04003396 RID: 13206
		public Connection forConnection;
	}

	// Token: 0x020007CF RID: 1999
	public struct LoadInfo
	{
		// Token: 0x04003397 RID: 13207
		public ProtoBuf.Entity msg;

		// Token: 0x04003398 RID: 13208
		public bool fromDisk;

		// Token: 0x04003399 RID: 13209
		public bool fromCopy;

		// Token: 0x0400339A RID: 13210
		public bool fromTransfer;
	}

	// Token: 0x020007D0 RID: 2000
	public class EntityRealmServer : global::BaseNetworkable.EntityRealm
	{
		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060046E3 RID: 18147 RVA: 0x001A2648 File Offset: 0x001A0848
		protected override Manager visibilityManager
		{
			get
			{
				if (Network.Net.sv == null)
				{
					return null;
				}
				return Network.Net.sv.visibility;
			}
		}
	}

	// Token: 0x020007D1 RID: 2001
	public abstract class EntityRealm : IEnumerable<global::BaseNetworkable>, IEnumerable
	{
		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060046E5 RID: 18149 RVA: 0x001A2668 File Offset: 0x001A0868
		public int Count
		{
			get
			{
				return this.entityList.Get().Count;
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060046E6 RID: 18150
		protected abstract Manager visibilityManager { get; }

		// Token: 0x060046E7 RID: 18151 RVA: 0x001A267C File Offset: 0x001A087C
		public bool Contains(NetworkableId uid)
		{
			return this.entityList.Get().Contains(uid);
		}

		// Token: 0x060046E8 RID: 18152 RVA: 0x001A2690 File Offset: 0x001A0890
		public global::BaseNetworkable Find(NetworkableId uid)
		{
			global::BaseNetworkable result = null;
			if (!this.entityList.Get().TryGetValue(uid, out result))
			{
				return null;
			}
			return result;
		}

		// Token: 0x060046E9 RID: 18153 RVA: 0x001A26B8 File Offset: 0x001A08B8
		public bool TryGetEntity(NetworkableId uid, out global::BaseEntity entity)
		{
			entity = null;
			global::BaseNetworkable baseNetworkable;
			if (this.entityList.Get().TryGetValue(uid, out baseNetworkable))
			{
				global::BaseEntity baseEntity = baseNetworkable as global::BaseEntity;
				if (baseEntity != null)
				{
					entity = baseEntity;
					return true;
				}
			}
			return false;
		}

		// Token: 0x060046EA RID: 18154 RVA: 0x001A26F0 File Offset: 0x001A08F0
		public void RegisterID(global::BaseNetworkable ent)
		{
			if (ent.net != null)
			{
				ListDictionary<NetworkableId, global::BaseNetworkable> listDictionary = this.entityList.Get();
				if (listDictionary.Contains(ent.net.ID))
				{
					listDictionary[ent.net.ID] = ent;
					return;
				}
				listDictionary.Add(ent.net.ID, ent);
			}
		}

		// Token: 0x060046EB RID: 18155 RVA: 0x001A274C File Offset: 0x001A094C
		public void UnregisterID(global::BaseNetworkable ent)
		{
			if (ent.net != null)
			{
				this.entityList.Get().Remove(ent.net.ID);
			}
		}

		// Token: 0x060046EC RID: 18156 RVA: 0x001A2774 File Offset: 0x001A0974
		public Group FindGroup(uint uid)
		{
			Manager visibilityManager = this.visibilityManager;
			if (visibilityManager == null)
			{
				return null;
			}
			return visibilityManager.Get(uid);
		}

		// Token: 0x060046ED RID: 18157 RVA: 0x001A2794 File Offset: 0x001A0994
		public Group TryFindGroup(uint uid)
		{
			Manager visibilityManager = this.visibilityManager;
			if (visibilityManager == null)
			{
				return null;
			}
			return visibilityManager.TryGet(uid);
		}

		// Token: 0x060046EE RID: 18158 RVA: 0x001A27B4 File Offset: 0x001A09B4
		public void FindInGroup(uint uid, List<global::BaseNetworkable> list)
		{
			Group group = this.TryFindGroup(uid);
			if (group == null)
			{
				return;
			}
			int count = group.networkables.Values.Count;
			Networkable[] buffer = group.networkables.Values.Buffer;
			for (int i = 0; i < count; i++)
			{
				Networkable networkable = buffer[i];
				global::BaseNetworkable baseNetworkable = this.Find(networkable.ID);
				if (!(baseNetworkable == null) && baseNetworkable.net != null && baseNetworkable.net.group != null)
				{
					if (baseNetworkable.net.group.ID != uid)
					{
						Debug.LogWarning("Group ID mismatch: " + baseNetworkable.ToString());
					}
					else
					{
						list.Add(baseNetworkable);
					}
				}
			}
		}

		// Token: 0x060046EF RID: 18159 RVA: 0x001A2864 File Offset: 0x001A0A64
		public BufferList<global::BaseNetworkable>.Enumerator GetEnumerator()
		{
			return this.entityList.Get().Values.GetEnumerator();
		}

		// Token: 0x060046F0 RID: 18160 RVA: 0x001A287C File Offset: 0x001A0A7C
		IEnumerator<global::BaseNetworkable> IEnumerable<global::BaseNetworkable>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060046F1 RID: 18161 RVA: 0x001A288C File Offset: 0x001A0A8C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060046F2 RID: 18162 RVA: 0x001A289C File Offset: 0x001A0A9C
		public void Clear()
		{
			this.entityList.Get().Clear();
		}

		// Token: 0x0400339B RID: 13211
		public global::HiddenValue<ListDictionary<NetworkableId, global::BaseNetworkable>> entityList = new global::HiddenValue<ListDictionary<NetworkableId, global::BaseNetworkable>>(new ListDictionary<NetworkableId, global::BaseNetworkable>());
	}

	// Token: 0x020007D2 RID: 2002
	public enum DestroyMode : byte
	{
		// Token: 0x0400339D RID: 13213
		None,
		// Token: 0x0400339E RID: 13214
		Gib
	}
}
