using System;
using System.Collections.Generic;
using Facepunch;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x020007D4 RID: 2004
public class BaseRagdoll : global::BaseMountable
{
	// Token: 0x060046F7 RID: 18167 RVA: 0x001A2924 File Offset: 0x001A0B24
	public override bool DirectlyMountable()
	{
		return false;
	}

	// Token: 0x060046F8 RID: 18168 RVA: 0x001A2928 File Offset: 0x001A0B28
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.temporaryRagdoll = Pool.Get<TemporaryRagdoll>();
		if (this.parentPlayer.IsValid(base.isServer))
		{
			info.msg.temporaryRagdoll.parentID = this.parentPlayer.uid;
			info.msg.temporaryRagdoll.mountPose = (int)this.mountPose;
		}
	}

	// Token: 0x060046F9 RID: 18169 RVA: 0x001A2990 File Offset: 0x001A0B90
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.temporaryRagdoll != null)
		{
			this.Load(info.msg.temporaryRagdoll);
		}
	}

	// Token: 0x060046FA RID: 18170 RVA: 0x001A29B8 File Offset: 0x001A0BB8
	private void Load(TemporaryRagdoll tempRagdoll)
	{
	}

	// Token: 0x1700054D RID: 1357
	// (get) Token: 0x060046FB RID: 18171 RVA: 0x001A29BC File Offset: 0x001A0BBC
	protected override bool BypassClothingMountBlocks
	{
		get
		{
			return true;
		}
	}

	// Token: 0x060046FC RID: 18172 RVA: 0x001A29C0 File Offset: 0x001A0BC0
	public override void OnPlayerDismounted(global::BasePlayer player)
	{
		base.OnPlayerDismounted(player);
		player.SetPlayerFlag(global::BasePlayer.PlayerFlags.Ragdolling, false);
		player.eyes.rotation = Quaternion.Euler(player.eyes.rotation.eulerAngles.WithX(0f));
		if (this.dieOnImpact)
		{
			this.KillPlayerImpact(player, true);
		}
		if (!base.IsDestroyed)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x060046FD RID: 18173 RVA: 0x001A2A2C File Offset: 0x001A0C2C
	public override void ServerInit()
	{
		base.ServerInit();
		Rigidbody rigidbody = base.GetComponent<Rigidbody>();
		if (rigidbody == null)
		{
			rigidbody = base.gameObject.AddComponent<Rigidbody>();
			rigidbody.mass = 10f;
			rigidbody.drag = 0f;
			rigidbody.angularDrag = 0f;
		}
		rigidbody.useGravity = true;
		rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
		rigidbody.sleepThreshold = Mathf.Max(0.05f, Physics.sleepThreshold);
		this.lastMovingTime = Time.time;
	}

	// Token: 0x060046FE RID: 18174 RVA: 0x001A2AAC File Offset: 0x001A0CAC
	public override void OnPlayerMounted()
	{
		base.OnPlayerMounted();
		base.gameObject.SetIgnoreCollisions(this.GetMounted().gameObject, true);
		base.Invoke(new Action(this.StopRagdolling), 10f);
	}

	// Token: 0x060046FF RID: 18175 RVA: 0x001A2AE4 File Offset: 0x001A0CE4
	public override void VehicleFixedUpdate()
	{
		using (TimeWarning.New("BaseRagdoll.VehicleFixedUpdate", 0))
		{
			base.VehicleFixedUpdate();
			global::BasePlayer mounted = this.GetMounted();
			if (mounted == null)
			{
				base.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			else
			{
				this.AdjustForClipping();
				if (this.rigidBody.velocity.magnitude > 2f || this.rigidBody.angularVelocity.magnitude > 2f)
				{
					this.lastMovingTime = Time.time;
				}
				if (this.matchPlayerGravity)
				{
					Vector3 force = 2.5f * Physics.gravity - Physics.gravity;
					foreach (Rigidbody rigidbody in this.Ragdoll.rigidbodies)
					{
						rigidbody.AddForce(force, ForceMode.Acceleration);
					}
				}
				if (this.inTheAir && this.flailInAir)
				{
					foreach (Rigidbody rigidbody2 in this.flailBodies)
					{
						Vector3 a = new Vector3(UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-0.5f, 0.5f)) * (UnityEngine.Random.Range(5f, 10f) * this.spinDampening);
						rigidbody2.AddForce(a * 15f, ForceMode.Acceleration);
					}
					this.rigidBody.AddTorque(this.ragdollSpinDirection * this.spinDampening, ForceMode.Acceleration);
					this.spinDampening *= 0.98f;
				}
				if (this.largestNegYVelocityOnCollision < 0f)
				{
					if (mounted)
					{
						mounted.ApplyFallDamageFromVelocity(this.largestNegYVelocityOnCollision);
					}
					this.largestNegYVelocityOnCollision = 0f;
				}
				if (Time.time > this.lastMovingTime + 1.25f)
				{
					base.CancelInvoke(new Action(this.StopRagdolling));
					this.StopRagdolling();
				}
			}
		}
	}

	// Token: 0x06004700 RID: 18176 RVA: 0x001A2D48 File Offset: 0x001A0F48
	private void AdjustForClipping()
	{
		using (TimeWarning.New("AdjustForClipping", 0))
		{
			Vector3 position = this.lastTransformPos;
			this.lastTransformPos = base.transform.position;
			Vector3 start = this.lastEyePos;
			Vector3 position2 = this.GetMounted().eyes.position;
			this.lastEyePos = position2;
			Vector3 start2 = this.lastPelvisPoint;
			Vector3 position3 = this.Ragdoll.primaryBody.position;
			this.lastPelvisPoint = position3;
			global::BasePlayer basePlayer = this.parentPlayer.Get(true);
			bool flag = this.rigidBody.velocity.sqrMagnitude > 3f;
			bool flag2 = false;
			bool flag3 = false;
			List<RaycastHit> list = Pool.Get<List<RaycastHit>>();
			bool flag4 = flag && this.ClippedOnPath(start, position2, 0.3f, list, basePlayer);
			bool flag5 = this.ClippedOnPath(start, position2, 0f, list, basePlayer);
			flag2 |= (flag4 || flag5);
			flag3 = (flag3 || flag5);
			bool flag6 = flag && this.ClippedOnPath(start2, position3, 0.3f, list, basePlayer);
			bool flag7 = this.ClippedOnPath(start2, position3, 0f, list, basePlayer);
			flag2 |= (flag6 || flag7);
			flag3 = (flag3 || flag7);
			Pool.FreeUnmanaged<RaycastHit>(ref list);
			if (!flag2)
			{
				for (int i = 0; i < this.Ragdoll.rigidbodies.Count; i++)
				{
					Rigidbody rigidbody = this.Ragdoll.rigidbodies[i];
					this.lastRagdollRbPosRot[i] = new ValueTuple<Vector3, Quaternion>(rigidbody.position, rigidbody.rotation);
				}
			}
			else
			{
				if (flag3)
				{
					int num = this.clippedFrameCount + 1;
					this.clippedFrameCount = num;
					if (num >= 3)
					{
						basePlayer.Hurt(new global::HitInfo(this.initiator, basePlayer, Rust.DamageType.Blunt, 1000f));
						this.StopRagdolling();
						return;
					}
				}
				for (int j = 0; j < this.Ragdoll.rigidbodies.Count; j++)
				{
					Rigidbody rigidbody2 = this.Ragdoll.rigidbodies[j];
					if (!(rigidbody2 == null))
					{
						ValueTuple<Vector3, Quaternion> valueTuple = this.lastRagdollRbPosRot[j];
						Vector3 item = valueTuple.Item1;
						Quaternion item2 = valueTuple.Item2;
						rigidbody2.position = item;
						rigidbody2.rotation = item2;
						rigidbody2.velocity = Vector3.zero;
						rigidbody2.angularVelocity = Vector3.zero;
					}
				}
				base.transform.position = position;
				this.lastTransformPos = position;
				this.lastEyePos = start;
				this.lastPelvisPoint = start2;
			}
		}
	}

	// Token: 0x06004701 RID: 18177 RVA: 0x001A2FE4 File Offset: 0x001A11E4
	private bool ClippedOnPath(Vector3 start, Vector3 end, float radius, in List<RaycastHit> hits, global::BasePlayer ignorePlayer)
	{
		bool result = false;
		Vector3 vector = end - start;
		float magnitude = vector.magnitude;
		if (magnitude < Mathf.Epsilon)
		{
			return false;
		}
		vector /= magnitude;
		Ray ray = new Ray(start, vector);
		hits.Clear();
		global::GamePhysics.TraceAllUnordered(ray, radius, hits, magnitude, -910884607, QueryTriggerInteraction.Ignore, null);
		foreach (RaycastHit hit in hits)
		{
			global::BaseEntity entity = hit.GetEntity();
			if (!global::GamePhysics.CompareEntity(entity, this) && !global::GamePhysics.CompareEntity(entity, ignorePlayer))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	// Token: 0x06004702 RID: 18178 RVA: 0x001A3094 File Offset: 0x001A1294
	public void InitFromPlayer(global::BasePlayer bp, Vector3 velocityOverride = default(Vector3), bool matchPlayerGravity = true, bool flailInAir = false, bool dieOnImpact = false, global::BaseEntity initiator = null)
	{
		this.parentPlayer.Set(bp);
		this.lastEyePos = bp.eyes.position;
		if (bp.isMounted)
		{
			this.mountPose = bp.GetMounted().mountPose;
		}
		global::PlayerBonePosData.BonePosData bonePositionData = this.BonePosData.GetBonePositionData(bp.playerFlags, bp.modelState);
		if (bonePositionData != null)
		{
			this.model.skeleton.CopyFrom(bonePositionData.bonePositions, bonePositionData.boneRotations, true);
			this.model.skeleton.Bones[0].transform.localEulerAngles += bonePositionData.rootRotationOffset;
		}
		Quaternion rotation = Quaternion.Euler(bp.transform.eulerAngles.x, bp.eyes.bodyRotation.eulerAngles.y, bp.transform.eulerAngles.z);
		base.transform.SetPositionAndRotation(bp.transform.position, rotation);
		this.lastTransformPos = base.transform.position;
		this.Ragdoll.ServerInit();
		this.rigidBody.drag = 0f;
		this.rigidBody.angularDrag = 0f;
		this.inTheAir = true;
		Vector3 force = (velocityOverride != Vector3.zero) ? velocityOverride : (bp.isMounted ? bp.GetMountVelocity() : bp.estimatedVelocity);
		this.rigidBody.AddForce(force, ForceMode.Impulse);
		this.lastRagdollRbPosRot = new List<ValueTuple<Vector3, Quaternion>>(this.Ragdoll.rigidbodies.Count);
		foreach (Rigidbody rigidbody in this.Ragdoll.rigidbodies)
		{
			rigidbody.drag = 0f;
			rigidbody.angularDrag = 0f;
			rigidbody.AddForceAtPosition(force, rigidbody.transform.position, ForceMode.VelocityChange);
			rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
			this.lastRagdollRbPosRot.Add(new ValueTuple<Vector3, Quaternion>(rigidbody.position, rigidbody.rotation));
		}
		this.lastPelvisPoint = this.Ragdoll.primaryBody.position;
		this.flailInAir = flailInAir;
		if (flailInAir)
		{
			this.spinDampening = 1f;
			Vector3 zero = Vector3.zero;
			zero[UnityEngine.Random.Range(0, 3)] = 1f;
			this.ragdollSpinDirection = zero * 0.8f;
		}
		if (initiator)
		{
			base.gameObject.SetIgnoreCollisions(initiator.gameObject, true);
		}
		this.matchPlayerGravity = matchPlayerGravity;
		this.initiator = initiator;
		this.dieOnImpact = dieOnImpact;
	}

	// Token: 0x06004703 RID: 18179 RVA: 0x001A3348 File Offset: 0x001A1548
	public override bool GetDismountPosition(global::BasePlayer player, out Vector3 res, bool silent = false)
	{
		List<Collider> list = Pool.Get<List<Collider>>();
		base.GetComponentsInChildren<Collider>(list);
		foreach (Collider collider in list)
		{
			collider.enabled = false;
		}
		bool dismountPosition = base.GetDismountPosition(player, out res, silent);
		foreach (Collider collider2 in list)
		{
			collider2.enabled = true;
		}
		Pool.FreeUnmanaged<Collider>(ref list);
		return dismountPosition;
	}

	// Token: 0x06004704 RID: 18180 RVA: 0x001A33F0 File Offset: 0x001A15F0
	private void StopRagdolling()
	{
		global::BasePlayer mounted = this.GetMounted();
		if (mounted != null)
		{
			mounted.SetPlayerFlag(global::BasePlayer.PlayerFlags.Ragdolling, false);
		}
		this.DismountAllPlayers();
		if (!base.IsDestroyed)
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06004705 RID: 18181 RVA: 0x001A3430 File Offset: 0x001A1630
	public override bool AllowPlayerInstigatedDismount(global::BasePlayer player)
	{
		object obj = Interface.CallHook("CanRagdollDismount", this, player);
		return obj is bool && (bool)obj;
	}

	// Token: 0x06004706 RID: 18182 RVA: 0x001A345C File Offset: 0x001A165C
	protected void ProcessCollision(Collision collision, global::BaseEntity hitEntity, Rigidbody ourRigidbody)
	{
		if (base.isClient || collision == null || collision.gameObject == null || collision.gameObject == null)
		{
			return;
		}
		global::BasePlayer mounted = this.GetMounted();
		if (mounted == null)
		{
			return;
		}
		if (this.dieOnImpact)
		{
			this.KillPlayerImpact(mounted, true);
		}
		else
		{
			this.largestNegYVelocityOnCollision = Mathf.Min(this.largestNegYVelocityOnCollision, -collision.relativeVelocity.y);
		}
		if (!this.inTheAir)
		{
			return;
		}
		this.inTheAir = false;
		if (this.flailInAir)
		{
			this.rigidBody.drag = 1f;
			this.rigidBody.angularDrag = 1f;
			foreach (Rigidbody rigidbody in this.Ragdoll.rigidbodies)
			{
				rigidbody.drag = 1f;
				rigidbody.angularDrag = 1f;
			}
		}
	}

	// Token: 0x06004707 RID: 18183 RVA: 0x001A3564 File Offset: 0x001A1764
	private void KillPlayerImpact(global::BasePlayer mounted, bool doRadiusDamage)
	{
		global::Effect.server.Run(mounted.fallDamageEffect.resourcePath, base.transform.position, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		global::Effect.server.Run(this.fleshImpact.resourcePath, base.transform.position, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		if (doRadiusDamage)
		{
			global::DamageUtil.RadiusDamage(mounted, this.initiator, mounted.transform.position, 1f, 3.5f, this.impactDamage, 133120, true, false, false, false, null, false, true);
		}
		base.Invoke(delegate()
		{
			this.StopRagdolling();
			mounted.Hurt(new global::HitInfo(this.initiator, mounted, Rust.DamageType.Blunt, 1000f));
		}, 1f);
	}

	// Token: 0x06004708 RID: 18184 RVA: 0x001A362C File Offset: 0x001A182C
	public override void OnCollision(Collision collision, global::BaseEntity hitEntity)
	{
		if (base.isServer)
		{
			this.ProcessCollision(collision, hitEntity, this.rigidBody);
		}
	}

	// Token: 0x0400339F RID: 13215
	[SerializeField]
	[Header("Ragdolling")]
	private global::Ragdoll Ragdoll;

	// Token: 0x040033A0 RID: 13216
	[SerializeField]
	private global::PlayerBonePosData BonePosData;

	// Token: 0x040033A1 RID: 13217
	[SerializeField]
	private List<Rust.DamageTypeEntry> impactDamage;

	// Token: 0x040033A2 RID: 13218
	[SerializeField]
	private List<Rigidbody> flailBodies;

	// Token: 0x040033A3 RID: 13219
	private global::EntityRef<global::BasePlayer> parentPlayer;

	// Token: 0x040033A4 RID: 13220
	private global::BaseEntity initiator;

	// Token: 0x040033A5 RID: 13221
	private bool dieOnImpact;

	// Token: 0x040033A6 RID: 13222
	private float lastMovingTime;

	// Token: 0x040033A7 RID: 13223
	private float largestNegYVelocityOnCollision;

	// Token: 0x040033A8 RID: 13224
	private bool inTheAir;

	// Token: 0x040033A9 RID: 13225
	private bool flailInAir;

	// Token: 0x040033AA RID: 13226
	private float spinDampening;

	// Token: 0x040033AB RID: 13227
	private Vector3 ragdollSpinDirection;

	// Token: 0x040033AC RID: 13228
	private bool matchPlayerGravity;

	// Token: 0x040033AD RID: 13229
	private int clippedFrameCount;

	// Token: 0x040033AE RID: 13230
	private Vector3 lastTransformPos;

	// Token: 0x040033AF RID: 13231
	private Vector3 lastEyePos;

	// Token: 0x040033B0 RID: 13232
	private Vector3 lastPelvisPoint;

	// Token: 0x040033B1 RID: 13233
	private List<ValueTuple<Vector3, Quaternion>> lastRagdollRbPosRot;

	// Token: 0x040033B2 RID: 13234
	public global::GameObjectRef fleshImpact;

	// Token: 0x040033B3 RID: 13235
	[ClientVar]
	public static bool debug_vis;
}
