using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Math;
using Facepunch.Rust;
using Network;
using Network.Visibility;
using Oxide.Core;
using ProtoBuf;
using Rust;
using Rust.Workshop;
using Spatial;
using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SceneManagement;

// Token: 0x020000B2 RID: 178
public class BaseEntity : global::BaseNetworkable, global::IOnParentSpawning, IPrefabPreProcess
{
	// Token: 0x060010E8 RID: 4328 RVA: 0x0005C2EC File Offset: 0x0005A4EC
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseEntity.OnRpcMessage", 0))
		{
			if (rpc == 1552640099U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - BroadcastSignalFromClient ");
				}
				using (TimeWarning.New("BroadcastSignalFromClient", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.FromOwner.Test(1552640099U, "BroadcastSignalFromClient", this, player, true))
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
							this.BroadcastSignalFromClient(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in BroadcastSignalFromClient", true);
					}
				}
				return true;
			}
			if (rpc == 3645147041U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SV_RequestFile ");
				}
				using (TimeWarning.New("SV_RequestFile", 0))
				{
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
							this.SV_RequestFile(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in SV_RequestFile", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0005C5B4 File Offset: 0x0005A7B4
	public virtual float RealisticMass
	{
		get
		{
			return 100f;
		}
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x0005C5BC File Offset: 0x0005A7BC
	public virtual void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x0005C5C4 File Offset: 0x0005A7C4
	protected void ReceiveCollisionMessages(bool b)
	{
		if (b)
		{
			base.gameObject.transform.GetOrAddComponent<global::EntityCollisionMessage>();
			return;
		}
		base.gameObject.transform.RemoveComponent<global::EntityCollisionMessage>();
	}

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x060010EC RID: 4332 RVA: 0x0005C5EC File Offset: 0x0005A7EC
	public List<global::EntityComponentBase> Components
	{
		get
		{
			if (this._components == null)
			{
				this._components = new List<global::EntityComponentBase>();
				base.GetComponentsInChildren<global::EntityComponentBase>(true, this._components);
			}
			return this._components;
		}
	}

	// Token: 0x060010ED RID: 4333 RVA: 0x0005C614 File Offset: 0x0005A814
	public virtual global::BasePlayer ToPlayer()
	{
		return null;
	}

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x060010EE RID: 4334 RVA: 0x0005C618 File Offset: 0x0005A818
	public virtual bool IsNpc
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x060010EF RID: 4335 RVA: 0x0005C61C File Offset: 0x0005A81C
	public virtual bool AlsoVisCheckParent
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x060010F0 RID: 4336 RVA: 0x0005C620 File Offset: 0x0005A820
	public virtual bool VisibilityPassesThroughParent
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060010F1 RID: 4337 RVA: 0x0005C624 File Offset: 0x0005A824
	public override void InitShared()
	{
		base.InitShared();
		this.InitEntityLinks();
		if (this.Components != null)
		{
			for (int i = 0; i < this.Components.Count; i++)
			{
				if (!(this.Components[i] == null))
				{
					this.Components[i].InitShared();
				}
			}
		}
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x0005C680 File Offset: 0x0005A880
	public override void DestroyShared()
	{
		base.DestroyShared();
		this.FreeEntityLinks();
		this.StopSyncVars();
		if (this._autosaveBuffer != null)
		{
			global::BaseEntity._autosaveBufferPool.Return(this._autosaveBuffer);
		}
		if (this.Components != null)
		{
			for (int i = 0; i < this.Components.Count; i++)
			{
				if (!(this.Components[i] == null))
				{
					this.Components[i].DestroyShared();
				}
			}
		}
	}

	// Token: 0x060010F3 RID: 4339 RVA: 0x0005C6FC File Offset: 0x0005A8FC
	public override void ResetState()
	{
		base.ResetState();
		this.parentBone = 0U;
		this.OwnerID = 0UL;
		this.flags = (global::BaseEntity.Flags)0;
		this.parentEntity = default(global::EntityRef);
		this.ResetSyncVars();
		base.LookupPrefab();
		if (base.isServer)
		{
			this._spawnable = null;
		}
		if (this.Components != null)
		{
			for (int i = 0; i < this.Components.Count; i++)
			{
				if (!(this.Components[i] == null))
				{
					this.Components[i].ResetState();
				}
			}
		}
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x0005C790 File Offset: 0x0005A990
	public virtual float InheritedVelocityScale()
	{
		return 0f;
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x0005C798 File Offset: 0x0005A998
	public virtual bool InheritedVelocityDirection()
	{
		return true;
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x0005C79C File Offset: 0x0005A99C
	public virtual Vector3 GetInheritedProjectileVelocity(Vector3 direction)
	{
		global::BaseEntity baseEntity = this.parentEntity.Get(base.isServer);
		if (baseEntity == null)
		{
			return Vector3.zero;
		}
		if (baseEntity.InheritedVelocityDirection())
		{
			return this.GetParentVelocity() * baseEntity.InheritedVelocityScale();
		}
		return Mathf.Max(Vector3.Dot(this.GetParentVelocity() * baseEntity.InheritedVelocityScale(), direction), 0f) * direction;
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x0005C80C File Offset: 0x0005AA0C
	public virtual Vector3 GetInheritedThrowVelocity(Vector3 direction)
	{
		return this.GetParentVelocity();
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x0005C814 File Offset: 0x0005AA14
	public virtual Vector3 GetInheritedDropVelocity()
	{
		global::BaseEntity baseEntity = this.parentEntity.Get(base.isServer);
		if (!(baseEntity != null))
		{
			return Vector3.zero;
		}
		return baseEntity.GetWorldVelocity();
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x0005C848 File Offset: 0x0005AA48
	public Vector3 GetParentVelocity()
	{
		global::BaseEntity baseEntity = this.parentEntity.Get(base.isServer);
		if (!(baseEntity != null))
		{
			return Vector3.zero;
		}
		return baseEntity.GetWorldVelocity() + (baseEntity.GetAngularVelocity() * base.transform.localPosition - base.transform.localPosition);
	}

	// Token: 0x060010FA RID: 4346 RVA: 0x0005C8A8 File Offset: 0x0005AAA8
	public Vector3 GetWorldVelocity()
	{
		global::BaseEntity baseEntity = this.parentEntity.Get(base.isServer);
		if (!(baseEntity != null))
		{
			return this.GetLocalVelocity();
		}
		return baseEntity.GetWorldVelocity() + (baseEntity.GetAngularVelocity() * base.transform.localPosition - base.transform.localPosition) + baseEntity.transform.TransformDirection(this.GetLocalVelocity());
	}

	// Token: 0x060010FB RID: 4347 RVA: 0x0005C920 File Offset: 0x0005AB20
	public Vector3 GetLocalVelocity()
	{
		if (base.isServer)
		{
			return this.GetLocalVelocityServer();
		}
		return Vector3.zero;
	}

	// Token: 0x060010FC RID: 4348 RVA: 0x0005C938 File Offset: 0x0005AB38
	public Quaternion GetAngularVelocity()
	{
		if (base.isServer)
		{
			return this.GetAngularVelocityServer();
		}
		return Quaternion.identity;
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x0005C950 File Offset: 0x0005AB50
	public virtual OBB WorldSpaceBounds()
	{
		return new OBB(base.transform.position, base.transform.lossyScale, base.transform.rotation, this.bounds);
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x0005C980 File Offset: 0x0005AB80
	public Vector3 PivotPoint()
	{
		return base.transform.position;
	}

	// Token: 0x060010FF RID: 4351 RVA: 0x0005C990 File Offset: 0x0005AB90
	public Vector3 CenterPoint()
	{
		return this.WorldSpaceBounds().position;
	}

	// Token: 0x06001100 RID: 4352 RVA: 0x0005C9A0 File Offset: 0x0005ABA0
	public Vector3 ClosestPoint(Vector3 position)
	{
		return this.WorldSpaceBounds().ClosestPoint(position);
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x0005C9BC File Offset: 0x0005ABBC
	public virtual Vector3 TriggerPoint()
	{
		return this.CenterPoint();
	}

	// Token: 0x06001102 RID: 4354 RVA: 0x0005C9C4 File Offset: 0x0005ABC4
	public float Distance(Vector3 position)
	{
		return (this.ClosestPoint(position) - position).magnitude;
	}

	// Token: 0x06001103 RID: 4355 RVA: 0x0005C9E8 File Offset: 0x0005ABE8
	public float SqrDistance(Vector3 position)
	{
		return (this.ClosestPoint(position) - position).sqrMagnitude;
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x0005CA0C File Offset: 0x0005AC0C
	public float Distance(global::BaseEntity other)
	{
		return this.Distance(other.transform.position);
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x0005CA20 File Offset: 0x0005AC20
	public float SqrDistance(global::BaseEntity other)
	{
		return this.SqrDistance(other.transform.position);
	}

	// Token: 0x06001106 RID: 4358 RVA: 0x0005CA34 File Offset: 0x0005AC34
	public float Distance2D(Vector3 position)
	{
		return (this.ClosestPoint(position) - position).Magnitude2D();
	}

	// Token: 0x06001107 RID: 4359 RVA: 0x0005CA48 File Offset: 0x0005AC48
	public float SqrDistance2D(Vector3 position)
	{
		return (this.ClosestPoint(position) - position).SqrMagnitude2D();
	}

	// Token: 0x06001108 RID: 4360 RVA: 0x0005CA5C File Offset: 0x0005AC5C
	public float Distance2D(global::BaseEntity other)
	{
		return this.Distance(other.transform.position);
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x0005CA70 File Offset: 0x0005AC70
	public float SqrDistance2D(global::BaseEntity other)
	{
		return this.SqrDistance(other.transform.position);
	}

	// Token: 0x0600110A RID: 4362 RVA: 0x0005CA84 File Offset: 0x0005AC84
	public bool IsVisible(Ray ray, int layerMask, float maxDistance)
	{
		if (ray.origin.IsNaNOrInfinity())
		{
			return false;
		}
		if (ray.direction.IsNaNOrInfinity())
		{
			return false;
		}
		if (ray.direction == Vector3.zero)
		{
			return false;
		}
		RaycastHit raycastHit;
		if (!this.WorldSpaceBounds().Trace(ray, out raycastHit, maxDistance))
		{
			return false;
		}
		RaycastHit hit;
		if (global::GamePhysics.Trace(ray, 0f, out hit, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal, null))
		{
			global::BaseEntity entity = hit.GetEntity();
			if (entity == this)
			{
				return true;
			}
			if (entity != null && base.GetParentEntity() && base.GetParentEntity().EqualNetID(entity) && (hit.IsOnLayer(Rust.Layer.Vehicle_Detailed) || this.VisibilityPassesThroughParent))
			{
				return true;
			}
			if (hit.distance <= raycastHit.distance)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600110B RID: 4363 RVA: 0x0005CB4C File Offset: 0x0005AD4C
	public bool IsVisibleSpecificLayers(Vector3 position, Vector3 target, int layerMask, float maxDistance = float.PositiveInfinity)
	{
		Vector3 a = target - position;
		float magnitude = a.magnitude;
		if (magnitude < Mathf.Epsilon)
		{
			return true;
		}
		Vector3 vector = a / magnitude;
		Vector3 b = vector * Mathf.Min(magnitude, 0.01f);
		return this.IsVisible(new Ray(position + b, vector), layerMask, maxDistance);
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x0005CBA4 File Offset: 0x0005ADA4
	public bool IsVisible(Vector3 position, Vector3 target, float maxDistance = float.PositiveInfinity)
	{
		Vector3 a = target - position;
		float magnitude = a.magnitude;
		if (magnitude < Mathf.Epsilon)
		{
			return true;
		}
		Vector3 vector = a / magnitude;
		Vector3 b = vector * Mathf.Min(magnitude, 0.01f);
		maxDistance = Mathf.Min(maxDistance, magnitude + 0.2f);
		return this.IsVisible(new Ray(position + b, vector), 1218519041, maxDistance);
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x0005CC10 File Offset: 0x0005AE10
	public bool IsVisible(Vector3 position, float maxDistance = float.PositiveInfinity)
	{
		Vector3 target = this.CenterPoint();
		if (this.IsVisible(position, target, maxDistance))
		{
			return true;
		}
		Vector3 target2 = this.ClosestPoint(position);
		return this.IsVisible(position, target2, maxDistance);
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x0005CC48 File Offset: 0x0005AE48
	public bool IsVisibleAndCanSee(Vector3 position)
	{
		Vector3 vector = this.CenterPoint();
		if (this.IsVisible(position, vector, float.PositiveInfinity) && this.CanSee(vector, position))
		{
			return true;
		}
		Vector3 vector2 = this.ClosestPoint(position);
		return this.IsVisible(position, vector2, float.PositiveInfinity) && this.CanSee(vector2, position);
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x0005CC9C File Offset: 0x0005AE9C
	public bool IsVisibleAndCanSeeLegacy(Vector3 position, float maxDistance = float.PositiveInfinity)
	{
		Vector3 vector = this.CenterPoint();
		if (this.IsVisible(position, vector, maxDistance) && this.IsVisible(vector, position, maxDistance))
		{
			return true;
		}
		Vector3 vector2 = this.ClosestPoint(position);
		return this.IsVisible(position, vector2, maxDistance) && this.IsVisible(vector2, position, maxDistance);
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x0005CCEC File Offset: 0x0005AEEC
	public bool CanSee(Vector3 fromPos, Vector3 targetPos)
	{
		return global::GamePhysics.LineOfSight(fromPos, targetPos, 1218519041, this);
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x0005CCFC File Offset: 0x0005AEFC
	public bool CanSee(Vector3 fromPos, Vector3 targetPos, LayerMask additionalLayers)
	{
		return global::GamePhysics.LineOfSight(fromPos, targetPos, 1218519041 | additionalLayers, this);
	}

	// Token: 0x06001112 RID: 4370 RVA: 0x0005CD14 File Offset: 0x0005AF14
	public bool IsOlderThan(global::BaseEntity other)
	{
		if (other == null)
		{
			return true;
		}
		Networkable net = this.net;
		ref NetworkableId ptr = (net != null) ? net.ID : default(NetworkableId);
		Networkable net2 = other.net;
		NetworkableId networkableId = (net2 != null) ? net2.ID : default(NetworkableId);
		return ptr.Value < networkableId.Value;
	}

	// Token: 0x06001113 RID: 4371 RVA: 0x0005CD70 File Offset: 0x0005AF70
	public virtual bool IsOutside()
	{
		OBB obb = this.WorldSpaceBounds();
		return this.IsOutside(obb.position);
	}

	// Token: 0x06001114 RID: 4372 RVA: 0x0005CD90 File Offset: 0x0005AF90
	public bool IsOutside(Vector3 position)
	{
		bool result = true;
		Vector3 vector = position + Vector3.up * 100f;
		vector.y = Mathf.Max(vector.y, global::TerrainMeta.HeightMap.GetHeight(vector) + 1f);
		RaycastHit raycastHit;
		if (UnityEngine.Physics.Linecast(vector, position, out raycastHit, 161546513, QueryTriggerInteraction.Ignore))
		{
			global::BaseEntity baseEntity = raycastHit.collider.ToBaseEntity(false);
			if (baseEntity == null || !baseEntity.HasEntityInParents(this))
			{
				result = false;
			}
		}
		return result;
	}

	// Token: 0x06001115 RID: 4373 RVA: 0x0005CE14 File Offset: 0x0005B014
	public bool IsUnderground(bool cached = true)
	{
		if (!cached || UnityEngine.Time.realtimeSinceStartup > this.nextHeightCheckTime)
		{
			this.cachedUnderground = global::EnvironmentManager.Check(base.transform.position, global::EnvironmentType.Underground, 0.01f);
			this.nextHeightCheckTime = UnityEngine.Time.realtimeSinceStartup + 5f;
		}
		return this.cachedUnderground;
	}

	// Token: 0x06001116 RID: 4374 RVA: 0x0005CE64 File Offset: 0x0005B064
	public virtual float WaterFactor()
	{
		return global::WaterLevel.Factor(this.WorldSpaceBounds().ToBounds(), true, true, this);
	}

	// Token: 0x06001117 RID: 4375 RVA: 0x0005CE88 File Offset: 0x0005B088
	public virtual float AirFactor()
	{
		if (this.WaterFactor() <= 0.85f)
		{
			return 1f;
		}
		return 0f;
	}

	// Token: 0x06001118 RID: 4376 RVA: 0x0005CEA4 File Offset: 0x0005B0A4
	public bool WaterTestFromVolumes(Vector3 pos, out global::WaterLevel.WaterInfo info)
	{
		if (this.triggers == null)
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		for (int i = 0; i < this.triggers.Count; i++)
		{
			global::WaterVolume waterVolume = this.triggers[i] as global::WaterVolume;
			if (waterVolume != null && waterVolume.Test(pos, out info))
			{
				return true;
			}
		}
		info = default(global::WaterLevel.WaterInfo);
		return false;
	}

	// Token: 0x06001119 RID: 4377 RVA: 0x0005CF04 File Offset: 0x0005B104
	public bool IsInWaterVolume(Vector3 pos, out bool natural)
	{
		natural = false;
		if (this.triggers == null)
		{
			return false;
		}
		for (int i = 0; i < this.triggers.Count; i++)
		{
			global::WaterVolume waterVolume = this.triggers[i] as global::WaterVolume;
			global::WaterLevel.WaterInfo waterInfo;
			if (waterVolume != null && waterVolume.Test(pos, out waterInfo))
			{
				natural = waterVolume.naturalSource;
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600111A RID: 4378 RVA: 0x0005CF60 File Offset: 0x0005B160
	public bool WaterTestFromVolumes(Bounds bounds, out global::WaterLevel.WaterInfo info)
	{
		if (this.triggers == null)
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		for (int i = 0; i < this.triggers.Count; i++)
		{
			global::WaterVolume waterVolume = this.triggers[i] as global::WaterVolume;
			if (waterVolume != null && waterVolume.Test(bounds, out info))
			{
				return true;
			}
		}
		info = default(global::WaterLevel.WaterInfo);
		return false;
	}

	// Token: 0x0600111B RID: 4379 RVA: 0x0005CFC0 File Offset: 0x0005B1C0
	public bool WaterTestFromVolumes(Vector3 start, Vector3 end, float radius, out global::WaterLevel.WaterInfo info)
	{
		if (this.triggers == null)
		{
			info = default(global::WaterLevel.WaterInfo);
			return false;
		}
		for (int i = 0; i < this.triggers.Count; i++)
		{
			global::WaterVolume waterVolume = this.triggers[i] as global::WaterVolume;
			if (waterVolume != null && waterVolume.Test(start, end, radius, out info))
			{
				return true;
			}
		}
		info = default(global::WaterLevel.WaterInfo);
		return false;
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x0005D024 File Offset: 0x0005B224
	public unsafe static void WaterTestFromVolumes(ReadOnlySpan<global::BaseEntity> entities, ReadOnlySpan<Vector3> starts, ReadOnlySpan<Vector3> ends, ReadOnlySpan<float> radii, Span<global::WaterLevel.WaterInfo> results)
	{
		for (int i = 0; i < entities.Length; i++)
		{
			global::BaseEntity baseEntity = *entities[i];
			ref global::WaterLevel.WaterInfo ptr = ref results[i];
			if (baseEntity.triggers == null || baseEntity.triggers.Count == 0)
			{
				ptr.isValid = false;
			}
			else
			{
				Vector3 start = *starts[i];
				Vector3 end = *ends[i];
				float radius = *radii[i];
				for (int j = 0; j < baseEntity.triggers.Count; j++)
				{
					global::WaterVolume waterVolume = baseEntity.triggers[j] as global::WaterVolume;
					if (waterVolume != null && waterVolume.Test(start, end, radius, out ptr))
					{
						break;
					}
				}
			}
		}
	}

	// Token: 0x0600111D RID: 4381 RVA: 0x0005D0E4 File Offset: 0x0005B2E4
	public unsafe static void WaterTestFromVolumesIndirect(ReadOnlySpan<global::BaseEntity> entities, ReadOnlySpan<Vector3> starts, ReadOnlySpan<Vector3> ends, ReadOnlySpan<float> radii, ReadOnlySpan<int> indices, Span<global::WaterLevel.WaterInfo> results)
	{
		for (int i = 0; i < indices.Length; i++)
		{
			int index = *indices[i];
			global::BaseEntity baseEntity = *entities[index];
			ref global::WaterLevel.WaterInfo ptr = ref results[index];
			if (baseEntity.triggers == null || baseEntity.triggers.Count == 0)
			{
				ptr.isValid = false;
			}
			else
			{
				Vector3 start = *starts[index];
				Vector3 end = *ends[index];
				float radius = *radii[index];
				for (int j = 0; j < baseEntity.triggers.Count; j++)
				{
					global::WaterVolume waterVolume = baseEntity.triggers[j] as global::WaterVolume;
					if (waterVolume != null && waterVolume.Test(start, end, radius, out ptr))
					{
						break;
					}
				}
			}
		}
	}

	// Token: 0x0600111E RID: 4382 RVA: 0x0005D1B0 File Offset: 0x0005B3B0
	public virtual bool BlocksWaterFor(global::BasePlayer player)
	{
		return false;
	}

	// Token: 0x0600111F RID: 4383 RVA: 0x0005D1B4 File Offset: 0x0005B3B4
	public virtual float Health()
	{
		return 0f;
	}

	// Token: 0x06001120 RID: 4384 RVA: 0x0005D1BC File Offset: 0x0005B3BC
	public virtual float MaxHealth()
	{
		return 0f;
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x0005D1C4 File Offset: 0x0005B3C4
	public virtual float AntiHackVelocity()
	{
		return 0f;
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x0005D1CC File Offset: 0x0005B3CC
	public virtual float AntiHackPadding()
	{
		return 0.1f;
	}

	// Token: 0x06001123 RID: 4387 RVA: 0x0005D1D4 File Offset: 0x0005B3D4
	public virtual float PenetrationResistance(global::HitInfo info)
	{
		return 100f;
	}

	// Token: 0x06001124 RID: 4388 RVA: 0x0005D1DC File Offset: 0x0005B3DC
	public virtual global::GameObjectRef GetImpactEffect(global::HitInfo info)
	{
		return this.impactEffect;
	}

	// Token: 0x06001125 RID: 4389 RVA: 0x0005D1E4 File Offset: 0x0005B3E4
	public virtual void OnAttacked(global::HitInfo info)
	{
	}

	// Token: 0x06001126 RID: 4390 RVA: 0x0005D1E8 File Offset: 0x0005B3E8
	public virtual global::Item GetItem()
	{
		return null;
	}

	// Token: 0x06001127 RID: 4391 RVA: 0x0005D1EC File Offset: 0x0005B3EC
	public virtual global::Item GetItem(ItemId itemId)
	{
		return null;
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x0005D1F0 File Offset: 0x0005B3F0
	public virtual void GiveItem(global::Item item, global::BaseEntity.GiveItemReason reason = global::BaseEntity.GiveItemReason.Generic, global::GiveItemOptions options = global::GiveItemOptions.None)
	{
		item.Remove(0f);
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x0005D200 File Offset: 0x0005B400
	public virtual bool CanBeLooted(global::BasePlayer player)
	{
		return !this.IsTransferring();
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x0005D20C File Offset: 0x0005B40C
	public virtual global::BaseEntity GetEntity()
	{
		return this;
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x0005D210 File Offset: 0x0005B410
	public override string ToString()
	{
		if (this._name == null)
		{
			if (base.isServer)
			{
				if (this.net == null)
				{
					return base.ShortPrefabName;
				}
				this._name = string.Format("{0}[{1}]", base.ShortPrefabName, this.net.ID);
			}
			else
			{
				this._name = base.ShortPrefabName;
			}
		}
		return this._name;
	}

	// Token: 0x0600112C RID: 4396 RVA: 0x0005D278 File Offset: 0x0005B478
	public virtual string Categorize()
	{
		return "entity";
	}

	// Token: 0x0600112D RID: 4397 RVA: 0x0005D280 File Offset: 0x0005B480
	public void Log(string str)
	{
		if (base.isClient)
		{
			Debug.Log(string.Concat(new string[]
			{
				"<color=#ffa>[",
				this.ToString(),
				"] ",
				str,
				"</color>"
			}), base.gameObject);
			return;
		}
		Debug.Log(string.Concat(new string[]
		{
			"<color=#aff>[",
			this.ToString(),
			"] ",
			str,
			"</color>"
		}), base.gameObject);
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x0005D30C File Offset: 0x0005B50C
	public void SetModel(global::Model mdl)
	{
		if (this.model == mdl)
		{
			return;
		}
		this.model = mdl;
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x0005D324 File Offset: 0x0005B524
	public global::Model GetModel()
	{
		return this.model;
	}

	// Token: 0x06001130 RID: 4400 RVA: 0x0005D32C File Offset: 0x0005B52C
	public virtual Transform[] GetBones()
	{
		if (this.model)
		{
			return this.model.GetBones();
		}
		return null;
	}

	// Token: 0x06001131 RID: 4401 RVA: 0x0005D348 File Offset: 0x0005B548
	public virtual Transform FindBone(string strName)
	{
		if (this.model)
		{
			return this.model.FindBone(strName);
		}
		return base.transform;
	}

	// Token: 0x06001132 RID: 4402 RVA: 0x0005D36C File Offset: 0x0005B56C
	public virtual uint FindBoneID(Transform boneTransform)
	{
		if (this.model)
		{
			return this.model.FindBoneID(boneTransform);
		}
		return global::StringPool.closest;
	}

	// Token: 0x06001133 RID: 4403 RVA: 0x0005D390 File Offset: 0x0005B590
	public virtual Transform FindClosestBone(Vector3 worldPos)
	{
		if (this.model)
		{
			return this.model.FindClosestBone(worldPos);
		}
		return base.transform;
	}

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x06001134 RID: 4404 RVA: 0x0005D3B4 File Offset: 0x0005B5B4
	// (set) Token: 0x06001135 RID: 4405 RVA: 0x0005D3BC File Offset: 0x0005B5BC
	public ulong OwnerID { get; set; }

	// Token: 0x06001136 RID: 4406 RVA: 0x0005D3C8 File Offset: 0x0005B5C8
	public virtual bool ShouldBlockProjectiles()
	{
		return true;
	}

	// Token: 0x06001137 RID: 4407 RVA: 0x0005D3CC File Offset: 0x0005B5CC
	public virtual bool ShouldInheritNetworkGroup()
	{
		return true;
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x0005D3D0 File Offset: 0x0005B5D0
	public virtual bool SupportsChildDeployables()
	{
		return false;
	}

	// Token: 0x06001139 RID: 4409 RVA: 0x0005D3D4 File Offset: 0x0005B5D4
	public virtual bool ForceDeployableSetParent()
	{
		return false;
	}

	// Token: 0x0600113A RID: 4410 RVA: 0x0005D3D8 File Offset: 0x0005B5D8
	public virtual bool ShouldAlwaysBlockNoClipChecks()
	{
		return false;
	}

	// Token: 0x0600113B RID: 4411 RVA: 0x0005D3DC File Offset: 0x0005B5DC
	public virtual bool ShouldUseCastNoClipChecks()
	{
		return this.GetWorldVelocity().magnitude > 0f;
	}

	// Token: 0x0600113C RID: 4412 RVA: 0x0005D400 File Offset: 0x0005B600
	public bool IsOnMovingObject()
	{
		if (this.syncPosition)
		{
			return true;
		}
		global::BaseEntity parentEntity = base.GetParentEntity();
		return parentEntity != null && parentEntity.IsOnMovingObject();
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x0005D430 File Offset: 0x0005B630
	public void BroadcastEntityMessage(string msg, float radius = 20f, int layerMask = 1218652417)
	{
		if (base.isClient)
		{
			return;
		}
		List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(base.transform.position, radius, list, layerMask, QueryTriggerInteraction.Collide);
		foreach (global::BaseEntity baseEntity in list)
		{
			if (baseEntity.isServer)
			{
				baseEntity.OnEntityMessage(this, msg);
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
	}

	// Token: 0x0600113E RID: 4414 RVA: 0x0005D4B4 File Offset: 0x0005B6B4
	public virtual void OnEntityMessage(global::BaseEntity from, string msg)
	{
	}

	// Token: 0x0600113F RID: 4415 RVA: 0x0005D4B8 File Offset: 0x0005B6B8
	public T AddComponent<T>() where T : global::EntityComponentBase
	{
		T t = base.gameObject.AddComponent<T>();
		this._components.Add(t);
		return t;
	}

	// Token: 0x06001140 RID: 4416 RVA: 0x0005D4E4 File Offset: 0x0005B6E4
	public virtual void DebugServer(int rep, float time)
	{
		Vector3 pos = base.transform.position + Vector3.up * 1f;
		string format = "{0}: {1}\n{2}";
		Networkable net = this.net;
		this.DebugText(pos, string.Format(format, (net != null) ? net.ID.Value : 0UL, base.name, this.DebugText()), Color.white, time);
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x0005D550 File Offset: 0x0005B750
	public virtual string DebugText()
	{
		return "";
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x0005D558 File Offset: 0x0005B758
	public void OnDebugStart()
	{
		global::EntityDebug entityDebug = base.gameObject.GetComponent<global::EntityDebug>();
		if (entityDebug == null)
		{
			entityDebug = base.gameObject.AddComponent<global::EntityDebug>();
		}
		entityDebug.enabled = true;
	}

	// Token: 0x06001143 RID: 4419 RVA: 0x0005D590 File Offset: 0x0005B790
	protected void DebugText(Vector3 pos, string str, Color color, float time)
	{
		if (base.isServer)
		{
			global::ConsoleNetwork.BroadcastToAllClients("ddraw.text", new object[]
			{
				time,
				color,
				pos,
				str
			});
		}
	}

	// Token: 0x06001144 RID: 4420 RVA: 0x0005D5CC File Offset: 0x0005B7CC
	public bool HasFlag(global::BaseEntity.Flags f)
	{
		return (this.flags & f) == f;
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x0005D5DC File Offset: 0x0005B7DC
	public bool HasAny(global::BaseEntity.Flags f)
	{
		return (this.flags & f) > (global::BaseEntity.Flags)0;
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x0005D5EC File Offset: 0x0005B7EC
	public bool ParentHasFlag(global::BaseEntity.Flags f)
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		return !(parentEntity == null) && parentEntity.HasFlag(f);
	}

	// Token: 0x06001147 RID: 4423 RVA: 0x0005D614 File Offset: 0x0005B814
	public void SetFlag(global::BaseEntity.Flags f, bool b, bool recursive = false, bool networkupdate = true)
	{
		global::BaseEntity.Flags flags = this.flags;
		if (b)
		{
			if (this.HasFlag(f))
			{
				return;
			}
			this.flags |= f;
		}
		else
		{
			if (!this.HasFlag(f))
			{
				return;
			}
			this.flags &= ~f;
		}
		this.OnFlagsChanged(flags, this.flags);
		if (networkupdate)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			if (flags != this.flags)
			{
				global::GlobalNetworkHandler server = global::GlobalNetworkHandler.server;
				if (server != null)
				{
					server.TrySendNetworkUpdate(this);
				}
			}
		}
		else
		{
			base.InvalidateNetworkCache();
		}
		if (recursive && this.children != null)
		{
			for (int i = 0; i < this.children.Count; i++)
			{
				this.children[i].SetFlag(f, b, true, true);
			}
		}
	}

	// Token: 0x06001148 RID: 4424 RVA: 0x0005D6D0 File Offset: 0x0005B8D0
	public bool IsOn()
	{
		return this.HasFlag(global::BaseEntity.Flags.On);
	}

	// Token: 0x06001149 RID: 4425 RVA: 0x0005D6DC File Offset: 0x0005B8DC
	public bool IsOpen()
	{
		return this.HasFlag(global::BaseEntity.Flags.Open);
	}

	// Token: 0x0600114A RID: 4426 RVA: 0x0005D6E8 File Offset: 0x0005B8E8
	public bool IsOnFire()
	{
		return this.HasFlag(global::BaseEntity.Flags.OnFire);
	}

	// Token: 0x0600114B RID: 4427 RVA: 0x0005D6F4 File Offset: 0x0005B8F4
	public bool IsLocked()
	{
		return this.HasFlag(global::BaseEntity.Flags.Locked);
	}

	// Token: 0x0600114C RID: 4428 RVA: 0x0005D700 File Offset: 0x0005B900
	public override bool IsDebugging()
	{
		return this.HasFlag(global::BaseEntity.Flags.Debugging);
	}

	// Token: 0x0600114D RID: 4429 RVA: 0x0005D70C File Offset: 0x0005B90C
	public bool IsDisabled()
	{
		return this.HasFlag(global::BaseEntity.Flags.Disabled) || this.ParentHasFlag(global::BaseEntity.Flags.Disabled);
	}

	// Token: 0x0600114E RID: 4430 RVA: 0x0005D724 File Offset: 0x0005B924
	public bool IsBroken()
	{
		return this.HasFlag(global::BaseEntity.Flags.Broken);
	}

	// Token: 0x0600114F RID: 4431 RVA: 0x0005D734 File Offset: 0x0005B934
	public bool IsBusy()
	{
		return this.HasFlag(global::BaseEntity.Flags.Busy);
	}

	// Token: 0x06001150 RID: 4432 RVA: 0x0005D744 File Offset: 0x0005B944
	public bool IsTransferProtected()
	{
		return this.HasFlag(global::BaseEntity.Flags.Protected);
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x0005D754 File Offset: 0x0005B954
	public bool IsTransferring()
	{
		return this.HasFlag(global::BaseEntity.Flags.Transferring);
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x0005D764 File Offset: 0x0005B964
	public override string GetLogColor()
	{
		if (base.isServer)
		{
			return "cyan";
		}
		return "yellow";
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x0005D77C File Offset: 0x0005B97C
	public virtual void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		if (this.IsDebugging() && (old & global::BaseEntity.Flags.Debugging) != (next & global::BaseEntity.Flags.Debugging))
		{
			this.OnDebugStart();
		}
		if (base.isServer)
		{
			if (next.HasFlag(global::BaseEntity.Flags.OnFire) && !old.HasFlag(global::BaseEntity.Flags.OnFire))
			{
				SingletonComponent<global::NpcFireManager>.Instance.Add(this);
				return;
			}
			if (!next.HasFlag(global::BaseEntity.Flags.OnFire) && old.HasFlag(global::BaseEntity.Flags.OnFire))
			{
				SingletonComponent<global::NpcFireManager>.Instance.Remove(this);
			}
		}
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x0005D80C File Offset: 0x0005BA0C
	public void SendNetworkUpdate_Flags()
	{
		if (Rust.Application.isLoading)
		{
			return;
		}
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		if (base.IsDestroyed)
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
		using (TimeWarning.New("SendNetworkUpdate_Flags", 0))
		{
			base.LogEntry(global::RustLog.EntryType.Network, 3, "SendNetworkUpdate_Flags");
			if (Interface.CallHook("OnEntityFlagsNetworkUpdate", this) != null)
			{
				return;
			}
			List<Connection> subscribers = base.GetSubscribers();
			if (subscribers != null && subscribers.Count > 0)
			{
				base.SendDemoTransientEntity();
				NetWrite netWrite = Network.Net.sv.StartWrite();
				netWrite.PacketID(Message.Type.EntityFlags);
				netWrite.EntityID(this.net.ID);
				netWrite.Int32((int)this.flags);
				SendInfo info = new SendInfo(subscribers);
				if (PacketProfiler.shouldCaptureDetailedProfiling)
				{
					global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(this.net.ID) as global::BaseEntity;
					PacketProfiler.LogDetailedOutbound(Message.Type.EntityFlags, this.net.ID, (baseEntity != null) ? baseEntity.PrefabName : null, (int)netWrite.Length, null, Epoch.Current, true, this.flags.ToString());
				}
				netWrite.Send(info);
			}
			base.gameObject.SendOnSendNetworkUpdate(this);
		}
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x0005D95C File Offset: 0x0005BB5C
	public virtual bool IsOccupied(global::Socket_Base socket)
	{
		global::EntityLink entityLink = this.FindLink(socket);
		return entityLink != null && entityLink.IsOccupied();
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x0005D97C File Offset: 0x0005BB7C
	public bool IsOccupied(string socketName)
	{
		global::EntityLink entityLink = this.FindLink(socketName);
		return entityLink != null && entityLink.IsOccupied();
	}

	// Token: 0x06001157 RID: 4439 RVA: 0x0005D99C File Offset: 0x0005BB9C
	public global::EntityLink FindLink(global::Socket_Base socket)
	{
		List<global::EntityLink> entityLinks = this.GetEntityLinks(true);
		for (int i = 0; i < entityLinks.Count; i++)
		{
			if (entityLinks[i].socket == socket)
			{
				return entityLinks[i];
			}
		}
		return null;
	}

	// Token: 0x06001158 RID: 4440 RVA: 0x0005D9E0 File Offset: 0x0005BBE0
	public global::EntityLink FindLink(string socketName)
	{
		List<global::EntityLink> entityLinks = this.GetEntityLinks(true);
		for (int i = 0; i < entityLinks.Count; i++)
		{
			if (entityLinks[i].socket.socketName == socketName)
			{
				return entityLinks[i];
			}
		}
		return null;
	}

	// Token: 0x06001159 RID: 4441 RVA: 0x0005DA28 File Offset: 0x0005BC28
	public global::EntityLink FindLink(string[] socketNames)
	{
		List<global::EntityLink> entityLinks = this.GetEntityLinks(true);
		for (int i = 0; i < entityLinks.Count; i++)
		{
			for (int j = 0; j < socketNames.Length; j++)
			{
				if (entityLinks[i].socket.socketName == socketNames[j])
				{
					return entityLinks[i];
				}
			}
		}
		return null;
	}

	// Token: 0x0600115A RID: 4442 RVA: 0x0005DA80 File Offset: 0x0005BC80
	public T FindLinkedEntity<T>() where T : global::BaseEntity
	{
		List<global::EntityLink> entityLinks = this.GetEntityLinks(true);
		for (int i = 0; i < entityLinks.Count; i++)
		{
			global::EntityLink entityLink = entityLinks[i];
			for (int j = 0; j < entityLink.connections.Count; j++)
			{
				global::EntityLink entityLink2 = entityLink.connections[j];
				if (entityLink2.owner is T)
				{
					return entityLink2.owner as T;
				}
			}
		}
		return default(T);
	}

	// Token: 0x0600115B RID: 4443 RVA: 0x0005DAFC File Offset: 0x0005BCFC
	public void EntityLinkMessage<T>(Action<T> action) where T : global::BaseEntity
	{
		List<global::EntityLink> entityLinks = this.GetEntityLinks(true);
		for (int i = 0; i < entityLinks.Count; i++)
		{
			global::EntityLink entityLink = entityLinks[i];
			for (int j = 0; j < entityLink.connections.Count; j++)
			{
				global::EntityLink entityLink2 = entityLink.connections[j];
				if (entityLink2.owner is T)
				{
					action(entityLink2.owner as T);
				}
			}
		}
	}

	// Token: 0x0600115C RID: 4444 RVA: 0x0005DB74 File Offset: 0x0005BD74
	public void EntityLinkBroadcast<T, S>(Action<T> action, Func<S, bool> canTraverseSocket) where T : global::BaseEntity where S : global::Socket_Base
	{
		global::BaseEntity.globalBroadcastProtocol += 1U;
		global::BaseEntity.globalBroadcastQueue.Clear();
		this.broadcastProtocol = global::BaseEntity.globalBroadcastProtocol;
		global::BaseEntity.globalBroadcastQueue.Enqueue(this);
		if (this is T)
		{
			action(this as T);
		}
		while (global::BaseEntity.globalBroadcastQueue.Count > 0)
		{
			List<global::EntityLink> entityLinks = global::BaseEntity.globalBroadcastQueue.Dequeue().GetEntityLinks(true);
			for (int i = 0; i < entityLinks.Count; i++)
			{
				global::EntityLink entityLink = entityLinks[i];
				if (entityLink.socket is S && canTraverseSocket(entityLink.socket as S))
				{
					for (int j = 0; j < entityLink.connections.Count; j++)
					{
						global::BaseEntity owner = entityLink.connections[j].owner;
						if (owner.broadcastProtocol != global::BaseEntity.globalBroadcastProtocol)
						{
							owner.broadcastProtocol = global::BaseEntity.globalBroadcastProtocol;
							global::BaseEntity.globalBroadcastQueue.Enqueue(owner);
							if (owner is T)
							{
								action(owner as T);
							}
						}
					}
				}
			}
		}
	}

	// Token: 0x0600115D RID: 4445 RVA: 0x0005DCA0 File Offset: 0x0005BEA0
	public void EntityLinkBroadcast<T>(Action<T> action) where T : global::BaseEntity
	{
		global::BaseEntity.globalBroadcastProtocol += 1U;
		global::BaseEntity.globalBroadcastQueue.Clear();
		this.broadcastProtocol = global::BaseEntity.globalBroadcastProtocol;
		global::BaseEntity.globalBroadcastQueue.Enqueue(this);
		if (this is T)
		{
			action(this as T);
		}
		while (global::BaseEntity.globalBroadcastQueue.Count > 0)
		{
			List<global::EntityLink> entityLinks = global::BaseEntity.globalBroadcastQueue.Dequeue().GetEntityLinks(true);
			for (int i = 0; i < entityLinks.Count; i++)
			{
				global::EntityLink entityLink = entityLinks[i];
				for (int j = 0; j < entityLink.connections.Count; j++)
				{
					global::BaseEntity owner = entityLink.connections[j].owner;
					if (owner.broadcastProtocol != global::BaseEntity.globalBroadcastProtocol)
					{
						owner.broadcastProtocol = global::BaseEntity.globalBroadcastProtocol;
						global::BaseEntity.globalBroadcastQueue.Enqueue(owner);
						if (owner is T)
						{
							action(owner as T);
						}
					}
				}
			}
		}
	}

	// Token: 0x0600115E RID: 4446 RVA: 0x0005DDA0 File Offset: 0x0005BFA0
	public void EntityLinkBroadcast()
	{
		global::BaseEntity.globalBroadcastProtocol += 1U;
		global::BaseEntity.globalBroadcastQueue.Clear();
		this.broadcastProtocol = global::BaseEntity.globalBroadcastProtocol;
		global::BaseEntity.globalBroadcastQueue.Enqueue(this);
		while (global::BaseEntity.globalBroadcastQueue.Count > 0)
		{
			List<global::EntityLink> entityLinks = global::BaseEntity.globalBroadcastQueue.Dequeue().GetEntityLinks(true);
			for (int i = 0; i < entityLinks.Count; i++)
			{
				global::EntityLink entityLink = entityLinks[i];
				for (int j = 0; j < entityLink.connections.Count; j++)
				{
					global::BaseEntity owner = entityLink.connections[j].owner;
					if (owner.broadcastProtocol != global::BaseEntity.globalBroadcastProtocol)
					{
						owner.broadcastProtocol = global::BaseEntity.globalBroadcastProtocol;
						global::BaseEntity.globalBroadcastQueue.Enqueue(owner);
					}
				}
			}
		}
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x0005DE64 File Offset: 0x0005C064
	public bool ReceivedEntityLinkBroadcast()
	{
		return this.broadcastProtocol == global::BaseEntity.globalBroadcastProtocol;
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x0005DE74 File Offset: 0x0005C074
	public List<global::EntityLink> GetEntityLinks(bool linkToNeighbours = true)
	{
		if (Rust.Application.isLoadingSave)
		{
			return this.links;
		}
		if (!this.linkedToNeighbours && linkToNeighbours)
		{
			this.LinkToNeighbours();
		}
		return this.links;
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x0005DEA0 File Offset: 0x0005C0A0
	private void LinkToEntity(global::BaseEntity other)
	{
		if (this == other)
		{
			return;
		}
		if (this.links.Count == 0 || other.links.Count == 0)
		{
			return;
		}
		using (TimeWarning.New("LinkToEntity", 0))
		{
			for (int i = 0; i < this.links.Count; i++)
			{
				global::EntityLink entityLink = this.links[i];
				for (int j = 0; j < other.links.Count; j++)
				{
					global::EntityLink entityLink2 = other.links[j];
					if (entityLink.CanConnect(entityLink2))
					{
						if (!entityLink.Contains(entityLink2))
						{
							entityLink.Add(entityLink2);
						}
						if (!entityLink2.Contains(entityLink))
						{
							entityLink2.Add(entityLink);
						}
					}
				}
			}
		}
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x0005DF70 File Offset: 0x0005C170
	private void LinkToNeighbours()
	{
		if (this.links.Count == 0)
		{
			return;
		}
		this.linkedToNeighbours = true;
		using (TimeWarning.New("LinkToNeighbours", 0))
		{
			List<global::BaseEntity> list = Facepunch.Pool.Get<List<global::BaseEntity>>();
			OBB obb = this.WorldSpaceBounds();
			global::Vis.Entities<global::BaseEntity>(obb.position, obb.extents.magnitude + 1f, list, -1, QueryTriggerInteraction.Collide);
			for (int i = 0; i < list.Count; i++)
			{
				global::BaseEntity baseEntity = list[i];
				if (baseEntity.isServer == base.isServer)
				{
					this.LinkToEntity(baseEntity);
				}
			}
			Facepunch.Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		}
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x0005E020 File Offset: 0x0005C220
	private void InitEntityLinks()
	{
		using (TimeWarning.New("InitEntityLinks", 0))
		{
			if (base.isServer)
			{
				this.links.AddLinks(this, global::PrefabAttribute.server.FindAll<global::Socket_Base>(this.prefabID));
			}
		}
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x0005E07C File Offset: 0x0005C27C
	private void FreeEntityLinks()
	{
		using (TimeWarning.New("FreeEntityLinks", 0))
		{
			this.links.FreeLinks();
			this.linkedToNeighbours = false;
		}
	}

	// Token: 0x06001165 RID: 4453 RVA: 0x0005E0C4 File Offset: 0x0005C2C4
	public void RefreshEntityLinks()
	{
		using (TimeWarning.New("RefreshEntityLinks", 0))
		{
			this.links.ClearLinks();
			this.LinkToNeighbours();
		}
	}

	// Token: 0x06001166 RID: 4454 RVA: 0x0005E10C File Offset: 0x0005C30C
	[global::BaseEntity.RPC_Server]
	public void SV_RequestFile(global::BaseEntity.RPCMessage msg)
	{
		uint num = msg.read.UInt32();
		global::FileStorage.Type type = (global::FileStorage.Type)msg.read.UInt8();
		string funcName = global::StringPool.Get(msg.read.UInt32());
		uint num2 = (msg.read.Unread > 0) ? msg.read.UInt32() : 0U;
		bool flag = msg.read.Unread > 0 && msg.read.Bit();
		byte[] array = global::FileStorage.server.Get(num, type, this.net.ID, num2);
		if (array == null)
		{
			if (!flag)
			{
				return;
			}
			array = Array.Empty<byte>();
		}
		SendInfo sendInfo = new SendInfo(msg.connection)
		{
			channel = 2,
			method = SendMethod.Reliable
		};
		this.ClientRPC(global::RpcTarget.SendInfo(funcName, sendInfo), num, (uint)array.Length, array, num2, (byte)type);
	}

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x06001167 RID: 4455 RVA: 0x0005E1E0 File Offset: 0x0005C3E0
	protected float TransferProtectionRemaining
	{
		get
		{
			return this._transferProtectionRemaining;
		}
	}

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x06001168 RID: 4456 RVA: 0x0005E1F0 File Offset: 0x0005C3F0
	protected Action DisableTransferProtectionAction
	{
		get
		{
			Action result;
			if ((result = this._disableTransferProtectionAction) == null)
			{
				result = (this._disableTransferProtectionAction = new Action(this.DisableTransferProtection));
			}
			return result;
		}
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x0005E220 File Offset: 0x0005C420
	public virtual void EnableTransferProtection()
	{
		if (!this.IsTransferProtected())
		{
			this.SetFlag(global::BaseEntity.Flags.Protected, true, false, true);
			List<Connection> subscribers = base.GetSubscribers();
			if (subscribers != null)
			{
				List<Connection> list = Facepunch.Pool.Get<List<Connection>>();
				foreach (Connection connection in subscribers)
				{
					if (!this.ShouldNetworkTo(connection.player as global::BasePlayer))
					{
						list.Add(connection);
					}
				}
				base.OnNetworkSubscribersLeave(list);
				Facepunch.Pool.FreeUnmanaged<Connection>(ref list);
			}
			float protectionDuration = ConVar.Nexus.protectionDuration;
			this._transferProtectionRemaining = protectionDuration;
			base.Invoke(this.DisableTransferProtectionAction, protectionDuration);
		}
		foreach (global::BaseEntity baseEntity in this.children)
		{
			baseEntity.EnableTransferProtection();
		}
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x0005E31C File Offset: 0x0005C51C
	public virtual void DisableTransferProtection()
	{
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity != null && parentEntity.IsTransferProtected())
		{
			parentEntity.DisableTransferProtection();
		}
		if (this.IsTransferProtected())
		{
			this.SetFlag(global::BaseEntity.Flags.Protected, false, false, true);
			List<Connection> subscribers = base.GetSubscribers();
			if (subscribers != null)
			{
				base.OnNetworkSubscribersEnter(subscribers);
			}
			this._transferProtectionRemaining = 0f;
			base.CancelInvoke(this.DisableTransferProtectionAction);
		}
		foreach (global::BaseEntity baseEntity in this.children)
		{
			baseEntity.DisableTransferProtection();
		}
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x0005E3D0 File Offset: 0x0005C5D0
	public void SetParent(global::BaseEntity entity, bool worldPositionStays = false, bool sendImmediate = false)
	{
		this.SetParent(entity, 0U, worldPositionStays, sendImmediate);
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x0005E3DC File Offset: 0x0005C5DC
	public void SetParent(global::BaseEntity entity, string strBone, bool worldPositionStays = false, bool sendImmediate = false)
	{
		this.SetParent(entity, string.IsNullOrEmpty(strBone) ? 0U : global::StringPool.Get(strBone), worldPositionStays, sendImmediate);
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x0005E3FC File Offset: 0x0005C5FC
	public bool HasChild(global::BaseEntity c)
	{
		if (c == this)
		{
			return true;
		}
		global::BaseEntity parentEntity = c.GetParentEntity();
		return parentEntity != null && this.HasChild(parentEntity);
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x0005E430 File Offset: 0x0005C630
	public void SetParent(global::BaseEntity entity, uint boneID, bool worldPositionStays = false, bool sendImmediate = false)
	{
		if (entity != null)
		{
			if (entity == this)
			{
				Debug.LogError("Trying to parent to self " + ((this != null) ? this.ToString() : null), base.gameObject);
				return;
			}
			if (this.HasChild(entity))
			{
				Debug.LogError("Trying to parent to child " + ((this != null) ? this.ToString() : null), base.gameObject);
				return;
			}
		}
		base.LogEntry<global::BaseEntity, uint>(global::RustLog.EntryType.Hierarchy, 2, "SetParent {0} {1}", entity, boneID);
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (parentEntity)
		{
			parentEntity.RemoveChild(this);
		}
		if (base.limitNetworking && parentEntity != null && parentEntity != entity)
		{
			global::BasePlayer basePlayer = parentEntity as global::BasePlayer;
			if (basePlayer.IsValid())
			{
				this.DestroyOnClient(basePlayer.net.connection);
			}
		}
		if (entity == null)
		{
			this.OnParentChanging(parentEntity, null);
			this.parentEntity.Set(null);
			base.transform.SetParent(null, worldPositionStays);
			this.parentBone = 0U;
			this.UpdateNetworkGroup();
			if (sendImmediate)
			{
				base.SendNetworkUpdateImmediate();
				this.SendChildrenNetworkUpdateImmediate();
				return;
			}
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.SendChildrenNetworkUpdate();
			return;
		}
		else
		{
			Debug.Assert(entity.isServer, "SetParent - child should be a SERVER entity");
			Debug.Assert(entity.net != null, "Setting parent to entity that hasn't spawned yet! (net is null)");
			Debug.Assert(entity.net.ID.IsValid, "Setting parent to entity that hasn't spawned yet! (id = 0)");
			entity.AddChild(this);
			this.OnParentChanging(parentEntity, entity);
			this.parentEntity.Set(entity);
			if (boneID != 0U && boneID != global::StringPool.closest)
			{
				base.transform.SetParent(entity.FindBone(global::StringPool.Get(boneID)), worldPositionStays);
			}
			else
			{
				base.transform.SetParent(entity.transform, worldPositionStays);
			}
			this.parentBone = boneID;
			this.UpdateNetworkGroup();
			if (sendImmediate)
			{
				base.SendNetworkUpdateImmediate();
				this.SendChildrenNetworkUpdateImmediate();
				return;
			}
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			this.SendChildrenNetworkUpdate();
			return;
		}
	}

	// Token: 0x0600116F RID: 4463 RVA: 0x0005E610 File Offset: 0x0005C810
	public void DestroyOnClient(Connection connection)
	{
		if (this.children != null)
		{
			foreach (global::BaseEntity baseEntity in this.children)
			{
				baseEntity.DestroyOnClient(connection);
			}
		}
		if (Network.Net.sv.IsConnected())
		{
			if (this.net.connection == connection && this is global::BasePlayer)
			{
				Debug.LogError("Attempted to send EntityDestroy to connection's local player, this would cause chaos on the client. Skipping message");
				return;
			}
			NetWrite netWrite = Network.Net.sv.StartWrite();
			netWrite.PacketID(Message.Type.EntityDestroy);
			netWrite.EntityID(this.net.ID);
			netWrite.UInt8(0);
			if (PacketProfiler.shouldCaptureDetailedProfiling)
			{
				global::BaseEntity baseEntity2 = global::BaseNetworkable.serverEntities.Find(this.net.ID) as global::BaseEntity;
				PacketProfiler.LogDetailedOutbound(Message.Type.EntityDestroy, this.net.ID, (baseEntity2 != null) ? baseEntity2.PrefabName : null, (int)netWrite.Length, null, Epoch.Current, true, "");
			}
			netWrite.Send(new SendInfo(connection));
			base.LogEntry(global::RustLog.EntryType.Network, 2, "EntityDestroy");
		}
	}

	// Token: 0x06001170 RID: 4464 RVA: 0x0005E734 File Offset: 0x0005C934
	public void SendChildrenNetworkUpdate()
	{
		if (this.children == null)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in this.children)
		{
			baseEntity.UpdateNetworkGroup();
			baseEntity.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06001171 RID: 4465 RVA: 0x0005E794 File Offset: 0x0005C994
	public void SendChildrenNetworkUpdateImmediate()
	{
		if (this.children == null)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in this.children)
		{
			baseEntity.UpdateNetworkGroup();
			baseEntity.SendNetworkUpdateImmediate();
		}
	}

	// Token: 0x06001172 RID: 4466 RVA: 0x0005E7F4 File Offset: 0x0005C9F4
	public virtual void SwitchParent(global::BaseEntity ent)
	{
		this.Log("SwitchParent Missed " + ((ent != null) ? ent.ToString() : null));
	}

	// Token: 0x06001173 RID: 4467 RVA: 0x0005E814 File Offset: 0x0005CA14
	public virtual void OnParentChanging(global::BaseEntity oldParent, global::BaseEntity newParent)
	{
		Rigidbody rigidbody;
		if (!base.TryGetComponent<Rigidbody>(out rigidbody))
		{
			return;
		}
		if (rigidbody && !rigidbody.isKinematic)
		{
			if (oldParent != null)
			{
				Rigidbody component = oldParent.GetComponent<Rigidbody>();
				if (component == null || component.isKinematic)
				{
					rigidbody.velocity += oldParent.GetWorldVelocity();
				}
			}
			if (newParent != null)
			{
				Rigidbody component2 = newParent.GetComponent<Rigidbody>();
				if (component2 == null || component2.isKinematic)
				{
					rigidbody.velocity -= newParent.GetWorldVelocity();
				}
			}
		}
	}

	// Token: 0x06001174 RID: 4468 RVA: 0x0005E8AC File Offset: 0x0005CAAC
	protected bool PrivilegeCacheDefaultValue()
	{
		return base.isClient;
	}

	// Token: 0x06001175 RID: 4469 RVA: 0x0005E8B4 File Offset: 0x0005CAB4
	public virtual global::EntityPrivilege GetEntityBuildingPrivilege()
	{
		return null;
	}

	// Token: 0x06001176 RID: 4470 RVA: 0x0005E8B8 File Offset: 0x0005CAB8
	public virtual global::BuildingPrivlidge GetBuildingPrivilege()
	{
		return this.GetNearestBuildingPrivilege(this.PrivilegeCacheDefaultValue(), 1f);
	}

	// Token: 0x06001177 RID: 4471 RVA: 0x0005E8CC File Offset: 0x0005CACC
	public virtual global::BuildingPrivlidge GetBuildingPrivilege(bool cached, float cacheDuration = 1f)
	{
		return this.GetNearestBuildingPrivilege(cached, cacheDuration);
	}

	// Token: 0x06001178 RID: 4472 RVA: 0x0005E8D8 File Offset: 0x0005CAD8
	public global::BuildingPrivlidge GetNearestBuildingPrivilege()
	{
		return this.GetBuildingPrivilege(this.PrivilegeCacheDefaultValue(), 1f);
	}

	// Token: 0x06001179 RID: 4473 RVA: 0x0005E8EC File Offset: 0x0005CAEC
	public global::BuildingPrivlidge GetNearestBuildingPrivilege(bool cached, float cacheDuration = 1f)
	{
		return this.GetBuildingPrivilege(this.WorldSpaceBounds(), cached, cacheDuration, null);
	}

	// Token: 0x0600117A RID: 4474 RVA: 0x0005E900 File Offset: 0x0005CB00
	public global::BuildingPrivlidge GetBuildingPrivilege(OBB obb)
	{
		return this.GetBuildingPrivilege(obb, this.PrivilegeCacheDefaultValue(), 1f, null);
	}

	// Token: 0x0600117B RID: 4475 RVA: 0x0005E918 File Offset: 0x0005CB18
	public global::BuildingPrivlidge GetBuildingPrivilege(OBB obb, bool cached, float cacheDuration = 1f, global::BuildingPrivlidge exclude = null)
	{
		object obj = Interface.CallHook("OnBuildingPrivilege", this, obb, cached, cacheDuration, exclude);
		if (obj is global::BuildingPrivlidge)
		{
			return (global::BuildingPrivlidge)obj;
		}
		if (cached && this.cachedBuildingPrivilegeTime != 0f && UnityEngine.Time.time - this.cachedBuildingPrivilegeTime < cacheDuration)
		{
			return this.cachedBuildingPrivilege;
		}
		global::BuildingBlock other = null;
		global::BuildingPrivlidge buildingPrivlidge = null;
		List<global::BuildingBlock> list = Facepunch.Pool.Get<List<global::BuildingBlock>>();
		global::Vis.Entities<global::BuildingBlock>(obb.position, 16f + obb.extents.magnitude, list, 2097152, QueryTriggerInteraction.Collide);
		uint num = (exclude != null) ? exclude.buildingID : 0U;
		for (int i = 0; i < list.Count; i++)
		{
			global::BuildingBlock buildingBlock = list[i];
			if (buildingBlock.isServer == base.isServer && buildingBlock.IsOlderThan(other) && obb.Distance(buildingBlock.WorldSpaceBounds()) <= 16f)
			{
				global::BuildingManager.Building building = buildingBlock.GetBuilding();
				if (building != null && (num == 0U || num != building.ID))
				{
					global::BuildingPrivlidge dominatingBuildingPrivilege = building.GetDominatingBuildingPrivilege();
					if (!(dominatingBuildingPrivilege == null))
					{
						other = buildingBlock;
						buildingPrivlidge = dominatingBuildingPrivilege;
					}
				}
			}
		}
		Facepunch.Pool.FreeUnmanaged<global::BuildingBlock>(ref list);
		this.cachedBuildingPrivilegeTime = UnityEngine.Time.time;
		this.cachedBuildingPrivilege = buildingPrivlidge;
		return this.cachedBuildingPrivilege;
	}

	// Token: 0x0600117C RID: 4476 RVA: 0x0005EA60 File Offset: 0x0005CC60
	public void SV_RPCMessage(uint nameID, Message message)
	{
		Assert.IsTrue(base.isServer, "Should be server!");
		global::BasePlayer basePlayer = message.Player();
		if (!basePlayer.IsValid())
		{
			if (ConVar.Global.developer > 0)
			{
				string str = "SV_RPCMessage: From invalid player ";
				global::BasePlayer basePlayer2 = basePlayer;
				Debug.Log(str + ((basePlayer2 != null) ? basePlayer2.ToString() : null));
			}
			return;
		}
		if (ConVar.AntiHack.rpcstallmode > 0 && basePlayer.isStalled)
		{
			if (ConVar.Global.developer > 0)
			{
				string str2 = "SV_RPCMessage: player is stalled ";
				global::BasePlayer basePlayer3 = basePlayer;
				Debug.Log(str2 + ((basePlayer3 != null) ? basePlayer3.ToString() : null));
			}
			return;
		}
		if (ConVar.AntiHack.rpcstallmode > 1 && basePlayer.wasStalled)
		{
			if (ConVar.Global.developer > 0)
			{
				string str3 = "SV_RPCMessage: player was stalled ";
				global::BasePlayer basePlayer4 = basePlayer;
				Debug.Log(str3 + ((basePlayer4 != null) ? basePlayer4.ToString() : null));
			}
			return;
		}
		ValueTuple<byte[], int> buffer = message.read.GetBuffer();
		if (this.OnRpcMessage(basePlayer, nameID, message))
		{
			if (!basePlayer.IsRealNull())
			{
				Facepunch.Rust.Analytics.Azure.OnServerRPC(basePlayer, nameID, buffer.Item1, buffer.Item2);
			}
			return;
		}
		for (int i = 0; i < this.Components.Count; i++)
		{
			if (this.Components[i].OnRpcMessage(basePlayer, nameID, message))
			{
				if (!basePlayer.IsRealNull())
				{
					Facepunch.Rust.Analytics.Azure.OnServerRPC(basePlayer, nameID, buffer.Item1, buffer.Item2);
				}
				return;
			}
		}
	}

	// Token: 0x0600117D RID: 4477 RVA: 0x0005EB98 File Offset: 0x0005CD98
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCPlayer<T1, T2, T3, T4, T5>(Connection sourceConnection, global::BasePlayer player, string funcName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (player.net.connection == null)
		{
			return;
		}
		this.ClientRPCEx<T1, T2, T3, T4, T5>(new SendInfo(player.net.connection), sourceConnection, funcName, arg1, arg2, arg3, arg4, arg5);
	}

	// Token: 0x0600117E RID: 4478 RVA: 0x0005EBEC File Offset: 0x0005CDEC
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCPlayer<T1, T2, T3, T4>(Connection sourceConnection, global::BasePlayer player, string funcName, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (player.net.connection == null)
		{
			return;
		}
		this.ClientRPCEx<T1, T2, T3, T4>(new SendInfo(player.net.connection), sourceConnection, funcName, arg1, arg2, arg3, arg4);
	}

	// Token: 0x0600117F RID: 4479 RVA: 0x0005EC40 File Offset: 0x0005CE40
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCPlayer<T1, T2, T3>(Connection sourceConnection, global::BasePlayer player, string funcName, T1 arg1, T2 arg2, T3 arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (player.net.connection == null)
		{
			return;
		}
		this.ClientRPCEx<T1, T2, T3>(new SendInfo(player.net.connection), sourceConnection, funcName, arg1, arg2, arg3);
	}

	// Token: 0x06001180 RID: 4480 RVA: 0x0005EC90 File Offset: 0x0005CE90
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCPlayer<T1, T2>(Connection sourceConnection, global::BasePlayer player, string funcName, T1 arg1, T2 arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (player.net.connection == null)
		{
			return;
		}
		this.ClientRPCEx<T1, T2>(new SendInfo(player.net.connection), sourceConnection, funcName, arg1, arg2);
	}

	// Token: 0x06001181 RID: 4481 RVA: 0x0005ECE0 File Offset: 0x0005CEE0
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCPlayer<T1>(Connection sourceConnection, global::BasePlayer player, string funcName, T1 arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (player.net.connection == null)
		{
			return;
		}
		this.ClientRPCEx<T1>(new SendInfo(player.net.connection), sourceConnection, funcName, arg1);
	}

	// Token: 0x06001182 RID: 4482 RVA: 0x0005ED20 File Offset: 0x0005CF20
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCPlayer(Connection sourceConnection, global::BasePlayer player, string funcName)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (player.net.connection == null)
		{
			return;
		}
		this.ClientRPCEx(new SendInfo(player.net.connection), sourceConnection, funcName);
	}

	// Token: 0x06001183 RID: 4483 RVA: 0x0005ED60 File Offset: 0x0005CF60
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPC<T1, T2, T3, T4, T5>(Connection sourceConnection, string funcName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (this.net.group == null)
		{
			return;
		}
		this.ClientRPCEx<T1, T2, T3, T4, T5>(new SendInfo(this.net.group.subscribers), sourceConnection, funcName, arg1, arg2, arg3, arg4, arg5);
	}

	// Token: 0x06001184 RID: 4484 RVA: 0x0005EDB8 File Offset: 0x0005CFB8
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPC<T1, T2, T3, T4>(Connection sourceConnection, string funcName, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (this.net.group == null)
		{
			return;
		}
		this.ClientRPCEx<T1, T2, T3, T4>(new SendInfo(this.net.group.subscribers), sourceConnection, funcName, arg1, arg2, arg3, arg4);
	}

	// Token: 0x06001185 RID: 4485 RVA: 0x0005EE10 File Offset: 0x0005D010
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPC<T1, T2, T3>(Connection sourceConnection, string funcName, T1 arg1, T2 arg2, T3 arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (this.net.group == null)
		{
			return;
		}
		this.ClientRPCEx<T1, T2, T3>(new SendInfo(this.net.group.subscribers), sourceConnection, funcName, arg1, arg2, arg3);
	}

	// Token: 0x06001186 RID: 4486 RVA: 0x0005EE64 File Offset: 0x0005D064
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPC<T1, T2>(Connection sourceConnection, string funcName, T1 arg1, T2 arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (this.net.group == null)
		{
			return;
		}
		this.ClientRPCEx<T1, T2>(new SendInfo(this.net.group.subscribers), sourceConnection, funcName, arg1, arg2);
	}

	// Token: 0x06001187 RID: 4487 RVA: 0x0005EEB8 File Offset: 0x0005D0B8
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPC<T1>(Connection sourceConnection, string funcName, T1 arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (this.net.group == null)
		{
			return;
		}
		this.ClientRPCEx<T1>(new SendInfo(this.net.group.subscribers), sourceConnection, funcName, arg1);
	}

	// Token: 0x06001188 RID: 4488 RVA: 0x0005EF08 File Offset: 0x0005D108
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPC(Connection sourceConnection, string funcName)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (this.net.group == null)
		{
			return;
		}
		this.ClientRPCEx(new SendInfo(this.net.group.subscribers), sourceConnection, funcName);
	}

	// Token: 0x06001189 RID: 4489 RVA: 0x0005EF58 File Offset: 0x0005D158
	public void ClientRPC(global::RpcTarget target)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite write = this.ClientRPCStart(target.Function);
		this.ClientRPCSend(write, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600118A RID: 4490 RVA: 0x0005EFA4 File Offset: 0x0005D1A4
	public void ClientRPC<T1>(global::RpcTarget target, T1 arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite write = this.ClientRPCStart(target.Function);
		this.ClientRPCWrite<T1>(write, arg1);
		this.ClientRPCSend(write, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600118B RID: 4491 RVA: 0x0005EFF8 File Offset: 0x0005D1F8
	public void ClientRPC<T1, T2>(global::RpcTarget target, T1 arg1, T2 arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite write = this.ClientRPCStart(target.Function);
		this.ClientRPCWrite<T1>(write, arg1);
		this.ClientRPCWrite<T2>(write, arg2);
		this.ClientRPCSend(write, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600118C RID: 4492 RVA: 0x0005F054 File Offset: 0x0005D254
	public void ClientRPC<T1, T2, T3>(global::RpcTarget target, T1 arg1, T2 arg2, T3 arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite write = this.ClientRPCStart(target.Function);
		this.ClientRPCWrite<T1>(write, arg1);
		this.ClientRPCWrite<T2>(write, arg2);
		this.ClientRPCWrite<T3>(write, arg3);
		this.ClientRPCSend(write, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600118D RID: 4493 RVA: 0x0005F0BC File Offset: 0x0005D2BC
	public void ClientRPC<T1, T2, T3, T4>(global::RpcTarget target, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite write = this.ClientRPCStart(target.Function);
		this.ClientRPCWrite<T1>(write, arg1);
		this.ClientRPCWrite<T2>(write, arg2);
		this.ClientRPCWrite<T3>(write, arg3);
		this.ClientRPCWrite<T4>(write, arg4);
		this.ClientRPCSend(write, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600118E RID: 4494 RVA: 0x0005F12C File Offset: 0x0005D32C
	public void ClientRPC<T1, T2, T3, T4, T5>(global::RpcTarget target, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite write = this.ClientRPCStart(target.Function);
		this.ClientRPCWrite<T1>(write, arg1);
		this.ClientRPCWrite<T2>(write, arg2);
		this.ClientRPCWrite<T3>(write, arg3);
		this.ClientRPCWrite<T4>(write, arg4);
		this.ClientRPCWrite<T5>(write, arg5);
		this.ClientRPCSend(write, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600118F RID: 4495 RVA: 0x0005F1A4 File Offset: 0x0005D3A4
	public void ClientRPC<T1, T2, T3, T4, T5, T6>(global::RpcTarget target, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite write = this.ClientRPCStart(target.Function);
		this.ClientRPCWrite<T1>(write, arg1);
		this.ClientRPCWrite<T2>(write, arg2);
		this.ClientRPCWrite<T3>(write, arg3);
		this.ClientRPCWrite<T4>(write, arg4);
		this.ClientRPCWrite<T5>(write, arg5);
		this.ClientRPCWrite<T6>(write, arg6);
		this.ClientRPCSend(write, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001190 RID: 4496 RVA: 0x0005F224 File Offset: 0x0005D424
	public void ClientRPC<T1, T2, T3, T4, T5, T6, T7>(global::RpcTarget target, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5, T6 arg6, T7 arg7)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite write = this.ClientRPCStart(target.Function);
		this.ClientRPCWrite<T1>(write, arg1);
		this.ClientRPCWrite<T2>(write, arg2);
		this.ClientRPCWrite<T3>(write, arg3);
		this.ClientRPCWrite<T4>(write, arg4);
		this.ClientRPCWrite<T5>(write, arg5);
		this.ClientRPCWrite<T6>(write, arg6);
		this.ClientRPCWrite<T7>(write, arg7);
		this.ClientRPCSend(write, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001191 RID: 4497 RVA: 0x0005F2B0 File Offset: 0x0005D4B0
	public void ClientRPC(global::RpcTarget target, MemoryStream stream)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		using (TimeWarning.New("Copy Buffer", 0))
		{
			netWrite.Write(stream.GetBuffer(), 0, (int)stream.Length);
		}
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001192 RID: 4498 RVA: 0x0005F338 File Offset: 0x0005D538
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void GetRpcTargetNetworkGroup(ref global::RpcTarget target)
	{
		if (target.ToNetworkGroup)
		{
			target.Connections = new SendInfo(this.net.group.subscribers);
		}
	}

	// Token: 0x06001193 RID: 4499 RVA: 0x0005F360 File Offset: 0x0005D560
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private void FreeRPCTarget(global::RpcTarget target)
	{
		if (target.UsingPooledConnections)
		{
			Facepunch.Pool.FreeUnmanaged<Connection>(ref target.Connections.connections);
		}
	}

	// Token: 0x06001194 RID: 4500 RVA: 0x0005F37C File Offset: 0x0005D57C
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCEx<T1, T2, T3, T4, T5>(SendInfo sendInfo, Connection sourceConnection, string funcName, T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5)
	{
		this.ClientRPC<T1, T2, T3, T4, T5>(global::RpcTarget.SendInfo(funcName, sendInfo), arg1, arg2, arg3, arg4, arg5);
	}

	// Token: 0x06001195 RID: 4501 RVA: 0x0005F398 File Offset: 0x0005D598
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCEx<T1, T2, T3, T4>(SendInfo sendInfo, Connection sourceConnection, string funcName, T1 arg1, T2 arg2, T3 arg3, T4 arg4)
	{
		this.ClientRPC<T1, T2, T3, T4>(global::RpcTarget.SendInfo(funcName, sendInfo), arg1, arg2, arg3, arg4);
	}

	// Token: 0x06001196 RID: 4502 RVA: 0x0005F3B0 File Offset: 0x0005D5B0
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCEx<T1, T2, T3>(SendInfo sendInfo, Connection sourceConnection, string funcName, T1 arg1, T2 arg2, T3 arg3)
	{
		this.ClientRPC<T1, T2, T3>(global::RpcTarget.SendInfo(funcName, sendInfo), arg1, arg2, arg3);
	}

	// Token: 0x06001197 RID: 4503 RVA: 0x0005F3C8 File Offset: 0x0005D5C8
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCEx<T1, T2>(SendInfo sendInfo, Connection sourceConnection, string funcName, T1 arg1, T2 arg2)
	{
		this.ClientRPC<T1, T2>(global::RpcTarget.SendInfo(funcName, sendInfo), arg1, arg2);
	}

	// Token: 0x06001198 RID: 4504 RVA: 0x0005F3DC File Offset: 0x0005D5DC
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCEx<T1>(SendInfo sendInfo, Connection sourceConnection, string funcName, T1 arg1)
	{
		this.ClientRPC<T1>(global::RpcTarget.SendInfo(funcName, sendInfo), arg1);
	}

	// Token: 0x06001199 RID: 4505 RVA: 0x0005F3F0 File Offset: 0x0005D5F0
	[Obsolete("Use ClientRPC( RpcTarget ) overloads")]
	public void ClientRPCEx(SendInfo sendInfo, Connection sourceConnection, string funcName)
	{
		this.ClientRPC(global::RpcTarget.SendInfo(funcName, sendInfo));
	}

	// Token: 0x0600119A RID: 4506 RVA: 0x0005F400 File Offset: 0x0005D600
	protected NetWrite ClientRPCStart(string funcName)
	{
		base.SendDemoTransientEntity();
		NetWrite netWrite = Network.Net.sv.StartWrite();
		netWrite.PacketID(Message.Type.RPCMessage);
		netWrite.EntityID(this.net.ID);
		netWrite.UInt32(global::StringPool.Get(funcName));
		if (PacketProfiler.shouldCaptureDetailedProfiling)
		{
			global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(this.net.ID) as global::BaseEntity;
			PacketProfiler.LogDetailedOutbound(Message.Type.RPCMessage, this.net.ID, (baseEntity != null) ? baseEntity.PrefabName : null, -1, null, Epoch.Current, true, funcName);
		}
		return netWrite;
	}

	// Token: 0x0600119B RID: 4507 RVA: 0x0005F494 File Offset: 0x0005D694
	private void ClientRPCWrite<T>(NetWrite write, T arg)
	{
		write.WriteObject(arg);
	}

	// Token: 0x0600119C RID: 4508 RVA: 0x0005F4A0 File Offset: 0x0005D6A0
	protected void ClientRPCSend(NetWrite write, SendInfo sendInfo)
	{
		write.Send(sendInfo);
	}

	// Token: 0x0600119D RID: 4509 RVA: 0x0005F4AC File Offset: 0x0005D6AC
	public void ClientRPCPlayerList<T1>(Connection sourceConnection, global::BasePlayer player, string funcName, List<T1> list)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (player.net.connection == null)
		{
			return;
		}
		NetWrite write = this.ClientRPCStart(funcName);
		this.ClientRPCWrite<int>(write, list.Count);
		foreach (T1 arg in list)
		{
			this.ClientRPCWrite<T1>(write, arg);
		}
		this.ClientRPCSend(write, new SendInfo(player.net.connection)
		{
			priority = Priority.Immediate
		});
	}

	// Token: 0x0600119E RID: 4510 RVA: 0x0005F558 File Offset: 0x0005D758
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		global::BaseEntity baseEntity = this.parentEntity.Get(base.isServer);
		info.msg.baseEntity = Facepunch.Pool.Get<ProtoBuf.BaseEntity>();
		if (info.forDisk)
		{
			if (this is global::BasePlayer)
			{
				if (baseEntity == null || baseEntity.enableSaving)
				{
					info.msg.baseEntity.pos = base.transform.localPosition;
					info.msg.baseEntity.rot = base.transform.localRotation.eulerAngles;
				}
				else
				{
					info.msg.baseEntity.pos = base.transform.position;
					info.msg.baseEntity.rot = base.transform.rotation.eulerAngles;
				}
			}
			else
			{
				info.msg.baseEntity.pos = base.transform.localPosition;
				info.msg.baseEntity.rot = base.transform.localRotation.eulerAngles;
			}
		}
		else
		{
			info.msg.baseEntity.pos = this.GetNetworkPosition();
			info.msg.baseEntity.rot = this.GetNetworkRotation().eulerAngles;
			info.msg.baseEntity.time = this.GetNetworkTime();
			if (this.networkEntityScale)
			{
				info.msg.baseEntity.scale = base.transform.localScale;
			}
		}
		info.msg.baseEntity.flags = (int)this.flags;
		info.msg.baseEntity.skinid = this.skinID;
		if (info.forDisk && this is global::BasePlayer)
		{
			if (baseEntity != null && baseEntity.enableSaving)
			{
				info.msg.parent = Facepunch.Pool.Get<ParentInfo>();
				info.msg.parent.uid = this.parentEntity.uid;
				info.msg.parent.bone = this.parentBone;
			}
		}
		else if (baseEntity != null)
		{
			info.msg.parent = Facepunch.Pool.Get<ParentInfo>();
			info.msg.parent.uid = this.parentEntity.uid;
			info.msg.parent.bone = this.parentBone;
		}
		if (this.HasAnySlot())
		{
			info.msg.entitySlots = Facepunch.Pool.Get<EntitySlots>();
			info.msg.entitySlots.slotLock = this.entitySlots[0].uid;
			info.msg.entitySlots.slotFireMod = this.entitySlots[1].uid;
			info.msg.entitySlots.slotUpperModification = this.entitySlots[2].uid;
			info.msg.entitySlots.centerDecoration = this.entitySlots[5].uid;
			info.msg.entitySlots.lowerCenterDecoration = this.entitySlots[6].uid;
			info.msg.entitySlots.storageMonitor = this.entitySlots[7].uid;
		}
		if (info.forDisk && this._spawnable)
		{
			this._spawnable.Save(info);
		}
		if (info.msg.baseEntity != null)
		{
			this.AutoSaveSyncVars(info);
		}
		if (this.OwnerID != 0UL && (info.forDisk || this.ShouldNetworkOwnerInfo()))
		{
			info.msg.ownerInfo = Facepunch.Pool.Get<OwnerInfo>();
			if (info.forDisk)
			{
				info.msg.ownerInfo.steamid = this.OwnerID;
			}
			else
			{
				info.msg.ownerInfo.steamid = ((this.OwnerID == info.forConnection.userid) ? info.forConnection.userid : 0UL);
			}
		}
		if (this.Components != null)
		{
			for (int i = 0; i < this.Components.Count; i++)
			{
				if (!(this.Components[i] == null))
				{
					this.Components[i].SaveComponent(info);
				}
			}
		}
		if (info.forTransfer && this.ShouldTransferAssociatedFiles)
		{
			info.msg.associatedFiles = Facepunch.Pool.Get<AssociatedFiles>();
			info.msg.associatedFiles.files = Facepunch.Pool.Get<List<AssociatedFiles.AssociatedFile>>();
			info.msg.associatedFiles.files.AddRange(global::FileStorage.server.QueryAllByEntity(this.net.ID));
		}
	}

	// Token: 0x0600119F RID: 4511 RVA: 0x0005F9FC File Offset: 0x0005DBFC
	public override bool CanUseNetworkCache(Connection connection)
	{
		return !this.ShouldNetworkOwnerInfo() && base.CanUseNetworkCache(connection);
	}

	// Token: 0x060011A0 RID: 4512 RVA: 0x0005FA10 File Offset: 0x0005DC10
	public virtual bool ShouldNetworkOwnerInfo()
	{
		return false;
	}

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x060011A1 RID: 4513 RVA: 0x0005FA14 File Offset: 0x0005DC14
	public virtual bool ShouldTransferAssociatedFiles
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060011A2 RID: 4514 RVA: 0x0005FA18 File Offset: 0x0005DC18
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.baseEntity != null)
		{
			ProtoBuf.BaseEntity baseEntity = info.msg.baseEntity;
			global::BaseEntity.Flags old = this.flags;
			if (base.isServer)
			{
				baseEntity.flags &= -33554433;
			}
			this.flags = (global::BaseEntity.Flags)baseEntity.flags;
			this.OnFlagsChanged(old, this.flags);
			this.OnSkinChanged(this.skinID, info.msg.baseEntity.skinid);
			if (info.fromDisk)
			{
				if (baseEntity.pos.IsNaNOrInfinity())
				{
					string str = this.ToString();
					string str2 = " has broken position - ";
					Vector3 pos = baseEntity.pos;
					Debug.LogWarning(str + str2 + pos.ToString());
					baseEntity.pos = Vector3.zero;
				}
				base.transform.localPosition = baseEntity.pos;
				base.transform.localRotation = Quaternion.Euler(baseEntity.rot);
			}
		}
		if (info.msg.entitySlots != null)
		{
			this.entitySlots[0].uid = info.msg.entitySlots.slotLock;
			this.entitySlots[1].uid = info.msg.entitySlots.slotFireMod;
			this.entitySlots[2].uid = info.msg.entitySlots.slotUpperModification;
			this.entitySlots[5].uid = info.msg.entitySlots.centerDecoration;
			this.entitySlots[6].uid = info.msg.entitySlots.lowerCenterDecoration;
			this.entitySlots[7].uid = info.msg.entitySlots.storageMonitor;
		}
		else
		{
			for (int i = 0; i < this.entitySlots.Length; i++)
			{
				this.entitySlots[i] = default(global::EntityRef);
			}
		}
		if (info.msg.parent != null)
		{
			if (base.isServer)
			{
				global::BaseEntity entity = global::BaseNetworkable.serverEntities.Find(info.msg.parent.uid) as global::BaseEntity;
				this.SetParent(entity, info.msg.parent.bone, false, false);
			}
			this.parentEntity.uid = info.msg.parent.uid;
			this.parentBone = info.msg.parent.bone;
		}
		else
		{
			this.parentEntity.uid = default(NetworkableId);
			this.parentBone = 0U;
		}
		if (info.msg.ownerInfo != null)
		{
			this.OwnerID = info.msg.ownerInfo.steamid;
		}
		if (this._spawnable)
		{
			this._spawnable.Load(info);
		}
		if (info.fromTransfer && this.ShouldTransferAssociatedFiles && info.msg.associatedFiles != null && info.msg.associatedFiles.files != null)
		{
			foreach (AssociatedFiles.AssociatedFile associatedFile in info.msg.associatedFiles.files)
			{
				if (global::FileStorage.server.Store(associatedFile.data, (global::FileStorage.Type)associatedFile.type, this.net.ID, associatedFile.numID) != associatedFile.crc)
				{
					Debug.LogWarning("Associated file has a different CRC after transfer!");
				}
			}
		}
		if (info.fromDisk && info.msg.baseEntity != null && this.IsTransferProtected())
		{
			float num = (info.msg.baseEntity.protection > 0f) ? info.msg.baseEntity.protection : ConVar.Nexus.protectionDuration;
			this._transferProtectionRemaining = num;
			base.Invoke(this.DisableTransferProtectionAction, num);
		}
		if (info.msg.baseEntity != null)
		{
			this.AutoLoadSyncVars(info);
		}
		if (this.Components != null)
		{
			for (int j = 0; j < this.Components.Count; j++)
			{
				if (!(this.Components[j] == null))
				{
					this.Components[j].LoadComponent(info);
				}
			}
		}
	}

	// Token: 0x060011A3 RID: 4515 RVA: 0x0005FE70 File Offset: 0x0005E070
	public virtual void SetCreatorEntity(global::BaseEntity newCreatorEntity)
	{
		this.creatorEntity = newCreatorEntity;
	}

	// Token: 0x060011A4 RID: 4516 RVA: 0x0005FE7C File Offset: 0x0005E07C
	public virtual Vector3 GetLocalVelocityServer()
	{
		return Vector3.zero;
	}

	// Token: 0x060011A5 RID: 4517 RVA: 0x0005FE84 File Offset: 0x0005E084
	public virtual Quaternion GetAngularVelocityServer()
	{
		return Quaternion.identity;
	}

	// Token: 0x060011A6 RID: 4518 RVA: 0x0005FE8C File Offset: 0x0005E08C
	public void EnableGlobalBroadcast(bool wants)
	{
		if (this.globalBroadcast == wants)
		{
			return;
		}
		this.globalBroadcast = wants;
		this.UpdateNetworkGroup();
	}

	// Token: 0x060011A7 RID: 4519 RVA: 0x0005FEA8 File Offset: 0x0005E0A8
	public void EnableSaving(bool wants)
	{
		if (this.enableSaving == wants)
		{
			return;
		}
		this.enableSaving = wants;
		if (this.enableSaving)
		{
			global::BaseEntity.saveList.Add(this);
			return;
		}
		global::BaseEntity.saveList.Remove(this);
	}

	// Token: 0x060011A8 RID: 4520 RVA: 0x0005FEDC File Offset: 0x0005E0DC
	public void RestoreCanSave()
	{
		this.EnableSaving(this.couldSaveOriginally);
	}

	// Token: 0x060011A9 RID: 4521 RVA: 0x0005FEEC File Offset: 0x0005E0EC
	public override void ServerInit()
	{
		this._spawnable = base.GetComponent<global::Spawnable>();
		base.ServerInit();
		if (!base.isServer)
		{
			return;
		}
		this.couldSaveOriginally = this.enableSaving;
		if (this.enableSaving)
		{
			global::BaseEntity.saveList.Add(this);
		}
		if (this.flags != (global::BaseEntity.Flags)0)
		{
			this.OnFlagsChanged((global::BaseEntity.Flags)0, this.flags);
		}
		if (this.syncPosition && this.PositionTickRate >= 0f)
		{
			this.syncPosition = false;
			this.ToggleNetworkPositionTick(true);
		}
		if (global::BaseEntity.Query.Server != null)
		{
			global::BaseEntity.Query.Server.Add(this);
		}
		global::SamSite.ISamSiteTarget samSiteTarget = this as global::SamSite.ISamSiteTarget;
		if (samSiteTarget != null)
		{
			global::SamSite.ISamSiteTarget.serverList.Add(samSiteTarget);
		}
		if (Rust.Application.isServerStarted)
		{
			Facepunch.Rust.Analytics.Azure.OnEntitySpawned(this);
		}
	}

	// Token: 0x060011AA RID: 4522 RVA: 0x0005FFA0 File Offset: 0x0005E1A0
	public virtual void OnPlaced(global::BasePlayer player)
	{
	}

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x060011AB RID: 4523 RVA: 0x0005FFA4 File Offset: 0x0005E1A4
	public virtual float PositionTickRate
	{
		get
		{
			return 0.1f;
		}
	}

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x060011AC RID: 4524 RVA: 0x0005FFAC File Offset: 0x0005E1AC
	public virtual bool PositionTickFixedTime
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060011AD RID: 4525 RVA: 0x0005FFB0 File Offset: 0x0005E1B0
	protected virtual bool ShouldUpdateNetworkGroup()
	{
		return this.syncPosition;
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x0005FFB8 File Offset: 0x0005E1B8
	protected virtual bool ShouldUpdateNetworkPosition()
	{
		return this.syncPosition;
	}

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x060011AF RID: 4527 RVA: 0x0005FFC0 File Offset: 0x0005E1C0
	// (set) Token: 0x060011B0 RID: 4528 RVA: 0x0005FFC8 File Offset: 0x0005E1C8
	public Action NetworkPosTickCallback { get; private set; }

	// Token: 0x060011B1 RID: 4529 RVA: 0x0005FFD4 File Offset: 0x0005E1D4
	protected void ToggleNetworkPositionTick(bool isEnabled)
	{
		if (this.syncPosition == isEnabled)
		{
			return;
		}
		this.syncPosition = isEnabled;
		if (this.syncPosition)
		{
			if (this.NetworkPosTickCallback == null)
			{
				this.NetworkPosTickCallback = new Action(this.NetworkPositionTick);
			}
			if (this.PositionTickFixedTime)
			{
				base.InvokeRepeatingFixedTime(this.NetworkPosTickCallback);
				return;
			}
			base.InvokeRandomized(this.NetworkPosTickCallback, this.PositionTickRate, this.PositionTickRate - this.PositionTickRate * 0.05f, this.PositionTickRate * 0.05f);
			return;
		}
		else
		{
			if (this.PositionTickFixedTime)
			{
				base.CancelInvokeFixedTime(this.NetworkPosTickCallback);
				return;
			}
			base.CancelInvoke(this.NetworkPosTickCallback);
			return;
		}
	}

	// Token: 0x060011B2 RID: 4530 RVA: 0x00060084 File Offset: 0x0005E284
	public void NetworkPositionTick()
	{
		if (!base.transform.hasChanged)
		{
			if (this.ticksSinceStopped >= 6)
			{
				return;
			}
			this.ticksSinceStopped++;
		}
		else
		{
			this.ticksSinceStopped = 0;
		}
		this.TransformChanged();
		base.transform.hasChanged = false;
	}

	// Token: 0x060011B3 RID: 4531 RVA: 0x000600D4 File Offset: 0x0005E2D4
	public void TransformChanged()
	{
		if (global::BaseEntity.Query.Server != null)
		{
			global::BaseEntity.Query.Server.Move(this);
		}
		SingletonComponent<global::NpcFoodManager>.Instance.Move(this);
		SingletonComponent<global::NpcFireManager>.Instance.Move(this);
		SingletonComponent<global::SmokeGrenadeManager>.Instance.Move(this);
		if (this.net == null)
		{
			return;
		}
		base.InvalidateNetworkCache();
		if (!this.globalBroadcast && !global::ValidBounds.Test(this, base.transform.position))
		{
			this.OnInvalidPosition();
			return;
		}
		this.TryScheduleUpdateNetworkGroup();
		if (this.ShouldUpdateNetworkPosition())
		{
			base.SendNetworkUpdate_Position();
			this.OnPositionalNetworkUpdate();
		}
	}

	// Token: 0x060011B4 RID: 4532 RVA: 0x00060160 File Offset: 0x0005E360
	protected void TryScheduleUpdateNetworkGroup()
	{
		if (this.ShouldUpdateNetworkGroup() && !this.isCallingUpdateNetworkGroup)
		{
			base.Invoke(new Action(this.UpdateNetworkGroup), 5f);
			this.isCallingUpdateNetworkGroup = true;
		}
	}

	// Token: 0x060011B5 RID: 4533 RVA: 0x00060194 File Offset: 0x0005E394
	public virtual void OnPositionalNetworkUpdate()
	{
	}

	// Token: 0x060011B6 RID: 4534 RVA: 0x00060198 File Offset: 0x0005E398
	public override void Spawn()
	{
		base.Spawn();
		if (base.isServer)
		{
			base.gameObject.BroadcastOnParentSpawning();
		}
		for (int i = 0; i < this.entitySlots.Length; i++)
		{
			this.entitySlots[i] = default(global::EntityRef);
		}
	}

	// Token: 0x060011B7 RID: 4535 RVA: 0x000601E4 File Offset: 0x0005E3E4
	public void OnParentSpawning()
	{
		if (this.net != null)
		{
			return;
		}
		if (base.IsDestroyed)
		{
			return;
		}
		if (Rust.Application.isLoadingSave)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (global::GameManager.server.preProcessed.NeedsProcessing(base.gameObject, global::PreProcessPrefabOptions.Default_NoResetPosition))
		{
			global::GameManager.server.preProcessed.ProcessObject(null, base.gameObject, global::PreProcessPrefabOptions.Default_NoResetPosition);
		}
		global::BaseEntity baseEntity = (base.transform.parent != null) ? base.transform.parent.GetComponentInParent<global::BaseEntity>() : null;
		this.Spawn();
		if (baseEntity != null)
		{
			this.SetParent(baseEntity, true, false);
		}
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x0006028C File Offset: 0x0005E48C
	public void SpawnAsMapEntity()
	{
		if (this.net != null)
		{
			return;
		}
		if (base.IsDestroyed)
		{
			return;
		}
		if (((base.transform.parent != null) ? base.transform.parent.GetComponentInParent<global::BaseEntity>() : null) == null)
		{
			if (global::GameManager.server.preProcessed.NeedsProcessing(base.gameObject, global::PreProcessPrefabOptions.Default_NoResetPosition))
			{
				global::GameManager.server.preProcessed.ProcessObject(null, base.gameObject, global::PreProcessPrefabOptions.Default_NoResetPosition);
			}
			base.transform.parent = null;
			SceneManager.MoveGameObjectToScene(base.gameObject, Rust.Server.EntityScene);
			base.gameObject.SetActive(true);
			this.Spawn();
		}
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x00060340 File Offset: 0x0005E540
	public virtual void PostMapEntitySpawn()
	{
	}

	// Token: 0x060011BA RID: 4538 RVA: 0x00060344 File Offset: 0x0005E544
	internal override void DoServerDestroy()
	{
		if (Rust.Application.isServerStarted)
		{
			Facepunch.Rust.Analytics.Azure.OnEntityDestroyed(this);
		}
		this.ToggleNetworkPositionTick(false);
		if (this.enableSaving)
		{
			global::BaseEntity.saveList.Remove(this);
		}
		this.enableSaving = this.couldSaveOriginally;
		this.RemoveFromTriggers();
		if (this.children != null)
		{
			global::BaseEntity[] array = this.children.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].OnParentRemoved();
			}
		}
		this.SetParent(null, true, false);
		if (global::BaseEntity.Query.Server != null)
		{
			global::BaseEntity.Query.Server.Remove(this, false);
		}
		SingletonComponent<global::NpcFireManager>.Instance.Remove(this);
		global::SamSite.ISamSiteTarget samSiteTarget = this as global::SamSite.ISamSiteTarget;
		if (samSiteTarget != null)
		{
			global::SamSite.ISamSiteTarget.serverList.Remove(samSiteTarget);
		}
		base.DoServerDestroy();
	}

	// Token: 0x060011BB RID: 4539 RVA: 0x000603F8 File Offset: 0x0005E5F8
	internal virtual void OnParentRemoved()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060011BC RID: 4540 RVA: 0x00060404 File Offset: 0x0005E604
	public virtual void OnInvalidPosition()
	{
		Debug.Log(string.Concat(new string[]
		{
			"Invalid Position: ",
			(this != null) ? this.ToString() : null,
			" ",
			base.transform.position.ToString(),
			" (destroying)"
		}));
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x0006046C File Offset: 0x0005E66C
	public global::BaseCorpse DropCorpse(string strCorpsePrefab, global::BasePlayer.PlayerFlags playerFlagsOnDeath = (global::BasePlayer.PlayerFlags)0, ModelState modelState = null)
	{
		return this.DropCorpse(strCorpsePrefab, base.transform.position, base.transform.rotation, playerFlagsOnDeath, modelState);
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x00060490 File Offset: 0x0005E690
	public global::BaseCorpse DropCorpse(string strCorpsePrefab, Vector3 posOnDeath, Quaternion rotOnDeath, global::BasePlayer.PlayerFlags playerFlagsOnDeath = (global::BasePlayer.PlayerFlags)0, ModelState modelState = null)
	{
		Assert.IsTrue(base.isServer, "DropCorpse called on client!");
		if (!ConVar.Server.corpses)
		{
			return null;
		}
		if (string.IsNullOrEmpty(strCorpsePrefab))
		{
			return null;
		}
		global::BaseCorpse baseCorpse = global::GameManager.server.CreateEntity(strCorpsePrefab, default(Vector3), default(Quaternion), true) as global::BaseCorpse;
		if (baseCorpse == null)
		{
			string str = "Error creating corpse: ";
			GameObject gameObject = base.gameObject;
			Debug.LogWarning(str + ((gameObject != null) ? gameObject.ToString() : null) + " - " + strCorpsePrefab);
			return null;
		}
		baseCorpse.ServerInitCorpse(this, posOnDeath, rotOnDeath, playerFlagsOnDeath, modelState);
		return baseCorpse;
	}

	// Token: 0x060011BF RID: 4543 RVA: 0x00060524 File Offset: 0x0005E724
	public override void UpdateNetworkGroup()
	{
		Assert.IsTrue(base.isServer, "UpdateNetworkGroup called on clientside entity!");
		this.isCallingUpdateNetworkGroup = false;
		if (this.net == null)
		{
			return;
		}
		if (Network.Net.sv == null)
		{
			return;
		}
		if (Network.Net.sv.visibility == null)
		{
			return;
		}
		using (TimeWarning.New("UpdateNetworkGroup", 0))
		{
			if (this.globalBroadcast)
			{
				Group globalNetworkGroup = global::BaseNetworkable.GetGlobalNetworkGroup(this.globalNetworkBehavior);
				if (this.net.SwitchGroup(globalNetworkGroup))
				{
					base.SendNetworkGroupChange();
				}
			}
			else
			{
				global::BaseEntity parentEntity = base.GetParentEntity();
				if (this.parentEntity.IsSet() && !parentEntity.IsValid() && this.ShouldInheritNetworkGroup())
				{
					if (!Rust.Application.isLoadingSave)
					{
						Debug.LogWarning("UpdateNetworkGroup: Missing parent entity " + this.parentEntity.uid.ToString());
						base.Invoke(new Action(this.UpdateNetworkGroup), 2f);
						this.isCallingUpdateNetworkGroup = true;
					}
				}
				else if (this.ShouldInheritNetworkGroup() && this.parentEntity.IsSet() && parentEntity.IsValid() && parentEntity.ShouldChildrenInheritNetworkGroup())
				{
					if (parentEntity != null)
					{
						if (this.net.SwitchGroup(parentEntity.net.group))
						{
							base.SendNetworkGroupChange();
						}
					}
					else
					{
						GameObject gameObject = base.gameObject;
						Debug.LogWarning(((gameObject != null) ? gameObject.ToString() : null) + ": has parent id - but couldn't find parent! " + this.parentEntity.ToString());
					}
				}
				else if (base.limitNetworking && !(this is global::BasePlayer))
				{
					if (this.net.SwitchGroup(global::BaseNetworkable.LimboNetworkGroup))
					{
						base.SendNetworkGroupChange();
					}
				}
				else
				{
					base.UpdateNetworkGroup();
				}
			}
		}
	}

	// Token: 0x060011C0 RID: 4544 RVA: 0x000606F4 File Offset: 0x0005E8F4
	public virtual void Eat(global::BaseNpc baseNpc, float timeSpent)
	{
		baseNpc.AddCalories(100f);
	}

	// Token: 0x060011C1 RID: 4545 RVA: 0x00060704 File Offset: 0x0005E904
	public virtual void OnDeployed(global::BaseEntity parent, global::BasePlayer deployedBy, global::Item fromItem)
	{
	}

	// Token: 0x060011C2 RID: 4546 RVA: 0x00060708 File Offset: 0x0005E908
	public override bool ShouldNetworkTo(global::BasePlayer player)
	{
		if (player == this)
		{
			return true;
		}
		if (this.IsTransferProtected())
		{
			return false;
		}
		global::BaseEntity parentEntity = base.GetParentEntity();
		if (base.limitNetworking)
		{
			if (parentEntity == null)
			{
				return false;
			}
			if (parentEntity != player)
			{
				return false;
			}
		}
		if (this.ShouldInheritNetworkGroup() && parentEntity != null && parentEntity.ShouldChildrenInheritNetworkGroup())
		{
			return parentEntity.ShouldNetworkTo(player);
		}
		return base.ShouldNetworkTo(player);
	}

	// Token: 0x060011C3 RID: 4547 RVA: 0x00060778 File Offset: 0x0005E978
	public virtual void AttackerInfo(PlayerLifeStory.DeathInfo info)
	{
		info.attackerName = base.ShortPrefabName;
		info.attackerSteamID = 0UL;
		info.inflictorName = "";
	}

	// Token: 0x060011C4 RID: 4548 RVA: 0x0006079C File Offset: 0x0005E99C
	public virtual void Push(Vector3 velocity)
	{
		this.SetVelocity(velocity);
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x000607A8 File Offset: 0x0005E9A8
	public virtual void ApplyInheritedVelocity(Vector3 velocity)
	{
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component)
		{
			component.velocity = Vector3.Lerp(component.velocity, velocity, 10f * UnityEngine.Time.fixedDeltaTime);
			component.angularVelocity *= Mathf.Clamp01(1f - 10f * UnityEngine.Time.fixedDeltaTime);
			component.AddForce(-UnityEngine.Physics.gravity * Mathf.Clamp01(0.9f), ForceMode.Acceleration);
		}
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x00060828 File Offset: 0x0005EA28
	public virtual void SetVelocity(Vector3 velocity)
	{
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component)
		{
			component.velocity = velocity;
		}
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x0006084C File Offset: 0x0005EA4C
	public virtual void SetAngularVelocity(Vector3 velocity)
	{
		Rigidbody component = base.GetComponent<Rigidbody>();
		if (component)
		{
			component.angularVelocity = velocity;
		}
	}

	// Token: 0x060011C8 RID: 4552 RVA: 0x00060870 File Offset: 0x0005EA70
	public virtual Vector3 GetDropPosition()
	{
		return base.transform.position;
	}

	// Token: 0x060011C9 RID: 4553 RVA: 0x00060880 File Offset: 0x0005EA80
	public virtual Vector3 GetDropVelocity()
	{
		return this.GetInheritedDropVelocity() + Vector3.up;
	}

	// Token: 0x060011CA RID: 4554 RVA: 0x00060894 File Offset: 0x0005EA94
	public virtual bool OnStartBeingLooted(global::BasePlayer baseEntity)
	{
		return true;
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x060011CB RID: 4555 RVA: 0x00060898 File Offset: 0x0005EA98
	// (set) Token: 0x060011CC RID: 4556 RVA: 0x000608A8 File Offset: 0x0005EAA8
	public virtual Vector3 ServerPosition
	{
		get
		{
			return base.transform.localPosition;
		}
		set
		{
			if (base.transform.localPosition == value)
			{
				return;
			}
			base.transform.localPosition = value;
			base.transform.hasChanged = true;
		}
	}

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x060011CD RID: 4557 RVA: 0x000608D8 File Offset: 0x0005EAD8
	// (set) Token: 0x060011CE RID: 4558 RVA: 0x000608E8 File Offset: 0x0005EAE8
	public virtual Vector3 ServerWorldPosition
	{
		get
		{
			return base.transform.position;
		}
		set
		{
			if (base.transform.position == value)
			{
				return;
			}
			base.transform.position = value;
			base.transform.hasChanged = true;
		}
	}

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x060011CF RID: 4559 RVA: 0x00060918 File Offset: 0x0005EB18
	// (set) Token: 0x060011D0 RID: 4560 RVA: 0x00060928 File Offset: 0x0005EB28
	public virtual Quaternion ServerRotation
	{
		get
		{
			return base.transform.localRotation;
		}
		set
		{
			if (base.transform.localRotation == value)
			{
				return;
			}
			base.transform.localRotation = value;
			base.transform.hasChanged = true;
		}
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x00060958 File Offset: 0x0005EB58
	public virtual string Admin_Who()
	{
		return string.Format("Owner ID: {0}", this.OwnerID);
	}

	// Token: 0x060011D2 RID: 4562 RVA: 0x00060970 File Offset: 0x0005EB70
	public virtual bool BuoyancyWake()
	{
		return false;
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x00060974 File Offset: 0x0005EB74
	public virtual bool BuoyancySleep(bool inWater)
	{
		return false;
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x00060978 File Offset: 0x0005EB78
	public virtual bool AllowInitChildSupports()
	{
		return false;
	}

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x060011D5 RID: 4565 RVA: 0x0006097C File Offset: 0x0005EB7C
	// (set) Token: 0x060011D6 RID: 4566 RVA: 0x00060984 File Offset: 0x0005EB84
	public virtual Vector3 ServerNavMeshPos
	{
		get
		{
			return this.ServerWorldPosition;
		}
		set
		{
			this.ServerWorldPosition = value;
		}
	}

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x060011D7 RID: 4567 RVA: 0x00060990 File Offset: 0x0005EB90
	public virtual Matrix4x4 WorldToNavMeshSpace
	{
		get
		{
			return Matrix4x4.identity;
		}
	}

	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x060011D8 RID: 4568 RVA: 0x00060998 File Offset: 0x0005EB98
	public virtual Matrix4x4 NavMeshToWorldSpace
	{
		get
		{
			return Matrix4x4.identity;
		}
	}

	// Token: 0x060011D9 RID: 4569 RVA: 0x000609A0 File Offset: 0x0005EBA0
	public global::BaseEntity.Axis HasMovedInLS(int frame)
	{
		if (this.oldPosLSFrame != frame)
		{
			Vector3 localPosition = base.transform.localPosition;
			this.hasMovedLS = global::BaseEntity.ComparePos(this.oldPosLS, localPosition);
			this.oldPosLSFrame = frame;
			this.oldPosLS = localPosition;
		}
		return this.hasMovedLS;
	}

	// Token: 0x060011DA RID: 4570 RVA: 0x000609E8 File Offset: 0x0005EBE8
	public static global::BaseEntity.Axis ComparePos(Vector3 from, Vector3 to)
	{
		global::BaseEntity.Axis axis = global::BaseEntity.Axis.None;
		Vector3 vector = to - from;
		if (vector.x * vector.x >= 9.9999994E-11f)
		{
			axis |= global::BaseEntity.Axis.X;
		}
		if (vector.y * vector.y >= 9.9999994E-11f)
		{
			axis |= global::BaseEntity.Axis.Y;
		}
		if (vector.z * vector.z >= 9.9999994E-11f)
		{
			axis |= global::BaseEntity.Axis.Z;
		}
		return axis;
	}

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x060011DB RID: 4571 RVA: 0x00060A48 File Offset: 0x0005EC48
	public float radiationLevel
	{
		get
		{
			if (this.triggers == null)
			{
				return 0f;
			}
			float num = 0f;
			for (int i = 0; i < this.triggers.Count; i++)
			{
				global::TriggerRadiation triggerRadiation = this.triggers[i] as global::TriggerRadiation;
				if (!(triggerRadiation == null))
				{
					Vector3 position = this.GetNetworkPosition();
					global::BaseEntity parentEntity = base.GetParentEntity();
					if (parentEntity != null)
					{
						position = parentEntity.transform.TransformPoint(position);
					}
					num = Mathf.Max(num, triggerRadiation.GetRadiationForPosition(position, this.RadiationProtection(), this));
				}
			}
			return num;
		}
	}

	// Token: 0x060011DC RID: 4572 RVA: 0x00060AD8 File Offset: 0x0005ECD8
	public virtual float RadiationProtection()
	{
		return 0f;
	}

	// Token: 0x060011DD RID: 4573 RVA: 0x00060AE0 File Offset: 0x0005ECE0
	public virtual float RadiationExposureFraction()
	{
		return 1f;
	}

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x060011DE RID: 4574 RVA: 0x00060AE8 File Offset: 0x0005ECE8
	public float currentTemperature
	{
		get
		{
			float num = global::Climate.GetTemperature(base.transform.position);
			if (this.triggers == null)
			{
				return num;
			}
			for (int i = 0; i < this.triggers.Count; i++)
			{
				global::TriggerTemperature triggerTemperature = this.triggers[i] as global::TriggerTemperature;
				if (!(triggerTemperature == null))
				{
					num = triggerTemperature.WorkoutTemperature(base.transform.position, num);
				}
			}
			return num;
		}
	}

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x060011DF RID: 4575 RVA: 0x00060B58 File Offset: 0x0005ED58
	public float currentEnvironmentalWetness
	{
		get
		{
			if (this.triggers == null)
			{
				return 0f;
			}
			float num = 0f;
			Vector3 networkPosition = this.GetNetworkPosition();
			foreach (global::TriggerBase triggerBase in this.triggers)
			{
				global::TriggerWetness triggerWetness = triggerBase as global::TriggerWetness;
				if (triggerWetness != null)
				{
					num += triggerWetness.WorkoutWetness(networkPosition);
				}
			}
			return Mathf.Clamp01(num);
		}
	}

	// Token: 0x060011E0 RID: 4576 RVA: 0x00060BD8 File Offset: 0x0005EDD8
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.FromOwner(true)]
	private void BroadcastSignalFromClient(global::BaseEntity.RPCMessage msg)
	{
		uint num = global::StringPool.Get("BroadcastSignalFromClient");
		if (num == 0U)
		{
			return;
		}
		global::BasePlayer player = msg.player;
		if (player == null)
		{
			return;
		}
		if (!player.rpcHistory.TryIncrement(num, (ulong)((long)ConVar.Server.maxpacketspersecond_rpc_signal)))
		{
			return;
		}
		global::BaseEntity.Signal signal = (global::BaseEntity.Signal)msg.read.Int32();
		string arg = msg.read.String(256, false);
		if (this.BroadcastSignalFromClientFilter(signal))
		{
			return;
		}
		this.SignalBroadcast(signal, arg, msg.connection);
		this.OnReceivedSignalServer(signal, arg);
	}

	// Token: 0x060011E1 RID: 4577 RVA: 0x00060C58 File Offset: 0x0005EE58
	protected virtual bool BroadcastSignalFromClientFilter(global::BaseEntity.Signal signal)
	{
		return false;
	}

	// Token: 0x060011E2 RID: 4578 RVA: 0x00060C5C File Offset: 0x0005EE5C
	protected virtual void OnReceivedSignalServer(global::BaseEntity.Signal signal, string arg)
	{
		SingletonComponent<global::NpcFireManager>.Instance.OnReceivedSignalServer(this, signal, arg);
	}

	// Token: 0x060011E3 RID: 4579 RVA: 0x00060C6C File Offset: 0x0005EE6C
	public void SignalBroadcast(global::BaseEntity.Signal signal, string arg, Connection sourceConnection = null)
	{
		if (this.net == null)
		{
			return;
		}
		if (this.net.group == null || base.limitNetworking)
		{
			return;
		}
		if (Interface.CallHook("OnSignalBroadcast", this, sourceConnection, signal, arg) != null)
		{
			return;
		}
		this.ClientRPC(global::RpcTarget.NetworkGroup("SignalFromServerEx", this, SendMethod.Unreliable, Priority.Immediate), (int)signal, arg, (sourceConnection != null) ? sourceConnection.userid : 0UL);
	}

	// Token: 0x060011E4 RID: 4580 RVA: 0x00060CD4 File Offset: 0x0005EED4
	public void SignalBroadcast(global::BaseEntity.Signal signal, Connection sourceConnection = null)
	{
		if (this.net == null)
		{
			return;
		}
		if (this.net.group == null)
		{
			return;
		}
		this.ClientRPC(global::RpcTarget.NetworkGroup("SignalFromServer", this, SendMethod.Unreliable, Priority.Immediate), (int)signal, (sourceConnection != null) ? sourceConnection.userid : 0UL);
	}

	// Token: 0x060011E5 RID: 4581 RVA: 0x00060D10 File Offset: 0x0005EF10
	private bool IsEffectVisibleTo(global::BasePlayer player)
	{
		return !this.IsUnderground(true) || player.IsUnderground(true);
	}

	// Token: 0x060011E6 RID: 4582 RVA: 0x00060D24 File Offset: 0x0005EF24
	public void SignalBroadcast(global::BaseEntity.Signal signal, string arg, Connection sourceConnection, string fallbackEffect, float maxDistance = 0f)
	{
		bool flag = maxDistance > 0f;
		if ((!flag || !ConVar.Server.long_distance_sounds) && !global::ServerOcclusion.OcclusionEnabled)
		{
			this.SignalBroadcast(signal, arg, sourceConnection);
			return;
		}
		if (this.net == null)
		{
			return;
		}
		if (this.net.group == null)
		{
			return;
		}
		using (PooledHashSet<ulong> pooledHashSet = Facepunch.Pool.Get<PooledHashSet<ulong>>())
		{
			using (PooledList<Connection> pooledList = Facepunch.Pool.Get<PooledList<Connection>>())
			{
				using (PooledList<Connection> pooledList2 = Facepunch.Pool.Get<PooledList<Connection>>())
				{
					foreach (Connection connection in this.net.group.subscribers)
					{
						global::BasePlayer basePlayer = connection.player as global::BasePlayer;
						if (basePlayer != null && !(basePlayer == null))
						{
							pooledHashSet.Add(basePlayer.userID.Get());
							if (this.ShouldNetworkTo(basePlayer))
							{
								pooledList.Add(connection);
							}
							else if (this.IsEffectVisibleTo(basePlayer))
							{
								pooledList2.Add(connection);
							}
						}
					}
					if (flag)
					{
						using (TimeWarning.New("BaseEntity.Signal.LongDistanceSound", 0))
						{
							foreach (Connection connection2 in global::BaseNetworkable.GetConnectionsWithin(base.transform.position, maxDistance, false, true, false))
							{
								global::BasePlayer basePlayer2 = connection2.player as global::BasePlayer;
								if (basePlayer2 != null && !(basePlayer2 == null) && !pooledHashSet.Contains(basePlayer2.userID.Get()) && this.IsEffectVisibleTo(basePlayer2))
								{
									pooledList2.Add(connection2);
								}
							}
						}
					}
					if (pooledList.Count > 0)
					{
						this.ClientRPC(global::RpcTarget.Players("SignalFromServerEx", pooledList, SendMethod.Unreliable, Priority.Immediate), (int)signal, arg, (sourceConnection != null) ? sourceConnection.userid : 0UL);
					}
					if (pooledList2.Count > 0)
					{
						global::Effect.server.Run(fallbackEffect, base.transform.position, base.transform.up, sourceConnection, false, pooledList2, 0, global::Effect.Type.Generic);
					}
				}
			}
		}
	}

	// Token: 0x060011E7 RID: 4583 RVA: 0x00060FC0 File Offset: 0x0005F1C0
	protected virtual void OnSkinChanged(ulong oldSkinID, ulong newSkinID)
	{
		if (oldSkinID == newSkinID)
		{
			return;
		}
		this.skinID = newSkinID;
	}

	// Token: 0x060011E8 RID: 4584 RVA: 0x00060FD0 File Offset: 0x0005F1D0
	protected virtual void OnSkinPreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (clientside && Skinnable.All != null && Skinnable.FindForEntity(name) != null)
		{
			Rust.Workshop.WorkshopSkin.Prepare(rootObj);
			MaterialReplacement.Prepare(rootObj);
		}
	}

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x060011E9 RID: 4585 RVA: 0x00060FF8 File Offset: 0x0005F1F8
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060011EA RID: 4586 RVA: 0x00060FFC File Offset: 0x0005F1FC
	public virtual void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		this.OnSkinPreProcess(preProcess, rootObj, name, serverside, clientside, bundling);
	}

	// Token: 0x060011EB RID: 4587 RVA: 0x00061010 File Offset: 0x0005F210
	public virtual bool HasAnySlot()
	{
		for (int i = 0; i < this.entitySlots.Length; i++)
		{
			if (this.entitySlots[i].IsValid(base.isServer))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060011EC RID: 4588 RVA: 0x0006104C File Offset: 0x0005F24C
	public global::BaseEntity GetSlot(global::BaseEntity.Slot slot)
	{
		return this.entitySlots[(int)slot].Get(base.isServer);
	}

	// Token: 0x060011ED RID: 4589 RVA: 0x00061068 File Offset: 0x0005F268
	public global::BaseLock GetLock()
	{
		return this.GetSlot(global::BaseEntity.Slot.Lock) as global::BaseLock;
	}

	// Token: 0x060011EE RID: 4590 RVA: 0x00061078 File Offset: 0x0005F278
	public string GetSlotAnchorName(global::BaseEntity.Slot slot)
	{
		return slot.ToString().ToLower();
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x0006108C File Offset: 0x0005F28C
	public void SetSlot(global::BaseEntity.Slot slot, global::BaseEntity ent)
	{
		this.entitySlots[(int)slot].Set(ent);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x000610A8 File Offset: 0x0005F2A8
	public global::EntityRef[] GetSlots()
	{
		return this.entitySlots;
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x000610B0 File Offset: 0x0005F2B0
	public void SetSlots(global::EntityRef[] newSlots)
	{
		this.entitySlots = newSlots;
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x000610BC File Offset: 0x0005F2BC
	public virtual bool HasSlot(global::BaseEntity.Slot slot)
	{
		return false;
	}

	// Token: 0x060011F3 RID: 4595 RVA: 0x000610C0 File Offset: 0x0005F2C0
	protected void QueueSyncVar(byte nameID)
	{
		if (base.isServer)
		{
			if (nameID >= 32)
			{
				Debug.LogError(string.Format("nameID {0} is out of bitmask range (must be 0-{1})", nameID, 31));
				return;
			}
			this.WarmupSyncVars();
			this._serverSyncVarQueue |= 1U << (int)nameID;
		}
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x00061110 File Offset: 0x0005F310
	private void SendPackedSyncVarQueue()
	{
		this.SV_PackedSyncVarSendQueue();
	}

	// Token: 0x060011F5 RID: 4597 RVA: 0x00061118 File Offset: 0x0005F318
	private void SyncVarNetSend(NetWrite write, SendInfo sendInfo)
	{
		write.Send(sendInfo);
	}

	// Token: 0x060011F6 RID: 4598 RVA: 0x00061124 File Offset: 0x0005F324
	public void WarmupSyncVars()
	{
		if (this._sendPackedSyncVarQueueAction == null)
		{
			this._sendPackedSyncVarQueueAction = new Action(this.SendPackedSyncVarQueue);
		}
		if (!base.IsInvoking(this._sendPackedSyncVarQueueAction))
		{
			base.Invoke(this._sendPackedSyncVarQueueAction, 0.0333f);
		}
	}

	// Token: 0x060011F7 RID: 4599 RVA: 0x00061160 File Offset: 0x0005F360
	public void StopSyncVars()
	{
		if (base.IsInvoking(this._sendPackedSyncVarQueueAction))
		{
			base.CancelInvoke(this._sendPackedSyncVarQueueAction);
		}
	}

	// Token: 0x060011F8 RID: 4600 RVA: 0x0006117C File Offset: 0x0005F37C
	protected NetWrite SV_PackedSyncVarNetStart()
	{
		NetWrite result;
		using (TimeWarning.New("PackedSyncVar", 0))
		{
			NetWrite netWrite = Network.Net.sv.StartWrite();
			using (TimeWarning.New("Headers", 0))
			{
				netWrite.PacketID(Message.Type.PackedSyncVar);
				netWrite.EntityID(this.net.ID);
				netWrite.UInt32(this._serverSyncVarQueue);
				if (PacketProfiler.shouldCaptureDetailedProfiling)
				{
					global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(this.net.ID) as global::BaseEntity;
					PacketProfiler.LogDetailedOutbound(Message.Type.PackedSyncVar, this.net.ID, (baseEntity != null) ? baseEntity.PrefabName : null, -1, null, Epoch.Current, true, "");
				}
				result = netWrite;
			}
		}
		return result;
	}

	// Token: 0x060011F9 RID: 4601 RVA: 0x0006125C File Offset: 0x0005F45C
	protected void SV_PackedSyncVarSendQueue()
	{
		if (this._serverSyncVarQueue == 0U)
		{
			return;
		}
		if (Network.Net.sv == null || !Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		using (TimeWarning.New("PackedSyncVarQueue", 0))
		{
			base.SendDemoTransientEntity();
			NetWrite netWrite = this.SV_PackedSyncVarNetStart();
			for (byte b = 0; b < 32; b += 1)
			{
				if ((this._serverSyncVarQueue & 1U << (int)b) != 0U)
				{
					this.WriteSyncVar(b, netWrite);
					this.HandleCache(b);
				}
			}
			this._serverSyncVarQueue = 0U;
			this.SyncVarNetSend(netWrite, new SendInfo(this.net.group.subscribers));
		}
	}

	// Token: 0x060011FA RID: 4602 RVA: 0x00061314 File Offset: 0x0005F514
	private NetWrite SV_SyncVarNetStart(byte nameID)
	{
		NetWrite result;
		using (TimeWarning.New("SyncVar", 0))
		{
			base.SendDemoTransientEntity();
			NetWrite netWrite = Network.Net.sv.StartWrite();
			using (TimeWarning.New("Headers", 0))
			{
				netWrite.PacketID(Message.Type.SyncVar);
				netWrite.EntityID(this.net.ID);
				netWrite.UInt8(nameID);
				if (PacketProfiler.shouldCaptureDetailedProfiling)
				{
					global::BaseEntity baseEntity = global::BaseNetworkable.serverEntities.Find(this.net.ID) as global::BaseEntity;
					PacketProfiler.LogDetailedOutbound(Message.Type.SyncVar, this.net.ID, (baseEntity != null) ? baseEntity.PrefabName : null, -1, null, Epoch.Current, true, "");
				}
				result = netWrite;
			}
		}
		return result;
	}

	// Token: 0x060011FB RID: 4603 RVA: 0x000613F4 File Offset: 0x0005F5F4
	protected void SV_SyncVarSend(byte nameID)
	{
		if (Network.Net.sv == null || !Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		NetWrite netWrite = this.SV_SyncVarNetStart(nameID);
		this.WriteSyncVar(nameID, netWrite);
		this.HandleCache(nameID);
		this.SyncVarNetSend(netWrite, new SendInfo(this.net.group.subscribers));
	}

	// Token: 0x060011FC RID: 4604 RVA: 0x00061454 File Offset: 0x0005F654
	protected void SyncVarNetWrite<T>(NetWrite write, T arg)
	{
		using (TimeWarning.New("Objects", 0))
		{
			write.WriteObject(arg);
		}
	}

	// Token: 0x060011FD RID: 4605 RVA: 0x00061490 File Offset: 0x0005F690
	private void HandleCache(byte nameID)
	{
		if (this.ShouldInvalidateCache(nameID))
		{
			base.InvalidateNetworkCache();
		}
	}

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x060011FE RID: 4606 RVA: 0x000614A4 File Offset: 0x0005F6A4
	public virtual global::BaseEntity.TraitFlag Traits
	{
		get
		{
			return global::BaseEntity.TraitFlag.None;
		}
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x000614A8 File Offset: 0x0005F6A8
	public bool HasTrait(global::BaseEntity.TraitFlag f)
	{
		return (this.Traits & f) == f;
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x000614B8 File Offset: 0x0005F6B8
	public bool HasAnyTrait(global::BaseEntity.TraitFlag f)
	{
		return (this.Traits & f) > global::BaseEntity.TraitFlag.None;
	}

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x06001201 RID: 4609 RVA: 0x000614C8 File Offset: 0x0005F6C8
	// (set) Token: 0x06001202 RID: 4610 RVA: 0x000614D0 File Offset: 0x0005F6D0
	public bool IsForceUpdatingTriggers { get; private set; }

	// Token: 0x06001203 RID: 4611 RVA: 0x000614DC File Offset: 0x0005F6DC
	public virtual bool EnterTrigger(global::TriggerBase trigger)
	{
		if (this.triggers == null)
		{
			this.triggers = Facepunch.Pool.Get<List<global::TriggerBase>>();
		}
		this.triggers.Add(trigger);
		return true;
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x00061500 File Offset: 0x0005F700
	public virtual void LeaveTrigger(global::TriggerBase trigger)
	{
		if (this.triggers == null)
		{
			return;
		}
		this.triggers.Remove(trigger);
		if (this.triggers.Count == 0)
		{
			Facepunch.Pool.FreeUnmanaged<global::TriggerBase>(ref this.triggers);
		}
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x00061530 File Offset: 0x0005F730
	public void RemoveFromTriggers()
	{
		if (this.triggers == null)
		{
			return;
		}
		using (TimeWarning.New("RemoveFromTriggers", 0))
		{
			List<global::TriggerBase> list = this.triggers.ShallowClonePooled<global::TriggerBase>();
			foreach (global::TriggerBase triggerBase in list)
			{
				if (triggerBase)
				{
					triggerBase.RemoveEntity(this);
				}
			}
			Facepunch.Pool.FreeUnmanaged<global::TriggerBase>(ref list);
			if (this.triggers != null && this.triggers.Count == 0)
			{
				Facepunch.Pool.FreeUnmanaged<global::TriggerBase>(ref this.triggers);
			}
		}
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x000615E8 File Offset: 0x0005F7E8
	public T FindTrigger<T>() where T : global::TriggerBase
	{
		if (this.triggers == null)
		{
			return default(T);
		}
		foreach (global::TriggerBase triggerBase in this.triggers)
		{
			if (!(triggerBase as T == null))
			{
				return triggerBase as T;
			}
		}
		return default(T);
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x00061678 File Offset: 0x0005F878
	public bool FindTrigger<T>(out T result) where T : global::TriggerBase
	{
		result = this.FindTrigger<T>();
		return result != null;
	}

	// Token: 0x06001208 RID: 4616 RVA: 0x00061698 File Offset: 0x0005F898
	private void ForceUpdateTriggersAction()
	{
		if (!base.IsDestroyed)
		{
			this.ForceUpdateTriggers(false, true, false);
		}
	}

	// Token: 0x06001209 RID: 4617 RVA: 0x000616AC File Offset: 0x0005F8AC
	public void ForceUpdateTriggers(bool enter = true, bool exit = true, bool invoke = true)
	{
		List<global::TriggerBase> list = Facepunch.Pool.Get<List<global::TriggerBase>>();
		List<global::TriggerBase> list2 = Facepunch.Pool.Get<List<global::TriggerBase>>();
		if (this.triggers != null)
		{
			list.AddRange(this.triggers);
		}
		Collider componentInChildren = base.GetComponentInChildren<Collider>();
		if (componentInChildren is CapsuleCollider)
		{
			CapsuleCollider capsuleCollider = componentInChildren as CapsuleCollider;
			Vector3 point = base.transform.position + new Vector3(0f, capsuleCollider.radius, 0f);
			Vector3 point2 = base.transform.position + new Vector3(0f, capsuleCollider.height - capsuleCollider.radius, 0f);
			global::GamePhysics.OverlapCapsule<global::TriggerBase>(point, point2, capsuleCollider.radius, list2, 262144, QueryTriggerInteraction.Collide);
		}
		else if (componentInChildren is BoxCollider)
		{
			BoxCollider boxCollider = componentInChildren as BoxCollider;
			global::GamePhysics.OverlapOBB<global::TriggerBase>(new OBB(base.transform.position, base.transform.lossyScale, base.transform.rotation, new Bounds(boxCollider.center, boxCollider.size)), list2, 262144, QueryTriggerInteraction.Collide);
		}
		else if (componentInChildren is SphereCollider)
		{
			SphereCollider sphereCollider = componentInChildren as SphereCollider;
			global::GamePhysics.OverlapSphere<global::TriggerBase>(base.transform.TransformPoint(sphereCollider.center), sphereCollider.radius, list2, 262144, QueryTriggerInteraction.Collide);
		}
		else
		{
			list2.AddRange(list);
		}
		this.IsForceUpdatingTriggers = true;
		if (exit)
		{
			foreach (global::TriggerBase triggerBase in list)
			{
				if (!list2.Contains(triggerBase))
				{
					triggerBase.OnTriggerExit(componentInChildren);
				}
			}
		}
		if (enter)
		{
			foreach (global::TriggerBase triggerBase2 in list2)
			{
				if (!list.Contains(triggerBase2))
				{
					triggerBase2.OnTriggerEnter(componentInChildren);
				}
			}
		}
		this.IsForceUpdatingTriggers = false;
		Facepunch.Pool.FreeUnmanaged<global::TriggerBase>(ref list);
		Facepunch.Pool.FreeUnmanaged<global::TriggerBase>(ref list2);
		if (invoke)
		{
			base.Invoke(new Action(this.ForceUpdateTriggersAction), UnityEngine.Time.time - UnityEngine.Time.fixedTime + UnityEngine.Time.fixedDeltaTime * 1.5f);
		}
	}

	// Token: 0x0600120A RID: 4618 RVA: 0x000618D8 File Offset: 0x0005FAD8
	public virtual bool InHostileWarningZone()
	{
		if (this.triggers == null)
		{
			return false;
		}
		for (int i = 0; i < this.triggers.Count; i++)
		{
			global::TriggerHostileWarningZone triggerHostileWarningZone = this.triggers[i] as global::TriggerHostileWarningZone;
			if (!(triggerHostileWarningZone == null) && triggerHostileWarningZone.WarningEnabled(this))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600120B RID: 4619 RVA: 0x0006192C File Offset: 0x0005FB2C
	public virtual bool InSafeZone()
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode != null && !activeGameMode.safeZone)
		{
			return false;
		}
		float num = 0f;
		Vector3 position = base.transform.position;
		if (this.triggers != null)
		{
			for (int i = 0; i < this.triggers.Count; i++)
			{
				global::TriggerSafeZone triggerSafeZone = this.triggers[i] as global::TriggerSafeZone;
				if (!(triggerSafeZone == null))
				{
					float safeLevel = triggerSafeZone.GetSafeLevel(position);
					if (safeLevel > num)
					{
						num = safeLevel;
					}
				}
			}
		}
		return num > 0f;
	}

	// Token: 0x0600120C RID: 4620 RVA: 0x000619BC File Offset: 0x0005FBBC
	public global::TriggerParent FindSuitableParent()
	{
		if (this.triggers == null)
		{
			return null;
		}
		foreach (global::TriggerBase triggerBase in this.triggers)
		{
			global::TriggerParent triggerParent = triggerBase as global::TriggerParent;
			if (triggerParent != null && triggerParent.ShouldParent(this, true))
			{
				return triggerParent;
			}
		}
		return null;
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x0600120D RID: 4621 RVA: 0x00061A2C File Offset: 0x0005FC2C
	// (set) Token: 0x0600120E RID: 4622 RVA: 0x00061A34 File Offset: 0x0005FC34
	public float Weight { get; protected set; }

	// Token: 0x0600120F RID: 4623 RVA: 0x00061A40 File Offset: 0x0005FC40
	public void ClientRPC(global::RpcTarget target, byte arg1, bool arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt8(arg1);
		netWrite.Bool(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001210 RID: 4624 RVA: 0x00061A9C File Offset: 0x0005FC9C
	public void ClientRPC(global::RpcTarget target, NetworkableId arg1, NetworkableId arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.EntityID(arg1);
		netWrite.EntityID(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001211 RID: 4625 RVA: 0x00061AF8 File Offset: 0x0005FCF8
	public void ClientRPC(global::RpcTarget target, string arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.String(arg1, false);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001212 RID: 4626 RVA: 0x00061B4C File Offset: 0x0005FD4C
	public void ClientRPC(global::RpcTarget target, ChickenCoopStatusUpdate arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ChickenCoopStatusUpdate>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001213 RID: 4627 RVA: 0x00061BA0 File Offset: 0x0005FDA0
	public void ClientRPC(global::RpcTarget target, int arg1, int arg2, float arg3, float arg4)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.Int32(arg2);
		netWrite.Float(arg3);
		netWrite.Float(arg4);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001214 RID: 4628 RVA: 0x00061C0C File Offset: 0x0005FE0C
	public void ClientRPC(global::RpcTarget target, int arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001215 RID: 4629 RVA: 0x00061C60 File Offset: 0x0005FE60
	public void ClientRPC(global::RpcTarget target, NetworkableId arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.EntityID(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001216 RID: 4630 RVA: 0x00061CB4 File Offset: 0x0005FEB4
	public void ClientRPC(global::RpcTarget target, Vector3 arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Vector3(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001217 RID: 4631 RVA: 0x00061D08 File Offset: 0x0005FF08
	public void ClientRPC(global::RpcTarget target, ProtoBuf.VendingMachine.SellOrderContainer arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ProtoBuf.VendingMachine.SellOrderContainer>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001218 RID: 4632 RVA: 0x00061D5C File Offset: 0x0005FF5C
	public void ClientRPC(global::RpcTarget target, VendingMachineLongTermStats arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<VendingMachineLongTermStats>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001219 RID: 4633 RVA: 0x00061DB0 File Offset: 0x0005FFB0
	public void ClientRPC(global::RpcTarget target, int arg1, VendingMachinePurchaseHistoryMessage arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.Proto<VendingMachinePurchaseHistoryMessage>(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600121A RID: 4634 RVA: 0x00061E0C File Offset: 0x0006000C
	public void ClientRPC(global::RpcTarget target, float arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Float(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600121B RID: 4635 RVA: 0x00061E60 File Offset: 0x00060060
	public void ClientRPC(global::RpcTarget target, bool arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Bool(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600121C RID: 4636 RVA: 0x00061EB4 File Offset: 0x000600B4
	public void ClientRPC(global::RpcTarget target, sbyte arg1, sbyte arg2, sbyte arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int8(arg1);
		netWrite.Int8(arg2);
		netWrite.Int8(arg3);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600121D RID: 4637 RVA: 0x00061F18 File Offset: 0x00060118
	public void ClientRPC(global::RpcTarget target, uint arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt32(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600121E RID: 4638 RVA: 0x00061F6C File Offset: 0x0006016C
	public void ClientRPC(global::RpcTarget target, uint arg1, string arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt32(arg1);
		netWrite.String(arg2, false);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600121F RID: 4639 RVA: 0x00061FC8 File Offset: 0x000601C8
	public void ClientRPC(global::RpcTarget target, ulong arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt64(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001220 RID: 4640 RVA: 0x0006201C File Offset: 0x0006021C
	public void ClientRPC(global::RpcTarget target, EntityIdList arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<EntityIdList>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001221 RID: 4641 RVA: 0x00062070 File Offset: 0x00060270
	public void ClientRPC(global::RpcTarget target, int arg1, int arg2, bool arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.Int32(arg2);
		netWrite.Bool(arg3);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001222 RID: 4642 RVA: 0x000620D4 File Offset: 0x000602D4
	public void ClientRPC(global::RpcTarget target, float arg1, string arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Float(arg1);
		netWrite.String(arg2, false);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001223 RID: 4643 RVA: 0x00062130 File Offset: 0x00060330
	public void ClientRPC(global::RpcTarget target, int arg1, ConversationResponseStatesList arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.Proto<ConversationResponseStatesList>(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001224 RID: 4644 RVA: 0x0006218C File Offset: 0x0006038C
	public void ClientRPC(global::RpcTarget target, int arg1, int arg2, bool arg3, ConversationResponseStatesList arg4)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.Int32(arg2);
		netWrite.Bool(arg3);
		netWrite.Proto<ConversationResponseStatesList>(arg4);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001225 RID: 4645 RVA: 0x000621F8 File Offset: 0x000603F8
	public void ClientRPC(global::RpcTarget target, bool arg1, Vector3 arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Bool(arg1);
		netWrite.Vector3(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001226 RID: 4646 RVA: 0x00062254 File Offset: 0x00060454
	public void ClientRPC(global::RpcTarget target, Vector3 arg1, float arg2, Vector3 arg3, float arg4, float arg5)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Vector3(arg1);
		netWrite.Float(arg2);
		netWrite.Vector3(arg3);
		netWrite.Float(arg4);
		netWrite.Float(arg5);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x000622C8 File Offset: 0x000604C8
	public void ClientRPC(global::RpcTarget target, int arg1, int arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.Int32(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x00062324 File Offset: 0x00060524
	public void ClientRPC(global::RpcTarget target, int arg1, NetworkableId arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.EntityID(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x00062380 File Offset: 0x00060580
	public void ClientRPC(global::RpcTarget target, WireReconnectMessage arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<WireReconnectMessage>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x000623D4 File Offset: 0x000605D4
	public void ClientRPC(global::RpcTarget target, float arg1, float arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Float(arg1);
		netWrite.Float(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x00062430 File Offset: 0x00060630
	public void ClientRPC(global::RpcTarget target, global::BasePlayer arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite write = this.ClientRPCStart(target.Function);
		write.Player(arg1);
		this.ClientRPCSend(write, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x00062484 File Offset: 0x00060684
	public void ClientRPC(global::RpcTarget target, bool arg1, ulong arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Bool(arg1);
		netWrite.UInt64(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x000624E0 File Offset: 0x000606E0
	public void ClientRPC(global::RpcTarget target, Vector3 arg1, Vector3 arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Vector3(arg1);
		netWrite.Vector3(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x0006253C File Offset: 0x0006073C
	public void ClientRPC(global::RpcTarget target, Vector3 arg1, string arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Vector3(arg1);
		netWrite.String(arg2, false);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x00062598 File Offset: 0x00060798
	public void ClientRPC(global::RpcTarget target, string arg1, int arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.String(arg1, false);
		netWrite.Int32(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x000625F4 File Offset: 0x000607F4
	public void ClientRPC(global::RpcTarget target, uint arg1, uint arg2, byte[] arg3, uint arg4, byte arg5)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt32(arg1);
		netWrite.UInt32(arg2);
		netWrite.Bytes(arg3);
		netWrite.UInt32(arg4);
		netWrite.UInt8(arg5);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x00062668 File Offset: 0x00060868
	public void ClientRPC(global::RpcTarget target, NetworkableId arg1, byte[] arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.EntityID(arg1);
		netWrite.Bytes(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x000626C4 File Offset: 0x000608C4
	public void ClientRPC(global::RpcTarget target, string arg1, CopyPasteEntityInfo arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.String(arg1, false);
		netWrite.Proto<CopyPasteEntityInfo>(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x00062720 File Offset: 0x00060920
	public void ClientRPC(global::RpcTarget target, ProtoBuf.AIDesign arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ProtoBuf.AIDesign>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x00062774 File Offset: 0x00060974
	public void ClientRPC(global::RpcTarget target, int arg1, int arg2, int arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.Int32(arg2);
		netWrite.Int32(arg3);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x000627D8 File Offset: 0x000609D8
	public void ClientRPC(global::RpcTarget target, NetworkableId arg1, uint arg2, uint arg3, int arg4, int arg5)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.EntityID(arg1);
		netWrite.UInt32(arg2);
		netWrite.UInt32(arg3);
		netWrite.Int32(arg4);
		netWrite.Int32(arg5);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x0006284C File Offset: 0x00060A4C
	public void ClientRPC(global::RpcTarget target, int arg1, byte[] arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.Bytes(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001237 RID: 4663 RVA: 0x000628A8 File Offset: 0x00060AA8
	public void ClientRPC(global::RpcTarget target, PhoneDirectory arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<PhoneDirectory>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001238 RID: 4664 RVA: 0x000628FC File Offset: 0x00060AFC
	public void ClientRPC(global::RpcTarget target, int arg1, uint arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.UInt32(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x00062958 File Offset: 0x00060B58
	public void ClientRPC(global::RpcTarget target, string arg1, string arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.String(arg1, false);
		netWrite.String(arg2, false);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x000629B4 File Offset: 0x00060BB4
	public void ClientRPC(global::RpcTarget target, ItemAmountList arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ItemAmountList>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600123B RID: 4667 RVA: 0x00062A08 File Offset: 0x00060C08
	public void ClientRPC(global::RpcTarget target, int arg1, string arg2, ulong arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.String(arg2, false);
		netWrite.UInt64(arg3);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600123C RID: 4668 RVA: 0x00062A6C File Offset: 0x00060C6C
	public void ClientRPC(global::RpcTarget target, int arg1, ulong arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.UInt64(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x00062AC8 File Offset: 0x00060CC8
	public void ClientRPC(global::RpcTarget target, int arg1, float arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.Float(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x00062B24 File Offset: 0x00060D24
	public void ClientRPC(global::RpcTarget target, int arg1, ItemId arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.ItemID(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x00062B80 File Offset: 0x00060D80
	public void ClientRPC(global::RpcTarget target, Vector3 arg1, float arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Vector3(arg1);
		netWrite.Float(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x00062BDC File Offset: 0x00060DDC
	public void ClientRPC(global::RpcTarget target, int arg1, int arg2, int arg3, float arg4)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int32(arg1);
		netWrite.Int32(arg2);
		netWrite.Int32(arg3);
		netWrite.Float(arg4);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x00062C48 File Offset: 0x00060E48
	public void ClientRPC(global::RpcTarget target, bool arg1, bool arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Bool(arg1);
		netWrite.Bool(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x00062CA4 File Offset: 0x00060EA4
	public void ClientRPC(global::RpcTarget target, ulong arg1, int arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt64(arg1);
		netWrite.Int32(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001243 RID: 4675 RVA: 0x00062D00 File Offset: 0x00060F00
	public void ClientRPC(global::RpcTarget target, uint arg1, byte[] arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt32(arg1);
		netWrite.Bytes(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001244 RID: 4676 RVA: 0x00062D5C File Offset: 0x00060F5C
	public void ClientRPC(global::RpcTarget target, GlobalEntityCollection arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<GlobalEntityCollection>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x00062DB0 File Offset: 0x00060FB0
	public void ClientRPC(global::RpcTarget target, ProtoBuf.GrowableEntity arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ProtoBuf.GrowableEntity>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x00062E04 File Offset: 0x00061004
	public void ClientRPC(global::RpcTarget target, uint arg1, Vector3 arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt32(arg1);
		netWrite.Vector3(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x00062E60 File Offset: 0x00061060
	public void ClientRPC(global::RpcTarget target, CardGame.RoundResults arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<CardGame.RoundResults>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001248 RID: 4680 RVA: 0x00062EB4 File Offset: 0x000610B4
	public void ClientRPC(global::RpcTarget target, CardGame.CardList arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<CardGame.CardList>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x00062F08 File Offset: 0x00061108
	public void ClientRPC(global::RpcTarget target, NetworkableId arg1, Vector3 arg2, Vector3 arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.EntityID(arg1);
		netWrite.Vector3(arg2);
		netWrite.Vector3(arg3);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600124A RID: 4682 RVA: 0x00062F6C File Offset: 0x0006116C
	public void ClientRPC(global::RpcTarget target, ProtoBuf.PlayerModifiers arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ProtoBuf.PlayerModifiers>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x00062FC0 File Offset: 0x000611C0
	public void ClientRPC(global::RpcTarget target, Vector3 arg1, NetworkableId arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Vector3(arg1);
		netWrite.EntityID(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x0006301C File Offset: 0x0006121C
	public void ClientRPC(global::RpcTarget target, uint arg1, byte[] arg2, string arg3, uint arg4, int arg5)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt32(arg1);
		netWrite.Bytes(arg2);
		netWrite.String(arg3, false);
		netWrite.UInt32(arg4);
		netWrite.Int32(arg5);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x00063090 File Offset: 0x00061290
	public void ClientRPC(global::RpcTarget target, PlayerTeam arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<PlayerTeam>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x000630E4 File Offset: 0x000612E4
	public void ClientRPC(global::RpcTarget target, string arg1, ulong arg2, ulong arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.String(arg1, false);
		netWrite.UInt64(arg2);
		netWrite.UInt64(arg3);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x00063148 File Offset: 0x00061348
	public void ClientRPC(global::RpcTarget target, MapNote arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<MapNote>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x0006319C File Offset: 0x0006139C
	public void ClientRPC(global::RpcTarget target, MapNoteList arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<MapNoteList>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001251 RID: 4689 RVA: 0x000631F0 File Offset: 0x000613F0
	public void ClientRPC(global::RpcTarget target, MissionAcceptStatesList arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<MissionAcceptStatesList>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001252 RID: 4690 RVA: 0x00063244 File Offset: 0x00061444
	public void ClientRPC(global::RpcTarget target, uint arg1, int arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt32(arg1);
		netWrite.Int32(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001253 RID: 4691 RVA: 0x000632A0 File Offset: 0x000614A0
	public void ClientRPC(global::RpcTarget target, ModelState arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ModelState>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001254 RID: 4692 RVA: 0x000632F4 File Offset: 0x000614F4
	public void ClientRPC(global::RpcTarget target, uint arg1, ulong arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt32(arg1);
		netWrite.UInt64(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001255 RID: 4693 RVA: 0x00063350 File Offset: 0x00061550
	public void ClientRPC(global::RpcTarget target, uint arg1, NetworkableId arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt32(arg1);
		netWrite.EntityID(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001256 RID: 4694 RVA: 0x000633AC File Offset: 0x000615AC
	public void ClientRPC(global::RpcTarget target, RespawnInformation arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<RespawnInformation>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001257 RID: 4695 RVA: 0x00063400 File Offset: 0x00061600
	public void ClientRPC(global::RpcTarget target, Vector3 arg1, int arg2, int arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Vector3(arg1);
		netWrite.Int32(arg2);
		netWrite.Int32(arg3);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001258 RID: 4696 RVA: 0x00063464 File Offset: 0x00061664
	public void ClientRPC(global::RpcTarget target, SpectateTeamInfo arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<SpectateTeamInfo>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001259 RID: 4697 RVA: 0x000634B8 File Offset: 0x000616B8
	public void ClientRPC(global::RpcTarget target, float arg1, float arg2, float arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Float(arg1);
		netWrite.Float(arg2);
		netWrite.Float(arg3);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600125A RID: 4698 RVA: 0x0006351C File Offset: 0x0006171C
	public void ClientRPC(global::RpcTarget target, NetworkableId arg1, string arg2, string arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.EntityID(arg1);
		netWrite.String(arg2, false);
		netWrite.String(arg3, false);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600125B RID: 4699 RVA: 0x00063580 File Offset: 0x00061780
	public void ClientRPC(global::RpcTarget target, UpdateItemContainer arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<UpdateItemContainer>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600125C RID: 4700 RVA: 0x000635D4 File Offset: 0x000617D4
	public void ClientRPC(global::RpcTarget target, PlayerUpdateLoot arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<PlayerUpdateLoot>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600125D RID: 4701 RVA: 0x00063628 File Offset: 0x00061828
	public void ClientRPC(global::RpcTarget target, ProtoBuf.PlayerMetabolism arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ProtoBuf.PlayerMetabolism>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600125E RID: 4702 RVA: 0x0006367C File Offset: 0x0006187C
	public void ClientRPC(global::RpcTarget target, Vector3 arg1, bool arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Vector3(arg1);
		netWrite.Bool(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600125F RID: 4703 RVA: 0x000636D8 File Offset: 0x000618D8
	public void ClientRPC(global::RpcTarget target, float arg1, float arg2, byte arg3, float arg4, byte arg5, float arg6)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Float(arg1);
		netWrite.Float(arg2);
		netWrite.UInt8(arg3);
		netWrite.Float(arg4);
		netWrite.UInt8(arg5);
		netWrite.Float(arg6);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001260 RID: 4704 RVA: 0x00063754 File Offset: 0x00061954
	public void ClientRPC(global::RpcTarget target, float arg1, float arg2, byte arg3, float arg4, float arg5, float arg6)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Float(arg1);
		netWrite.Float(arg2);
		netWrite.UInt8(arg3);
		netWrite.Float(arg4);
		netWrite.Float(arg5);
		netWrite.Float(arg6);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001261 RID: 4705 RVA: 0x000637D0 File Offset: 0x000619D0
	public void ClientRPC(global::RpcTarget target, float arg1, float arg2, byte arg3, float arg4, float arg5)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Float(arg1);
		netWrite.Float(arg2);
		netWrite.UInt8(arg3);
		netWrite.Float(arg4);
		netWrite.Float(arg5);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001262 RID: 4706 RVA: 0x00063844 File Offset: 0x00061A44
	public void ClientRPC(global::RpcTarget target, ushort arg1, byte arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt16(arg1);
		netWrite.UInt8(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001263 RID: 4707 RVA: 0x000638A0 File Offset: 0x00061AA0
	public void ClientRPC(global::RpcTarget target, short arg1, int arg2, int arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int16(arg1);
		netWrite.Int32(arg2);
		netWrite.Int32(arg3);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001264 RID: 4708 RVA: 0x00063904 File Offset: 0x00061B04
	public void ClientRPC(global::RpcTarget target, short arg1, short arg2)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int16(arg1);
		netWrite.Int16(arg2);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001265 RID: 4709 RVA: 0x00063960 File Offset: 0x00061B60
	public void ClientRPC(global::RpcTarget target, float arg1, float arg2, byte arg3, byte arg4, byte arg5)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Float(arg1);
		netWrite.Float(arg2);
		netWrite.UInt8(arg3);
		netWrite.UInt8(arg4);
		netWrite.UInt8(arg5);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x000639D4 File Offset: 0x00061BD4
	public void ClientRPC(global::RpcTarget target, float arg1, byte arg2, float arg3, byte arg4)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Float(arg1);
		netWrite.UInt8(arg2);
		netWrite.Float(arg3);
		netWrite.UInt8(arg4);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x00063A40 File Offset: 0x00061C40
	public void ClientRPC(global::RpcTarget target, float arg1, byte arg2, float arg3, float arg4)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Float(arg1);
		netWrite.UInt8(arg2);
		netWrite.Float(arg3);
		netWrite.Float(arg4);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001268 RID: 4712 RVA: 0x00063AAC File Offset: 0x00061CAC
	public void ClientRPC(global::RpcTarget target, float arg1, byte arg2, int arg3, float arg4)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Float(arg1);
		netWrite.UInt8(arg2);
		netWrite.Int32(arg3);
		netWrite.Float(arg4);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x00063B18 File Offset: 0x00061D18
	public void ClientRPC(global::RpcTarget target, sbyte arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int8(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600126A RID: 4714 RVA: 0x00063B6C File Offset: 0x00061D6C
	public void ClientRPC(global::RpcTarget target, UpdateItem arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<UpdateItem>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600126B RID: 4715 RVA: 0x00063BC0 File Offset: 0x00061DC0
	public void ClientRPC(global::RpcTarget target, IndustrialConveyorTransfer arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<IndustrialConveyorTransfer>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600126C RID: 4716 RVA: 0x00063C14 File Offset: 0x00061E14
	public void ClientRPC(global::RpcTarget target, ProtoBuf.IndustrialConveyor.ItemFilterList arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ProtoBuf.IndustrialConveyor.ItemFilterList>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600126D RID: 4717 RVA: 0x00063C68 File Offset: 0x00061E68
	public void ClientRPC(global::RpcTarget target, ClanActionResult arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ClanActionResult>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x00063CBC File Offset: 0x00061EBC
	public void ClientRPC(global::RpcTarget target, ClanLog arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ClanLog>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x00063D10 File Offset: 0x00061F10
	public void ClientRPC(global::RpcTarget target, ClanInvitations arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ClanInvitations>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001270 RID: 4720 RVA: 0x00063D64 File Offset: 0x00061F64
	public void ClientRPC(global::RpcTarget target, long arg1, string arg2, int arg3, Color32 arg4)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int64(arg1);
		netWrite.String(arg2, false);
		netWrite.Int32(arg3);
		netWrite.Color32(arg4);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x00063DD0 File Offset: 0x00061FD0
	public void ClientRPC(global::RpcTarget target, long arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Int64(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001272 RID: 4722 RVA: 0x00063E24 File Offset: 0x00062024
	public void ClientRPC(global::RpcTarget target, string arg1, int arg2, bool arg3)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.String(arg1, false);
		netWrite.Int32(arg2);
		netWrite.Bool(arg3);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x00063E88 File Offset: 0x00062088
	public void ClientRPC(global::RpcTarget target, ProtoBuf.Tree arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ProtoBuf.Tree>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x00063EDC File Offset: 0x000620DC
	public void ClientRPC(global::RpcTarget target, TreeList arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<TreeList>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001275 RID: 4725 RVA: 0x00063F30 File Offset: 0x00062130
	public void ClientRPC(global::RpcTarget target, ProtoBuf.RelationshipManager.PlayerRelationships arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ProtoBuf.RelationshipManager.PlayerRelationships>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x00063F84 File Offset: 0x00062184
	public void ClientRPC(global::RpcTarget target, byte arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.UInt8(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x00063FD8 File Offset: 0x000621D8
	public void ClientRPC(global::RpcTarget target, ProtoBuf.Ragdoll arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<ProtoBuf.Ragdoll>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x0006402C File Offset: 0x0006222C
	public void ClientRPC(global::RpcTarget target, CustomVitals arg1)
	{
		if (!Network.Net.sv.IsConnected())
		{
			return;
		}
		if (this.net == null)
		{
			return;
		}
		this.GetRpcTargetNetworkGroup(ref target);
		NetWrite netWrite = this.ClientRPCStart(target.Function);
		netWrite.Proto<CustomVitals>(arg1);
		this.ClientRPCSend(netWrite, target.Connections);
		this.FreeRPCTarget(target);
	}

	// Token: 0x04000483 RID: 1155
	[Header("BaseEntity")]
	public Bounds bounds;

	// Token: 0x04000484 RID: 1156
	public global::GameObjectRef impactEffect;

	// Token: 0x04000485 RID: 1157
	public bool enableSaving = true;

	// Token: 0x04000486 RID: 1158
	public bool syncPosition;

	// Token: 0x04000487 RID: 1159
	public global::Model model;

	// Token: 0x04000488 RID: 1160
	public global::BaseEntity.Flags flags;

	// Token: 0x04000489 RID: 1161
	[NonSerialized]
	public uint parentBone;

	// Token: 0x0400048A RID: 1162
	[NonSerialized]
	public ulong skinID;

	// Token: 0x0400048B RID: 1163
	private List<global::EntityComponentBase> _components;

	// Token: 0x0400048C RID: 1164
	[HideInInspector]
	public bool HasBrain;

	// Token: 0x0400048D RID: 1165
	private float nextHeightCheckTime;

	// Token: 0x0400048E RID: 1166
	private bool cachedUnderground;

	// Token: 0x0400048F RID: 1167
	[NonSerialized]
	public string _name;

	// Token: 0x04000491 RID: 1169
	private static Queue<global::BaseEntity> globalBroadcastQueue = new Queue<global::BaseEntity>();

	// Token: 0x04000492 RID: 1170
	private static uint globalBroadcastProtocol = 0U;

	// Token: 0x04000493 RID: 1171
	private uint broadcastProtocol;

	// Token: 0x04000494 RID: 1172
	public List<global::EntityLink> links = new List<global::EntityLink>();

	// Token: 0x04000495 RID: 1173
	private bool linkedToNeighbours;

	// Token: 0x04000496 RID: 1174
	private TimeUntil _transferProtectionRemaining;

	// Token: 0x04000497 RID: 1175
	private Action _disableTransferProtectionAction;

	// Token: 0x04000498 RID: 1176
	private float cachedBuildingPrivilegeTime;

	// Token: 0x04000499 RID: 1177
	private global::BuildingPrivlidge cachedBuildingPrivilege;

	// Token: 0x0400049A RID: 1178
	public const string RpcClientDeprecationNotice = "Use ClientRPC( RpcTarget ) overloads";

	// Token: 0x0400049B RID: 1179
	[NonSerialized]
	public bool networkEntityScale;

	// Token: 0x0400049C RID: 1180
	public global::Spawnable _spawnable;

	// Token: 0x0400049D RID: 1181
	protected static global::ExactArrayPool<byte> _autosaveBufferPool = new global::ExactArrayPool<byte>();

	// Token: 0x0400049E RID: 1182
	protected byte[] _autosaveBuffer;

	// Token: 0x0400049F RID: 1183
	public static HashSet<global::BaseEntity> saveList = new HashSet<global::BaseEntity>();

	// Token: 0x040004A0 RID: 1184
	[NonSerialized]
	public global::BaseEntity creatorEntity;

	// Token: 0x040004A1 RID: 1185
	private bool couldSaveOriginally;

	// Token: 0x040004A2 RID: 1186
	public int ticksSinceStopped;

	// Token: 0x040004A4 RID: 1188
	public bool isCallingUpdateNetworkGroup;

	// Token: 0x040004A5 RID: 1189
	private int oldPosLSFrame = int.MinValue;

	// Token: 0x040004A6 RID: 1190
	private Vector3 oldPosLS = Vector3.negativeInfinity;

	// Token: 0x040004A7 RID: 1191
	private global::BaseEntity.Axis hasMovedLS;

	// Token: 0x040004A8 RID: 1192
	private global::EntityRef[] entitySlots = new global::EntityRef[8];

	// Token: 0x040004A9 RID: 1193
	private const float SYNC_VAR_QUEUE_UPDATE_INTERVAL = 0.0333f;

	// Token: 0x040004AA RID: 1194
	private const int SYNC_VAR_QUEUE_MAX_SIZE = 32;

	// Token: 0x040004AB RID: 1195
	private uint _serverSyncVarQueue;

	// Token: 0x040004AC RID: 1196
	private Action _sendPackedSyncVarQueueAction;

	// Token: 0x040004AD RID: 1197
	public List<global::TriggerBase> triggers;

	// Token: 0x040004AF RID: 1199
	protected bool isVisible = true;

	// Token: 0x040004B0 RID: 1200
	protected bool isAnimatorVisible = true;

	// Token: 0x040004B1 RID: 1201
	protected bool isShadowVisible = true;

	// Token: 0x040004B2 RID: 1202
	protected global::OccludeeSphere localOccludee = new global::OccludeeSphere(-1);

	// Token: 0x020000B3 RID: 179
	public class Menu : Attribute
	{
		// Token: 0x0600127B RID: 4731 RVA: 0x00064110 File Offset: 0x00062310
		public Menu()
		{
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x00064118 File Offset: 0x00062318
		public Menu(string menuTitleToken, string menuTitleEnglish)
		{
			this.TitleToken = menuTitleToken;
			this.TitleEnglish = menuTitleEnglish;
		}

		// Token: 0x040004B4 RID: 1204
		public string TitleToken;

		// Token: 0x040004B5 RID: 1205
		public string TitleEnglish;

		// Token: 0x040004B6 RID: 1206
		public string UseVariable;

		// Token: 0x040004B7 RID: 1207
		public int Order;

		// Token: 0x040004B8 RID: 1208
		public string ProxyFunction;

		// Token: 0x040004B9 RID: 1209
		public float Time;

		// Token: 0x040004BA RID: 1210
		public string OnStart;

		// Token: 0x040004BB RID: 1211
		public string OnProgress;

		// Token: 0x040004BC RID: 1212
		public string OnCancel;

		// Token: 0x040004BD RID: 1213
		public bool LongUseOnly;

		// Token: 0x040004BE RID: 1214
		public bool PrioritizeIfNotWhitelisted;

		// Token: 0x040004BF RID: 1215
		public bool PrioritizeIfUnlocked;

		// Token: 0x020000B4 RID: 180
		[Serializable]
		public struct Option
		{
			// Token: 0x040004C0 RID: 1216
			public Translate.Phrase name;

			// Token: 0x040004C1 RID: 1217
			public Translate.Phrase description;

			// Token: 0x040004C2 RID: 1218
			public Sprite icon;

			// Token: 0x040004C3 RID: 1219
			public int order;

			// Token: 0x040004C4 RID: 1220
			public bool usableWhileWounded;
		}

		// Token: 0x020000B5 RID: 181
		public class Description : Attribute
		{
			// Token: 0x0600127D RID: 4733 RVA: 0x00064130 File Offset: 0x00062330
			public Description(string t, string e)
			{
				this.token = t;
				this.english = e;
			}

			// Token: 0x040004C5 RID: 1221
			public string token;

			// Token: 0x040004C6 RID: 1222
			public string english;
		}

		// Token: 0x020000B6 RID: 182
		public class Icon : Attribute
		{
			// Token: 0x0600127E RID: 4734 RVA: 0x00064148 File Offset: 0x00062348
			public Icon(string i)
			{
				this.icon = i;
			}

			// Token: 0x040004C7 RID: 1223
			public string icon;
		}

		// Token: 0x020000B7 RID: 183
		public class ShowIf : Attribute
		{
			// Token: 0x0600127F RID: 4735 RVA: 0x00064158 File Offset: 0x00062358
			public ShowIf(string testFunc)
			{
				this.functionName = testFunc;
			}

			// Token: 0x040004C8 RID: 1224
			public string functionName;
		}

		// Token: 0x020000B8 RID: 184
		public class DisabledIf : Attribute
		{
			// Token: 0x06001280 RID: 4736 RVA: 0x00064168 File Offset: 0x00062368
			public DisabledIf(string testFunc)
			{
				this.functionName = testFunc;
			}

			// Token: 0x040004C9 RID: 1225
			public string functionName;
		}

		// Token: 0x020000B9 RID: 185
		public class Priority : Attribute
		{
			// Token: 0x06001281 RID: 4737 RVA: 0x00064178 File Offset: 0x00062378
			public Priority(string priorityFunc)
			{
				this.functionName = priorityFunc;
			}

			// Token: 0x040004CA RID: 1226
			public string functionName;
		}

		// Token: 0x020000BA RID: 186
		public class UsableWhileWounded : Attribute
		{
		}
	}

	// Token: 0x020000BB RID: 187
	[Serializable]
	public struct MovementModify
	{
		// Token: 0x040004CB RID: 1227
		public float drag;
	}

	// Token: 0x020000BC RID: 188
	[Flags]
	public enum Axis : byte
	{
		// Token: 0x040004CD RID: 1229
		None = 0,
		// Token: 0x040004CE RID: 1230
		X = 1,
		// Token: 0x040004CF RID: 1231
		Y = 2,
		// Token: 0x040004D0 RID: 1232
		Z = 4,
		// Token: 0x040004D1 RID: 1233
		XY = 3,
		// Token: 0x040004D2 RID: 1234
		XZ = 5,
		// Token: 0x040004D3 RID: 1235
		YZ = 6,
		// Token: 0x040004D4 RID: 1236
		XYZ = 7
	}

	// Token: 0x020000BD RID: 189
	public enum GiveItemReason
	{
		// Token: 0x040004D6 RID: 1238
		Generic,
		// Token: 0x040004D7 RID: 1239
		ResourceHarvested,
		// Token: 0x040004D8 RID: 1240
		PickedUp,
		// Token: 0x040004D9 RID: 1241
		Crafted
	}

	// Token: 0x020000BE RID: 190
	[Flags]
	public enum Flags
	{
		// Token: 0x040004DB RID: 1243
		Placeholder = 1,
		// Token: 0x040004DC RID: 1244
		On = 2,
		// Token: 0x040004DD RID: 1245
		OnFire = 4,
		// Token: 0x040004DE RID: 1246
		Open = 8,
		// Token: 0x040004DF RID: 1247
		Locked = 16,
		// Token: 0x040004E0 RID: 1248
		Debugging = 32,
		// Token: 0x040004E1 RID: 1249
		Disabled = 64,
		// Token: 0x040004E2 RID: 1250
		Reserved1 = 128,
		// Token: 0x040004E3 RID: 1251
		Reserved2 = 256,
		// Token: 0x040004E4 RID: 1252
		Reserved3 = 512,
		// Token: 0x040004E5 RID: 1253
		Reserved4 = 1024,
		// Token: 0x040004E6 RID: 1254
		Reserved5 = 2048,
		// Token: 0x040004E7 RID: 1255
		Broken = 4096,
		// Token: 0x040004E8 RID: 1256
		Busy = 8192,
		// Token: 0x040004E9 RID: 1257
		Reserved6 = 16384,
		// Token: 0x040004EA RID: 1258
		Reserved7 = 32768,
		// Token: 0x040004EB RID: 1259
		Reserved8 = 65536,
		// Token: 0x040004EC RID: 1260
		Reserved9 = 131072,
		// Token: 0x040004ED RID: 1261
		Reserved10 = 262144,
		// Token: 0x040004EE RID: 1262
		Reserved11 = 524288,
		// Token: 0x040004EF RID: 1263
		InUse = 1048576,
		// Token: 0x040004F0 RID: 1264
		Reserved12 = 2097152,
		// Token: 0x040004F1 RID: 1265
		Reserved13 = 4194304,
		// Token: 0x040004F2 RID: 1266
		Unused23 = 8388608,
		// Token: 0x040004F3 RID: 1267
		Protected = 16777216,
		// Token: 0x040004F4 RID: 1268
		Transferring = 33554432,
		// Token: 0x040004F5 RID: 1269
		Reserved14 = 67108864,
		// Token: 0x040004F6 RID: 1270
		Reserved15 = 134217728,
		// Token: 0x040004F7 RID: 1271
		Reserved16 = 268435456,
		// Token: 0x040004F8 RID: 1272
		Reserved17 = 536870912,
		// Token: 0x040004F9 RID: 1273
		Reserved18 = 1073741824,
		// Token: 0x040004FA RID: 1274
		Reserved19 = -2147483648
	}

	// Token: 0x020000BF RID: 191
	private readonly struct QueuedFileRequest : IEquatable<global::BaseEntity.QueuedFileRequest>
	{
		// Token: 0x06001283 RID: 4739 RVA: 0x00064190 File Offset: 0x00062390
		public QueuedFileRequest(global::BaseEntity entity, global::FileStorage.Type type, uint part, uint crc, uint responseFunction, bool? respondIfNotFound)
		{
			this.Entity = entity;
			this.Type = type;
			this.Part = part;
			this.Crc = crc;
			this.ResponseFunction = responseFunction;
			this.RespondIfNotFound = respondIfNotFound;
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x000641C0 File Offset: 0x000623C0
		public bool Equals(global::BaseEntity.QueuedFileRequest other)
		{
			if (object.Equals(this.Entity, other.Entity) && this.Type == other.Type && this.Part == other.Part && this.Crc == other.Crc && this.ResponseFunction == other.ResponseFunction)
			{
				bool? respondIfNotFound = this.RespondIfNotFound;
				bool? respondIfNotFound2 = other.RespondIfNotFound;
				return respondIfNotFound.GetValueOrDefault() == respondIfNotFound2.GetValueOrDefault() & respondIfNotFound != null == (respondIfNotFound2 != null);
			}
			return false;
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x0006424C File Offset: 0x0006244C
		public override bool Equals(object obj)
		{
			if (obj is global::BaseEntity.QueuedFileRequest)
			{
				global::BaseEntity.QueuedFileRequest other = (global::BaseEntity.QueuedFileRequest)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00064274 File Offset: 0x00062474
		public override int GetHashCode()
		{
			return ((((((this.Entity != null) ? this.Entity.GetHashCode() : 0) * 397 ^ (int)this.Type) * 397 ^ (int)this.Part) * 397 ^ (int)this.Crc) * 397 ^ (int)this.ResponseFunction) * 397 ^ this.RespondIfNotFound.GetHashCode();
		}

		// Token: 0x040004FB RID: 1275
		public readonly global::BaseEntity Entity;

		// Token: 0x040004FC RID: 1276
		public readonly global::FileStorage.Type Type;

		// Token: 0x040004FD RID: 1277
		public readonly uint Part;

		// Token: 0x040004FE RID: 1278
		public readonly uint Crc;

		// Token: 0x040004FF RID: 1279
		public readonly uint ResponseFunction;

		// Token: 0x04000500 RID: 1280
		public readonly bool? RespondIfNotFound;
	}

	// Token: 0x020000C0 RID: 192
	private readonly struct PendingFileRequest : IEquatable<global::BaseEntity.PendingFileRequest>
	{
		// Token: 0x06001287 RID: 4743 RVA: 0x000642EC File Offset: 0x000624EC
		public PendingFileRequest(global::FileStorage.Type type, uint numId, uint crc, global::IServerFileReceiver receiver)
		{
			this.Type = type;
			this.NumId = numId;
			this.Crc = crc;
			this.Receiver = receiver;
			this.Time = UnityEngine.Time.realtimeSinceStartup;
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00064318 File Offset: 0x00062518
		public bool Equals(global::BaseEntity.PendingFileRequest other)
		{
			return this.Type == other.Type && this.NumId == other.NumId && this.Crc == other.Crc && object.Equals(this.Receiver, other.Receiver);
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x00064358 File Offset: 0x00062558
		public override bool Equals(object obj)
		{
			if (obj is global::BaseEntity.PendingFileRequest)
			{
				global::BaseEntity.PendingFileRequest other = (global::BaseEntity.PendingFileRequest)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00064380 File Offset: 0x00062580
		public override int GetHashCode()
		{
			return (int)(((this.Type * (global::FileStorage.Type)397 ^ (global::FileStorage.Type)this.NumId) * (global::FileStorage.Type)397 ^ (global::FileStorage.Type)this.Crc) * (global::FileStorage.Type)397 ^ (global::FileStorage.Type)((this.Receiver != null) ? this.Receiver.GetHashCode() : 0));
		}

		// Token: 0x04000501 RID: 1281
		public readonly global::FileStorage.Type Type;

		// Token: 0x04000502 RID: 1282
		public readonly uint NumId;

		// Token: 0x04000503 RID: 1283
		public readonly uint Crc;

		// Token: 0x04000504 RID: 1284
		public readonly global::IServerFileReceiver Receiver;

		// Token: 0x04000505 RID: 1285
		public readonly float Time;
	}

	// Token: 0x020000C1 RID: 193
	public static class Query
	{
		// Token: 0x04000506 RID: 1286
		public static global::BaseEntity.Query.EntityTree Server;

		// Token: 0x020000C2 RID: 194
		public enum DistanceCheckType
		{
			// Token: 0x04000508 RID: 1288
			None,
			// Token: 0x04000509 RID: 1289
			OnlyCenter,
			// Token: 0x0400050A RID: 1290
			Bounds
		}

		// Token: 0x020000C3 RID: 195
		public class EntityTree
		{
			// Token: 0x0600128B RID: 4747 RVA: 0x000643C0 File Offset: 0x000625C0
			public EntityTree(float worldSize)
			{
				this.Grid = new Grid<global::BaseEntity>(32, worldSize);
				this.PlayerGrid = new Grid<global::BasePlayer>(32, worldSize);
				this.BrainGrid = new Grid<global::BaseEntity>(32, worldSize);
			}

			// Token: 0x0600128C RID: 4748 RVA: 0x000643F4 File Offset: 0x000625F4
			public void Add(global::BaseEntity ent)
			{
				Vector3 position = ent.transform.position;
				this.Grid.Add(ent, position.x, position.z);
			}

			// Token: 0x0600128D RID: 4749 RVA: 0x00064428 File Offset: 0x00062628
			public void AddPlayer(global::BasePlayer player)
			{
				Vector3 position = player.transform.position;
				this.PlayerGrid.Add(player, position.x, position.z);
			}

			// Token: 0x0600128E RID: 4750 RVA: 0x0006445C File Offset: 0x0006265C
			public void AddBrain(global::BaseEntity entity)
			{
				Vector3 position = entity.transform.position;
				this.BrainGrid.Add(entity, position.x, position.z);
			}

			// Token: 0x0600128F RID: 4751 RVA: 0x00064490 File Offset: 0x00062690
			public void Remove(global::BaseEntity ent, bool isPlayer = false)
			{
				this.Grid.Remove(ent);
				if (isPlayer)
				{
					global::BasePlayer basePlayer = ent as global::BasePlayer;
					if (basePlayer != null)
					{
						this.PlayerGrid.Remove(basePlayer);
					}
				}
			}

			// Token: 0x06001290 RID: 4752 RVA: 0x000644CC File Offset: 0x000626CC
			public void RemovePlayer(global::BasePlayer player)
			{
				this.PlayerGrid.Remove(player);
			}

			// Token: 0x06001291 RID: 4753 RVA: 0x000644DC File Offset: 0x000626DC
			public void RemoveBrain(global::BaseEntity entity)
			{
				if (entity == null)
				{
					return;
				}
				this.BrainGrid.Remove(entity);
			}

			// Token: 0x06001292 RID: 4754 RVA: 0x000644F8 File Offset: 0x000626F8
			public void Move(global::BaseEntity ent)
			{
				Vector3 position = ent.transform.position;
				this.Grid.Move(ent, position.x, position.z);
				global::BasePlayer basePlayer = ent as global::BasePlayer;
				if (basePlayer != null)
				{
					this.MovePlayer(basePlayer);
				}
				if (ent.HasBrain)
				{
					this.MoveBrain(ent);
				}
			}

			// Token: 0x06001293 RID: 4755 RVA: 0x00064550 File Offset: 0x00062750
			public void MovePlayer(global::BasePlayer player)
			{
				Vector3 position = player.transform.position;
				this.PlayerGrid.Move(player, position.x, position.z);
			}

			// Token: 0x06001294 RID: 4756 RVA: 0x00064584 File Offset: 0x00062784
			public void MoveBrain(global::BaseEntity entity)
			{
				Vector3 position = entity.transform.position;
				this.BrainGrid.Move(entity, position.x, position.z);
			}

			// Token: 0x06001295 RID: 4757 RVA: 0x000645B8 File Offset: 0x000627B8
			public void GetInSphere<T>(Vector3 position, float distance, List<T> results, global::BaseEntity.Query.DistanceCheckType distanceCheckType = global::BaseEntity.Query.DistanceCheckType.OnlyCenter) where T : global::BaseEntity
			{
				using (TimeWarning.New("GetInSphereList", 0))
				{
					this.Grid.Query<T>(position.x, position.z, distance, results);
					if (distanceCheckType != global::BaseEntity.Query.DistanceCheckType.None)
					{
						global::BaseEntity.Query.EntityTree.NarrowPhaseReduce<T>(position, distance, results, distanceCheckType == global::BaseEntity.Query.DistanceCheckType.OnlyCenter);
					}
				}
			}

			// Token: 0x06001296 RID: 4758 RVA: 0x00064618 File Offset: 0x00062818
			public int GetInSphere(Vector3 position, float distance, global::BaseEntity[] results, Func<global::BaseEntity, bool> filter = null)
			{
				int broadCount = this.Grid.Query(position.x, position.z, distance, results, filter);
				return this.NarrowPhaseReduce<global::BaseEntity>(position, distance, results, broadCount);
			}

			// Token: 0x06001297 RID: 4759 RVA: 0x00064650 File Offset: 0x00062850
			public int GetInSphereFast(Vector3 position, float distance, global::BaseEntity[] results, Func<global::BaseEntity, bool> filter = null)
			{
				return this.Grid.Query(position.x, position.z, distance, results, filter);
			}

			// Token: 0x06001298 RID: 4760 RVA: 0x00064670 File Offset: 0x00062870
			public void GetPlayersInSphere(Vector3 position, float distance, List<global::BasePlayer> results, global::BaseEntity.Query.DistanceCheckType distanceCheckType = global::BaseEntity.Query.DistanceCheckType.OnlyCenter, bool includeHumanoidNpcs = false)
			{
				using (TimeWarning.New("GetPlayersInSphereList", 0))
				{
					this.PlayerGrid.Query(position.x, position.z, distance, results);
					if (!includeHumanoidNpcs)
					{
						for (int i = results.Count - 1; i >= 0; i--)
						{
							if (results[i].IsNpc)
							{
								results.RemoveAt(i);
							}
						}
					}
					if (distanceCheckType != global::BaseEntity.Query.DistanceCheckType.None)
					{
						global::BaseEntity.Query.EntityTree.NarrowPhaseReduce<global::BasePlayer>(position, distance, results, distanceCheckType == global::BaseEntity.Query.DistanceCheckType.OnlyCenter);
					}
				}
			}

			// Token: 0x06001299 RID: 4761 RVA: 0x000646FC File Offset: 0x000628FC
			public int GetPlayersInSphere(Vector3 position, float distance, global::BasePlayer[] results, Func<global::BasePlayer, bool> filter = null)
			{
				int broadCount = this.PlayerGrid.Query(position.x, position.z, distance, results, filter);
				return this.NarrowPhaseReduce<global::BasePlayer>(position, distance, results, broadCount);
			}

			// Token: 0x0600129A RID: 4762 RVA: 0x00064734 File Offset: 0x00062934
			public int GetPlayersInSphereFast(Vector3 position, float distance, global::BasePlayer[] results, Func<global::BasePlayer, bool> filter = null)
			{
				return this.PlayerGrid.Query(position.x, position.z, distance, results, filter);
			}

			// Token: 0x0600129B RID: 4763 RVA: 0x00064754 File Offset: 0x00062954
			public void GetBrainsInSphere<T>(Vector3 position, float distance, List<T> results, bool filterPastDistance = true) where T : global::BaseEntity
			{
				using (TimeWarning.New("GetBrainsInSphereList", 0))
				{
					this.BrainGrid.Query<T>(position.x, position.z, distance, results);
					if (filterPastDistance)
					{
						global::BaseEntity.Query.EntityTree.NarrowPhaseReduce<T>(position, distance, results, true);
					}
				}
			}

			// Token: 0x0600129C RID: 4764 RVA: 0x000647B0 File Offset: 0x000629B0
			public int GetBrainsInSphere(Vector3 position, float distance, global::BaseEntity[] results, Func<global::BaseEntity, bool> filter = null)
			{
				int broadCount = this.BrainGrid.Query(position.x, position.z, distance, results, filter);
				return this.NarrowPhaseReduce<global::BaseEntity>(position, distance, results, broadCount);
			}

			// Token: 0x0600129D RID: 4765 RVA: 0x000647E8 File Offset: 0x000629E8
			public int GetBrainsInSphereFast(Vector3 position, float distance, global::BaseEntity[] results, Func<global::BaseEntity, bool> filter = null)
			{
				return this.BrainGrid.Query(position.x, position.z, distance, results, filter);
			}

			// Token: 0x0600129E RID: 4766 RVA: 0x00064808 File Offset: 0x00062A08
			public void GetPlayersAndBrainsInSphere(Vector3 position, float distance, List<global::BaseEntity> results, global::BaseEntity.Query.DistanceCheckType distanceCheckType = global::BaseEntity.Query.DistanceCheckType.OnlyCenter)
			{
				using (TimeWarning.New("GetPlayersAndBrainsInSphereList", 0))
				{
					this.PlayerGrid.Query<global::BaseEntity>(position.x, position.z, distance, results);
					this.BrainGrid.Query(position.x, position.z, distance, results);
					if (distanceCheckType != global::BaseEntity.Query.DistanceCheckType.None)
					{
						global::BaseEntity.Query.EntityTree.NarrowPhaseReduce<global::BaseEntity>(position, distance, results, distanceCheckType == global::BaseEntity.Query.DistanceCheckType.OnlyCenter);
					}
				}
			}

			// Token: 0x0600129F RID: 4767 RVA: 0x00064880 File Offset: 0x00062A80
			private int NarrowPhaseReduce<T>(Vector3 position, float radius, T[] results, int broadCount) where T : global::BaseEntity
			{
				int result;
				using (TimeWarning.New("NarrowPhaseReduce", 0))
				{
					int num = broadCount;
					float num2 = radius * radius;
					for (int i = 0; i < num; i++)
					{
						if ((results[i].WorldSpaceBounds().ClosestPoint(position) - position).sqrMagnitude > num2)
						{
							results[i] = results[num - 1];
							num--;
							i--;
						}
					}
					result = num;
				}
				return result;
			}

			// Token: 0x060012A0 RID: 4768 RVA: 0x00064914 File Offset: 0x00062B14
			private static void NarrowPhaseReduce<T>(Vector3 position, float radius, List<T> results, bool onlyConsiderCenter = true) where T : global::BaseEntity
			{
				using (TimeWarning.New("NarrowPhaseReduceList", 0))
				{
					float num = radius * radius;
					for (int i = results.Count - 1; i >= 0; i--)
					{
						T t = results[i];
						if (((onlyConsiderCenter ? t.transform.position : t.WorldSpaceBounds().ClosestPoint(position)) - position).sqrMagnitude > num)
						{
							results.RemoveAt(i);
						}
					}
				}
			}

			// Token: 0x060012A1 RID: 4769 RVA: 0x000649AC File Offset: 0x00062BAC
			private static bool IsEntityInRadius<T>(Vector3 position, float radiusSq, T entity) where T : global::BaseEntity
			{
				bool result;
				using (TimeWarning.New("IsEntityInRadius", 0))
				{
					result = ((entity.WorldSpaceBounds().ClosestPoint(position) - position).sqrMagnitude < radiusSq);
				}
				return result;
			}

			// Token: 0x0400050B RID: 1291
			public Grid<global::BaseEntity> Grid;

			// Token: 0x0400050C RID: 1292
			public Grid<global::BasePlayer> PlayerGrid;

			// Token: 0x0400050D RID: 1293
			public Grid<global::BaseEntity> BrainGrid;
		}
	}

	// Token: 0x020000C4 RID: 196
	public class RPC_Shared : Attribute
	{
	}

	// Token: 0x020000C5 RID: 197
	public struct RPCMessage
	{
		// Token: 0x0400050E RID: 1294
		public Connection connection;

		// Token: 0x0400050F RID: 1295
		public global::BasePlayer player;

		// Token: 0x04000510 RID: 1296
		public NetRead read;
	}

	// Token: 0x020000C6 RID: 198
	public class RPC_Server : global::BaseEntity.RPC_Shared
	{
		// Token: 0x020000C7 RID: 199
		public abstract class Conditional : Attribute
		{
			// Token: 0x060012A4 RID: 4772 RVA: 0x00064A18 File Offset: 0x00062C18
			public virtual string GetArgs()
			{
				return null;
			}
		}

		// Token: 0x020000C8 RID: 200
		public class MaxDistance : global::BaseEntity.RPC_Server.Conditional
		{
			// Token: 0x170000AF RID: 175
			// (get) Token: 0x060012A6 RID: 4774 RVA: 0x00064A24 File Offset: 0x00062C24
			// (set) Token: 0x060012A7 RID: 4775 RVA: 0x00064A2C File Offset: 0x00062C2C
			public bool CheckParent { get; set; }

			// Token: 0x060012A8 RID: 4776 RVA: 0x00064A38 File Offset: 0x00062C38
			public MaxDistance(float maxDist)
			{
				this.maximumDistance = maxDist;
			}

			// Token: 0x060012A9 RID: 4777 RVA: 0x00064A48 File Offset: 0x00062C48
			public override string GetArgs()
			{
				return this.maximumDistance.ToString("0.00f") + (this.CheckParent ? ", true" : "");
			}

			// Token: 0x060012AA RID: 4778 RVA: 0x00064A74 File Offset: 0x00062C74
			public static bool Test(uint id, string debugName, global::BaseEntity ent, global::BasePlayer player, float maximumDistance, bool checkParent = false)
			{
				if (ent == null || player == null)
				{
					return false;
				}
				object obj = Interface.CallHook("OnEntityDistanceCheck", ent, player, id, debugName, maximumDistance, checkParent);
				if (obj is bool)
				{
					return (bool)obj;
				}
				bool flag = ent.Distance(player.eyes.position) <= maximumDistance;
				if (checkParent && !flag)
				{
					global::BaseEntity parentEntity = ent.GetParentEntity();
					flag = (parentEntity != null && parentEntity.Distance(player.eyes.position) <= maximumDistance);
				}
				return flag;
			}

			// Token: 0x04000511 RID: 1297
			private float maximumDistance;
		}

		// Token: 0x020000C9 RID: 201
		public class IsVisible : global::BaseEntity.RPC_Server.Conditional
		{
			// Token: 0x060012AB RID: 4779 RVA: 0x00064B14 File Offset: 0x00062D14
			public IsVisible(float maxDist)
			{
				this.maximumDistance = maxDist;
			}

			// Token: 0x060012AC RID: 4780 RVA: 0x00064B24 File Offset: 0x00062D24
			public override string GetArgs()
			{
				return this.maximumDistance.ToString("0.00f");
			}

			// Token: 0x060012AD RID: 4781 RVA: 0x00064B38 File Offset: 0x00062D38
			public static bool Test(uint id, string debugName, global::BaseEntity ent, global::BasePlayer player, float maximumDistance)
			{
				if (ent == null || player == null)
				{
					return false;
				}
				object obj = Interface.CallHook("OnEntityVisibilityCheck", ent, player, id, debugName, maximumDistance);
				if (obj is bool)
				{
					return (bool)obj;
				}
				return global::GamePhysics.LineOfSight(player.eyes.center, player.eyes.position, 1218519041, null) && (ent.IsVisible(player.eyes.HeadRay(), 1218519041, maximumDistance) || ent.IsVisible(player.eyes.position, maximumDistance));
			}

			// Token: 0x04000513 RID: 1299
			private float maximumDistance;
		}

		// Token: 0x020000CA RID: 202
		public class FromOwner : global::BaseEntity.RPC_Server.Conditional
		{
			// Token: 0x060012AE RID: 4782 RVA: 0x00064BD8 File Offset: 0x00062DD8
			public FromOwner(bool includeMounted = false)
			{
				this.includeMounted = includeMounted;
			}

			// Token: 0x060012AF RID: 4783 RVA: 0x00064BE8 File Offset: 0x00062DE8
			public override string GetArgs()
			{
				return this.includeMounted.ToString().ToLower();
			}

			// Token: 0x060012B0 RID: 4784 RVA: 0x00064BFC File Offset: 0x00062DFC
			public static bool Test(uint id, string debugName, global::BaseEntity ent, global::BasePlayer player, bool includeMounted)
			{
				if (ent == null || player == null)
				{
					return false;
				}
				if (ent.net == null || player.net == null)
				{
					return false;
				}
				object obj = Interface.CallHook("OnEntityFromOwnerCheck", ent, player, id, debugName, includeMounted);
				if (obj is bool)
				{
					return (bool)obj;
				}
				if (ent.net.ID == player.net.ID)
				{
					return true;
				}
				if (!(ent.parentEntity.uid != player.net.ID))
				{
					return true;
				}
				global::BaseEntity parentEntity = ent.GetParentEntity();
				if (parentEntity != null && parentEntity.parentEntity.uid == player.net.ID)
				{
					return true;
				}
				if (includeMounted)
				{
					global::BaseMountable baseMountable = ent as global::BaseMountable;
					if (baseMountable == null)
					{
						baseMountable = (ent.parentEntity.Get(true) as global::BaseMountable);
					}
					if (baseMountable != null)
					{
						global::BasePlayer mounted = baseMountable.GetMounted();
						NetworkableId? networkableId;
						if (mounted == null)
						{
							networkableId = null;
						}
						else
						{
							Networkable net = mounted.net;
							networkableId = ((net != null) ? new NetworkableId?(net.ID) : null);
						}
						NetworkableId? networkableId2 = networkableId;
						NetworkableId id2 = player.net.ID;
						if (networkableId2 != null && (networkableId2 == null || networkableId2.GetValueOrDefault() == id2))
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x04000514 RID: 1300
			private bool includeMounted;
		}

		// Token: 0x020000CB RID: 203
		public class IsActiveItem : global::BaseEntity.RPC_Server.Conditional
		{
			// Token: 0x060012B1 RID: 4785 RVA: 0x00064D6C File Offset: 0x00062F6C
			public static bool Test(uint id, string debugName, global::BaseEntity ent, global::BasePlayer player)
			{
				if (ent == null || player == null)
				{
					return false;
				}
				if (ent.net == null || player.net == null)
				{
					return false;
				}
				object obj = Interface.CallHook("OnEntityActiveCheck", ent, player, id, debugName);
				if (obj is bool)
				{
					return (bool)obj;
				}
				if (ent.net.ID == player.net.ID)
				{
					return true;
				}
				if (ent.parentEntity.uid != player.net.ID)
				{
					return false;
				}
				global::Item activeItem = player.GetActiveItem();
				return activeItem != null && !(activeItem.GetHeldEntity() != ent);
			}
		}

		// Token: 0x020000CC RID: 204
		public class InputValidation : global::BaseEntity.RPC_Server.Conditional
		{
			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x060012B3 RID: 4787 RVA: 0x00064E28 File Offset: 0x00063028
			public Type[] ValidTypes
			{
				get
				{
					return this.validTypes;
				}
			}

			// Token: 0x060012B4 RID: 4788 RVA: 0x00064E30 File Offset: 0x00063030
			public static bool Test(float f)
			{
				return !f.IsNaNOrInfinity();
			}

			// Token: 0x060012B5 RID: 4789 RVA: 0x00064E3C File Offset: 0x0006303C
			public static bool Test(Vector3 v)
			{
				return global::BaseEntity.RPC_Server.InputValidation.Test(v.x) && global::BaseEntity.RPC_Server.InputValidation.Test(v.y) && global::BaseEntity.RPC_Server.InputValidation.Test(v.z);
			}

			// Token: 0x060012B6 RID: 4790 RVA: 0x00064E68 File Offset: 0x00063068
			public static bool Test(Vector2 v)
			{
				return global::BaseEntity.RPC_Server.InputValidation.Test(v.x) && global::BaseEntity.RPC_Server.InputValidation.Test(v.y);
			}

			// Token: 0x060012B7 RID: 4791 RVA: 0x00064E84 File Offset: 0x00063084
			public static bool Test(Quaternion q)
			{
				return global::BaseEntity.RPC_Server.InputValidation.Test(q.x) && global::BaseEntity.RPC_Server.InputValidation.Test(q.y) && global::BaseEntity.RPC_Server.InputValidation.Test(q.z) && global::BaseEntity.RPC_Server.InputValidation.Test(q.w);
			}

			// Token: 0x060012B8 RID: 4792 RVA: 0x00064EBC File Offset: 0x000630BC
			public InputValidation(params Type[] types)
			{
				this.validTypes = types;
			}

			// Token: 0x04000515 RID: 1301
			private Type[] validTypes;
		}

		// Token: 0x020000CD RID: 205
		public class CallsPerSecond : global::BaseEntity.RPC_Server.Conditional
		{
			// Token: 0x060012B9 RID: 4793 RVA: 0x00064ECC File Offset: 0x000630CC
			public CallsPerSecond(ulong limit)
			{
				this.callsPerSecond = limit;
			}

			// Token: 0x060012BA RID: 4794 RVA: 0x00064EDC File Offset: 0x000630DC
			public override string GetArgs()
			{
				return this.callsPerSecond.ToString();
			}

			// Token: 0x060012BB RID: 4795 RVA: 0x00064EEC File Offset: 0x000630EC
			public static bool Test(uint id, string debugName, global::BaseEntity ent, global::BasePlayer player, ulong callsPerSecond)
			{
				return !(ent == null) && !(player == null) && player.rpcHistory.TryIncrement(id, callsPerSecond);
			}

			// Token: 0x04000516 RID: 1302
			private ulong callsPerSecond;
		}
	}

	// Token: 0x020000CE RID: 206
	public enum Signal
	{
		// Token: 0x04000518 RID: 1304
		Attack,
		// Token: 0x04000519 RID: 1305
		Alt_Attack,
		// Token: 0x0400051A RID: 1306
		DryFire,
		// Token: 0x0400051B RID: 1307
		Reload,
		// Token: 0x0400051C RID: 1308
		Deploy,
		// Token: 0x0400051D RID: 1309
		Flinch_Head,
		// Token: 0x0400051E RID: 1310
		Flinch_Chest,
		// Token: 0x0400051F RID: 1311
		Flinch_Stomach,
		// Token: 0x04000520 RID: 1312
		Flinch_RearHead,
		// Token: 0x04000521 RID: 1313
		Flinch_RearTorso,
		// Token: 0x04000522 RID: 1314
		Throw,
		// Token: 0x04000523 RID: 1315
		Relax,
		// Token: 0x04000524 RID: 1316
		Gesture,
		// Token: 0x04000525 RID: 1317
		PhysImpact,
		// Token: 0x04000526 RID: 1318
		Eat,
		// Token: 0x04000527 RID: 1319
		Startled,
		// Token: 0x04000528 RID: 1320
		Admire
	}

	// Token: 0x020000CF RID: 207
	public enum Slot
	{
		// Token: 0x0400052A RID: 1322
		Lock,
		// Token: 0x0400052B RID: 1323
		FireMod,
		// Token: 0x0400052C RID: 1324
		UpperModifier,
		// Token: 0x0400052D RID: 1325
		MiddleModifier,
		// Token: 0x0400052E RID: 1326
		LowerModifier,
		// Token: 0x0400052F RID: 1327
		CenterDecoration,
		// Token: 0x04000530 RID: 1328
		LowerCenterDecoration,
		// Token: 0x04000531 RID: 1329
		StorageMonitor,
		// Token: 0x04000532 RID: 1330
		Count
	}

	// Token: 0x020000D0 RID: 208
	[Flags]
	public enum TraitFlag
	{
		// Token: 0x04000534 RID: 1332
		None = 0,
		// Token: 0x04000535 RID: 1333
		Alive = 1,
		// Token: 0x04000536 RID: 1334
		Animal = 2,
		// Token: 0x04000537 RID: 1335
		Human = 4,
		// Token: 0x04000538 RID: 1336
		Interesting = 8,
		// Token: 0x04000539 RID: 1337
		Food = 16,
		// Token: 0x0400053A RID: 1338
		Meat = 32,
		// Token: 0x0400053B RID: 1339
		Water = 32
	}

	// Token: 0x020000D1 RID: 209
	public static class Util
	{
		// Token: 0x060012BC RID: 4796 RVA: 0x00064F10 File Offset: 0x00063110
		public static global::BaseEntity[] FindTargets(string strFilter, bool onlyPlayers)
		{
			return (from x in global::BaseNetworkable.serverEntities.Where(delegate(global::BaseNetworkable x)
			{
				if (x is global::BasePlayer)
				{
					global::BasePlayer basePlayer = x as global::BasePlayer;
					return string.IsNullOrEmpty(strFilter) || (strFilter == "!alive" && basePlayer.IsAlive()) || (strFilter == "!sleeping" && basePlayer.IsSleeping()) || strFilter[0] == '!' || basePlayer.displayName.Contains(strFilter, CompareOptions.IgnoreCase) || basePlayer.UserIDString.Contains(strFilter);
				}
				return !onlyPlayers && !string.IsNullOrEmpty(strFilter) && x.ShortPrefabName.Contains(strFilter);
			})
			select x as global::BaseEntity).ToArray<global::BaseEntity>();
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00064F70 File Offset: 0x00063170
		public static global::BaseEntity[] FindTargetsOwnedBy(ulong ownedBy, string strFilter)
		{
			bool hasFilter = !string.IsNullOrEmpty(strFilter);
			return (from x in global::BaseNetworkable.serverEntities.Where(delegate(global::BaseNetworkable x)
			{
				global::BaseEntity baseEntity = x as global::BaseEntity;
				if (baseEntity != null)
				{
					if (baseEntity.OwnerID != ownedBy)
					{
						return false;
					}
					if (!hasFilter || baseEntity.ShortPrefabName.Contains(strFilter))
					{
						return true;
					}
				}
				return false;
			})
			select x as global::BaseEntity).ToArray<global::BaseEntity>();
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00064FE4 File Offset: 0x000631E4
		public static global::BaseEntity[] FindTargetsAuthedTo(ulong authId, string strFilter)
		{
			bool hasFilter = !string.IsNullOrEmpty(strFilter);
			return (from x in global::BaseNetworkable.serverEntities.Where(delegate(global::BaseNetworkable x)
			{
				global::BuildingPrivlidge buildingPrivlidge = x as global::BuildingPrivlidge;
				if (buildingPrivlidge != null)
				{
					if (!buildingPrivlidge.IsAuthed(authId))
					{
						return false;
					}
					if (!hasFilter || x.ShortPrefabName.Contains(strFilter))
					{
						return true;
					}
				}
				else
				{
					global::SimplePrivilege simplePrivilege = x as global::SimplePrivilege;
					if (simplePrivilege != null)
					{
						if (!simplePrivilege.IsAuthed(authId))
						{
							return false;
						}
						if (!hasFilter || x.ShortPrefabName.Contains(strFilter))
						{
							return true;
						}
					}
					else
					{
						global::AutoTurret autoTurret = x as global::AutoTurret;
						if (autoTurret != null)
						{
							if (!autoTurret.IsAuthed(authId))
							{
								return false;
							}
							if (!hasFilter || x.ShortPrefabName.Contains(strFilter))
							{
								return true;
							}
						}
						else
						{
							global::CodeLock codeLock = x as global::CodeLock;
							if (codeLock != null)
							{
								if (!codeLock.whitelistPlayers.Contains(authId))
								{
									return false;
								}
								if (!hasFilter || x.ShortPrefabName.Contains(strFilter))
								{
									return true;
								}
							}
							else
							{
								global::KeyLock keyLock = x as global::KeyLock;
								if (keyLock != null)
								{
									if (keyLock.OwnerID != authId)
									{
										return false;
									}
									if (!hasFilter || x.ShortPrefabName.Contains(strFilter))
									{
										return true;
									}
								}
								else
								{
									global::ModularCar modularCar = x as global::ModularCar;
									if (modularCar != null)
									{
										if (!modularCar.IsLockable || !modularCar.CarLock.HasLockPermission(authId))
										{
											return false;
										}
										if (!hasFilter || x.ShortPrefabName.Contains(strFilter))
										{
											return true;
										}
									}
								}
							}
						}
					}
				}
				return false;
			})
			select x as global::BaseEntity).ToArray<global::BaseEntity>();
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x00065058 File Offset: 0x00063258
		public static T[] FindAll<T>() where T : global::BaseEntity
		{
			return global::BaseNetworkable.serverEntities.OfType<T>().ToArray<T>();
		}
	}
}
