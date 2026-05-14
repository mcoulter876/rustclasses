using System;
using ConVar;
using UnityEngine;

// Token: 0x020009D7 RID: 2519
public class TowingAttachment<TEntity> : global::TowingAttachment where TEntity : global::BaseEntity, global::ITowing
{
	// Token: 0x0600510B RID: 20747 RVA: 0x001D1E10 File Offset: 0x001D0010
	public TowingAttachment(TEntity entity)
	{
		this._entity = entity;
		this._towingConfig = global::PrefabAttribute.server.Find<global::TowConfig>(this._entity.prefabID);
	}

	// Token: 0x0600510C RID: 20748 RVA: 0x001D1E40 File Offset: 0x001D0040
	public void FixedUpdate()
	{
		global::BaseEntity baseEntity = this._otherEntity.Get(true);
		if (this._entity.IsTowing && (!baseEntity.IsValid() || baseEntity.IsDestroyed || this._towingJoint == null))
		{
			this.Detach();
		}
		if (this._entity.IsTowing)
		{
			this.MoveToNormalBreakForce();
		}
	}

	// Token: 0x0600510D RID: 20749 RVA: 0x001D1EA8 File Offset: 0x001D00A8
	public void AttachTo<TTowableEntity>(TTowableEntity other) where TTowableEntity : global::ITowing
	{
		if (this._entity.IsTowing)
		{
			this.Detach();
		}
		if (this._towingJoint != null)
		{
			UnityEngine.Object.Destroy(this._towingJoint);
		}
		Rigidbody towBody = other.TowBody;
		global::BaseEntity towEntity = other.TowEntity;
		global::TowConfig towConfig = global::PrefabAttribute.server.Find<global::TowConfig>(towEntity.prefabID);
		if (towConfig == null)
		{
			Debug.LogError("Attaching to towable without TowConfig", towEntity);
			return;
		}
		global::TowConfig.Configuration configuration = this._towingConfig.Combine(towConfig);
		this._towingJoint = this._entity.TowBody.gameObject.AddComponent<ConfigurableJoint>();
		this._towingJoint.connectedBody = towBody;
		Matrix4x4 worldToLocalMatrix = this._entity.TowBody.transform.worldToLocalMatrix;
		this._towingJoint.autoConfigureConnectedAnchor = false;
		this._towingJoint.anchor = worldToLocalMatrix.MultiplyPoint3x4(this._entity.TowAnchor.position);
		this._towingJoint.axis = worldToLocalMatrix.MultiplyVector(towBody.transform.right).normalized;
		this._towingJoint.secondaryAxis = worldToLocalMatrix.MultiplyVector(towBody.transform.up).normalized;
		this._towingJoint.swapBodies = false;
		Matrix4x4 worldToLocalMatrix2 = towBody.transform.worldToLocalMatrix;
		this._towingJoint.connectedAnchor = worldToLocalMatrix2.MultiplyPoint3x4(other.TowAnchor.position);
		this._towingJoint.xMotion = ConfigurableJointMotion.Limited;
		this._towingJoint.yMotion = ConfigurableJointMotion.Limited;
		this._towingJoint.zMotion = ConfigurableJointMotion.Limited;
		this._towingJoint.linearLimitSpring = new SoftJointLimitSpring
		{
			spring = 100000f,
			damper = 100f
		};
		this._towingJoint.linearLimit = new SoftJointLimit
		{
			limit = 0.2f
		};
		this._towingJoint.enableCollision = true;
		this._towingJoint.angularXMotion = ConfigurableJointMotion.Limited;
		this._towingJoint.angularYMotion = ConfigurableJointMotion.Limited;
		this._towingJoint.angularZMotion = ConfigurableJointMotion.Limited;
		this._towingJoint.lowAngularXLimit = new SoftJointLimit
		{
			limit = configuration.AngularLimitsX.x
		};
		this._towingJoint.highAngularXLimit = new SoftJointLimit
		{
			limit = configuration.AngularLimitsX.y
		};
		this._towingJoint.angularYLimit = new SoftJointLimit
		{
			limit = configuration.AngularLimitY
		};
		this._towingJoint.angularZLimit = new SoftJointLimit
		{
			limit = configuration.AngularLimitZ
		};
		this._towingJoint.targetRotation = Quaternion.identity;
		this._towingJoint.projectionMode = JointProjectionMode.PositionAndRotation;
		this._towingJoint.breakForce = 1E+20f;
		this._lastBreakingForce = this._towingJoint.breakForce;
		float num = Mathf.Min(this._entity.TowBody.isKinematic ? 10000f : this._entity.TowBody.mass, towBody.isKinematic ? 10000f : towBody.mass);
		this._idealBreakingForce = num * ConVar.Physics.towingmaxlinearaccelfromjoint;
		this._otherEntity.Set(towEntity);
		this._entity.SetFlag(global::BaseEntity.Flags.Reserved14, true, false, true);
		towEntity.SetFlag(global::BaseEntity.Flags.Reserved14, true, false, true);
		this._entity.OnTowAttach();
		other.OnTowAttach();
	}

	// Token: 0x0600510E RID: 20750 RVA: 0x001D2258 File Offset: 0x001D0458
	public void Detach()
	{
		if (this._towingJoint != null)
		{
			UnityEngine.Object.Destroy(this._towingJoint);
		}
		this._entity.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
		global::BaseEntity baseEntity = this._otherEntity.Get(true);
		bool flag = baseEntity == null;
		if (!flag)
		{
			baseEntity.SetFlag(global::BaseEntity.Flags.Reserved14, false, false, true);
		}
		this._otherEntity = default(global::EntityRef<global::BaseEntity>);
		this._entity.OnTowDetach();
		if (!flag)
		{
			global::ITowing towing = baseEntity as global::ITowing;
			if (towing != null)
			{
				towing.OnTowDetach();
			}
		}
	}

	// Token: 0x0600510F RID: 20751 RVA: 0x001D22EC File Offset: 0x001D04EC
	private void MoveToNormalBreakForce()
	{
		if (Mathf.Approximately(this._lastBreakingForce, this._idealBreakingForce))
		{
			if (!this._towingJoint.swapBodies)
			{
				this._towingJoint.swapBodies = true;
			}
			return;
		}
		float num = Mathf.Lerp(this._towingJoint.breakForce, this._idealBreakingForce, UnityEngine.Time.fixedDeltaTime * 10f);
		this._towingJoint.breakForce = num;
		this._lastBreakingForce = num;
	}

	// Token: 0x04003F21 RID: 16161
	private readonly TEntity _entity;

	// Token: 0x04003F22 RID: 16162
	private readonly global::TowConfig _towingConfig;

	// Token: 0x04003F23 RID: 16163
	private ConfigurableJoint _towingJoint;

	// Token: 0x04003F24 RID: 16164
	private global::EntityRef<global::BaseEntity> _otherEntity;

	// Token: 0x04003F25 RID: 16165
	private float _lastBreakingForce;

	// Token: 0x04003F26 RID: 16166
	private float _idealBreakingForce;
}
