using System;
using ConVar;
using Facepunch.Rust;
using Network;
using Oxide.Core;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x020002DC RID: 732
public class ThrownWeapon : global::AttackEntity
{
	// Token: 0x06002F44 RID: 12100 RVA: 0x0012DF94 File Offset: 0x0012C194
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ThrownWeapon.OnRpcMessage", 0))
		{
			if (rpc == 1513023343U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoDrop ");
				}
				using (TimeWarning.New("DoDrop", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(1513023343U, "DoDrop", this, player))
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
							this.DoDrop(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in DoDrop", true);
					}
				}
				return true;
			}
			if (rpc == 1974840882U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - DoThrow ");
				}
				using (TimeWarning.New("DoThrow", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.IsActiveItem.Test(1974840882U, "DoThrow", this, player))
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
							this.DoThrow(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in DoThrow", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002F45 RID: 12101 RVA: 0x0012E2A4 File Offset: 0x0012C4A4
	public override Vector3 GetInheritedVelocity(global::BasePlayer player, Vector3 direction)
	{
		return player.GetInheritedThrowVelocity(direction);
	}

	// Token: 0x06002F46 RID: 12102 RVA: 0x0012E2B0 File Offset: 0x0012C4B0
	public void ServerThrow(Vector3 targetPosition)
	{
		if (base.isClient)
		{
			return;
		}
		if (!base.HasItemAmount() || base.HasAttackCooldown())
		{
			return;
		}
		global::BasePlayer ownerPlayer = base.GetOwnerPlayer();
		if (ownerPlayer == null)
		{
			return;
		}
		if (!this.canThrowUnderwater && ownerPlayer.IsHeadUnderwater())
		{
			return;
		}
		if (!this.canThrowFromHelicopter && ownerPlayer.IsInAHelicopter())
		{
			return;
		}
		Vector3 position = ownerPlayer.eyes.position;
		Vector3 a = ownerPlayer.eyes.BodyForward();
		float d = 1f;
		base.SignalBroadcast(global::BaseEntity.Signal.Throw, string.Empty, null);
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.prefabToThrow.resourcePath, position, Quaternion.LookRotation((this.overrideAngle == Vector3.zero) ? (-a) : this.overrideAngle), true);
		if (baseEntity == null)
		{
			return;
		}
		baseEntity.SetCreatorEntity(ownerPlayer);
		Vector3 vector = a + Quaternion.AngleAxis(10f, Vector3.right) * Vector3.up;
		float num = global::ThrownWeapon.GetThrowVelocity(position, targetPosition, vector);
		if (float.IsNaN(num))
		{
			vector = a + Quaternion.AngleAxis(20f, Vector3.right) * Vector3.up;
			num = global::ThrownWeapon.GetThrowVelocity(position, targetPosition, vector);
			if (float.IsNaN(num))
			{
				num = 5f;
			}
		}
		baseEntity.SetVelocity(vector * num * d);
		if (this.tumbleVelocity > 0f)
		{
			baseEntity.SetAngularVelocity(new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f)) * this.tumbleVelocity);
		}
		baseEntity.Spawn();
		base.StartAttackCooldown(this.repeatDelay);
		base.UseItemAmount(1, true);
		if (baseEntity as global::TimedExplosive != null)
		{
			Facepunch.Rust.Analytics.Azure.OnExplosiveLaunched(ownerPlayer, baseEntity, null);
		}
	}

	// Token: 0x06002F47 RID: 12103 RVA: 0x0012E494 File Offset: 0x0012C694
	public static float GetThrowVelocity(Vector3 throwPos, Vector3 targetPos, Vector3 aimDir)
	{
		Vector3 vector = targetPos - throwPos;
		float magnitude = new Vector2(vector.x, vector.z).magnitude;
		float y = vector.y;
		float magnitude2 = new Vector2(aimDir.x, aimDir.z).magnitude;
		float y2 = aimDir.y;
		float y3 = UnityEngine.Physics.gravity.y;
		return Mathf.Sqrt(0.5f * y3 * magnitude * magnitude / (magnitude2 * (magnitude2 * y - y2 * magnitude)));
	}

	// Token: 0x06002F48 RID: 12104 RVA: 0x0012E518 File Offset: 0x0012C718
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void DoThrow(global::BaseEntity.RPCMessage msg)
	{
		if (!base.HasItemAmount() || base.HasAttackCooldown())
		{
			return;
		}
		Vector3 eyePos = msg.read.Vector3();
		Vector3 normalized = msg.read.Vector3().normalized;
		float throwScale = Mathf.Clamp01(msg.read.Float());
		if (!this.DoValidationChecks(ref eyePos, normalized, msg.player, throwScale))
		{
			return;
		}
		global::BaseEntity obj;
		this.DoThrowImpl(eyePos, normalized, msg.player, out obj, throwScale, default(Vector3), null);
		Interface.CallHook("OnExplosiveThrown", msg.player, obj, this);
		base.UseItemAmount(1, false);
	}

	// Token: 0x06002F49 RID: 12105 RVA: 0x0012E5B4 File Offset: 0x0012C7B4
	public bool DoValidationChecks(ref Vector3 eyePos, Vector3 eyeDir, global::BasePlayer owningPlayer, float throwScale)
	{
		if (eyeDir.IsNaNOrInfinity())
		{
			return false;
		}
		if (throwScale.IsNaNOrInfinity())
		{
			return false;
		}
		if (owningPlayer.isMounted || owningPlayer.HasParent())
		{
			eyePos = owningPlayer.eyes.position;
		}
		else if (!base.ValidateEyePos(owningPlayer, eyePos, true))
		{
			return false;
		}
		return (this.canThrowUnderwater || !owningPlayer.IsHeadUnderwater()) && (this.canThrowFromHelicopter || !owningPlayer.IsInAHelicopter());
	}

	// Token: 0x06002F4A RID: 12106 RVA: 0x0012E630 File Offset: 0x0012C830
	public void DoThrowImpl(Vector3 eyePos, Vector3 eyeDir, global::BasePlayer owningPlayer, out global::BaseEntity thrownEntity, float throwScale = 1f, Vector3 throwVelocityOverride = default(Vector3), global::Item ownerItemOverride = null)
	{
		thrownEntity = null;
		global::BaseEntity baseEntity;
		thrownEntity = (baseEntity = global::GameManager.server.CreateEntity(this.prefabToThrow.resourcePath, eyePos, Quaternion.LookRotation((this.overrideAngle == Vector3.zero) ? (-eyeDir) : this.overrideAngle), true));
		global::BaseEntity baseEntity2 = baseEntity;
		if (baseEntity2 == null)
		{
			return;
		}
		global::Item item = ownerItemOverride ?? base.GetOwnerItem();
		if (item != null && item.instanceData != null && item.HasFlag(global::Item.Flag.IsOn))
		{
			baseEntity2.gameObject.SendMessage("SetFrequency", item.instanceData.dataInt, SendMessageOptions.DontRequireReceiver);
		}
		baseEntity2.SetCreatorEntity(owningPlayer);
		baseEntity2.skinID = this.skinID;
		if (throwVelocityOverride != Vector3.zero)
		{
			baseEntity2.SetVelocity(throwVelocityOverride);
		}
		else
		{
			baseEntity2.SetVelocity(this.GetInheritedVelocity(owningPlayer, eyeDir) + eyeDir * this.maxThrowVelocity * throwScale + owningPlayer.estimatedVelocity * 0.5f);
		}
		if (this.tumbleVelocity > 0f)
		{
			baseEntity2.SetAngularVelocity(new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f)) * this.tumbleVelocity);
		}
		baseEntity2.Spawn();
		global::TimedExplosive timedExplosive = baseEntity2 as global::TimedExplosive;
		if (timedExplosive != null)
		{
			global::ItemOwnershipShare itemOwnership = item.TakeOwnershipShare();
			timedExplosive.ItemOwnership = itemOwnership;
			timedExplosive.SetCreator(owningPlayer);
		}
		this.SetUpThrownWeapon(baseEntity2, item);
		base.StartAttackCooldown(this.repeatDelay);
	}

	// Token: 0x06002F4B RID: 12107 RVA: 0x0012E7C4 File Offset: 0x0012C9C4
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.IsActiveItem]
	private void DoDrop(global::BaseEntity.RPCMessage msg)
	{
		if (!base.HasItemAmount() || base.HasAttackCooldown())
		{
			return;
		}
		if (!this.canThrowUnderwater && msg.player.IsHeadUnderwater())
		{
			return;
		}
		if (!this.canThrowFromHelicopter && msg.player.IsInAHelicopter())
		{
			return;
		}
		Vector3 vector = msg.read.Vector3();
		Vector3 normalized = msg.read.Vector3().normalized;
		if (msg.player.isMounted || msg.player.HasParent())
		{
			vector = msg.player.eyes.position;
		}
		else if (!base.ValidateEyePos(msg.player, vector, true))
		{
			return;
		}
		global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.prefabToThrow.resourcePath, vector, Quaternion.LookRotation(Vector3.up), true);
		if (baseEntity == null)
		{
			return;
		}
		RaycastHit hit;
		if (this.canStick && UnityEngine.Physics.SphereCast(new Ray(vector, normalized), 0.05f, out hit, 1.5f, 1237003025))
		{
			Vector3 point = hit.point;
			Vector3 normal = hit.normal;
			global::BaseEntity baseEntity2 = hit.GetEntity();
			Collider collider = hit.collider;
			if (baseEntity2 && baseEntity2 is global::StabilityEntity && baseEntity is global::TimedExplosive)
			{
				baseEntity2 = baseEntity2.ToServer<global::BaseEntity>();
				global::TimedExplosive timedExplosive = baseEntity as global::TimedExplosive;
				timedExplosive.onlyDamageParent = true;
				timedExplosive.DoStick(point, normal, baseEntity2, collider);
				Facepunch.Rust.Analytics.Azure.OnExplosiveLaunched(msg.player, timedExplosive, null);
			}
			else
			{
				baseEntity.SetVelocity(normalized);
			}
		}
		else
		{
			baseEntity.SetVelocity(normalized);
		}
		baseEntity.creatorEntity = msg.player;
		baseEntity.skinID = this.skinID;
		baseEntity.Spawn();
		this.SetUpThrownWeapon(baseEntity, base.GetOwnerItem());
		base.StartAttackCooldown(this.repeatDelay);
		Interface.CallHook("OnExplosiveDropped", msg.player, baseEntity, this);
		base.UseItemAmount(1, true);
	}

	// Token: 0x06002F4C RID: 12108 RVA: 0x0012E99C File Offset: 0x0012CB9C
	protected virtual void SetUpThrownWeapon(global::BaseEntity ent, global::Item ownerItem)
	{
	}

	// Token: 0x04001AD3 RID: 6867
	[Header("Throw Weapon")]
	public global::GameObjectRef prefabToThrow;

	// Token: 0x04001AD4 RID: 6868
	public float maxThrowVelocity = 10f;

	// Token: 0x04001AD5 RID: 6869
	public float tumbleVelocity;

	// Token: 0x04001AD6 RID: 6870
	public Vector3 overrideAngle = Vector3.zero;

	// Token: 0x04001AD7 RID: 6871
	public bool canStick = true;

	// Token: 0x04001AD8 RID: 6872
	public bool canThrowUnderwater = true;

	// Token: 0x04001AD9 RID: 6873
	public bool canThrowFromHelicopter = true;
}
