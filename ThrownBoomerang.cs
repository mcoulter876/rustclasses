using System;
using Network;
using Rust.Demo;
using UnityEngine;

// Token: 0x020002DB RID: 731
public class ThrownBoomerang : global::BaseEntity
{
	// Token: 0x06002F38 RID: 12088 RVA: 0x0012D744 File Offset: 0x0012B944
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("ThrownBoomerang.OnRpcMessage", 0))
		{
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x06002F39 RID: 12089 RVA: 0x0012D784 File Offset: 0x0012B984
	private void DoBoomerangMove()
	{
		if (Reader.IsActive && Reader.Active.IsScrubbing)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		float d = 15f;
		if (!this.calculated)
		{
			this.returnTimer = 0f;
			this.startLocation = base.transform.position;
			this.endLocation = this.spawnLocation;
			this.endLocation += Vector3.up * 1.2f;
			Vector3 normalized = (this.endLocation - this.startLocation).normalized;
			Vector3 a = Vector3.Cross(Vector3.up, normalized);
			this.midLocation = (this.startLocation + this.endLocation) / 2f;
			this.midLocation += a * d;
			if (base.isServer)
			{
				this.projectile.ProjectileHandleMovement(false);
			}
			this.calculated = true;
		}
		global::BasePlayer basePlayer = null;
		if (base.isServer)
		{
			basePlayer = this.creatorPlayer;
		}
		if (basePlayer != null && Vector3.Distance(basePlayer.transform.position, this.spawnLocation) <= 6f && this.IsValidPlayer(basePlayer))
		{
			this.endLocation = basePlayer.transform.position;
			this.endLocation += Vector3.up * 1.5f;
			Vector3 normalized2 = (this.endLocation - this.startLocation).normalized;
			Vector3 a2 = Vector3.Cross(Vector3.up, normalized2);
			this.midLocation = (this.startLocation + this.endLocation) / 2f;
			this.midLocation += a2 * d;
		}
		float num = this.returnTimer / this.timeToReturnOnArc;
		Vector3 vector = global::FakePhysicsRope.GetRationalBezierPoint(this.startLocation, this.midLocation, this.endLocation, Mathf.Clamp01(num), 1f, 1f, 1f);
		if (num >= 1f)
		{
			this.gravityVelocity += Vector3.down * 9.81f * deltaTime;
			this.lastMoveDirection += this.gravityVelocity * deltaTime;
			vector = base.transform.position + this.lastMoveDirection;
		}
		else if (num > 0.95f)
		{
			vector += Vector3.down * 0.03f;
		}
		Vector3 vector2 = vector - base.transform.position;
		if (vector2 != Vector3.zero && base.isServer)
		{
			this.projectile.SetVelocity(vector2);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.LookRotation(vector2.normalized), deltaTime * 2f);
		}
		base.transform.position = Vector3.MoveTowards(base.transform.position, vector, deltaTime * this.lerpSpeed);
		if (num <= 1f)
		{
			this.lastMoveDirection = vector2;
		}
		this.returnTimer += deltaTime;
	}

	// Token: 0x06002F3A RID: 12090 RVA: 0x0012DACC File Offset: 0x0012BCCC
	private bool IsValidPlayer(global::BasePlayer ply)
	{
		return !(ply == null) && !ply.IsDead() && !ply.IsSleeping();
	}

	// Token: 0x06002F3B RID: 12091 RVA: 0x0012DAF0 File Offset: 0x0012BCF0
	public override float GetNetworkTime()
	{
		return Time.fixedTime;
	}

	// Token: 0x17000351 RID: 849
	// (get) Token: 0x06002F3C RID: 12092 RVA: 0x0012DAF8 File Offset: 0x0012BCF8
	protected override bool PositionTickFixedTime
	{
		get
		{
			return true;
		}
	}

	// Token: 0x06002F3D RID: 12093 RVA: 0x0012DAFC File Offset: 0x0012BCFC
	public override void ServerInit()
	{
		base.ServerInit();
		if (base.isClient)
		{
			return;
		}
		this.spawnLocation = base.transform.position;
		this.projectile = base.GetComponent<global::ThrownBoomerangServerProjectile>();
		if (this.projectile)
		{
			this.projectile.InitializeVelocity(base.transform.forward * this.projectile.speed);
			this.projectile.ProjectileHandleMovement(true);
			this.projectile.SetStartPosition(this.spawnLocation);
			base.InvokeRepeating(new Action(this.DoBoomerangMove), this.secondsUntilStartArc, 0f);
			global::BasePlayer basePlayer = this.creatorEntity as global::BasePlayer;
			if (basePlayer != null)
			{
				this.creatorPlayer = basePlayer;
				base.OwnerID = this.creatorPlayer.userID;
				this.creatorEntity = this.creatorPlayer;
				global::Item activeItem = this.creatorPlayer.GetActiveItem();
				if (activeItem != null)
				{
					global::Boomerang boomerang = activeItem.GetHeldEntity() as global::Boomerang;
					if (boomerang != null)
					{
						this.originEntityItem = boomerang;
					}
					this.ItemOwnership = activeItem.TakeOwnershipShare();
				}
				base.Invoke(new Action(this.LateRPC), 0.1f);
				base.InvokeRepeating(new Action(this.CheckReturnToHand), this.secondsUntilStartArc, 0f);
				return;
			}
		}
		else
		{
			this.KillThrownBoomerang();
		}
	}

	// Token: 0x06002F3E RID: 12094 RVA: 0x0012DC4C File Offset: 0x0012BE4C
	private void LateRPC()
	{
		global::Item activeItem = this.creatorPlayer.GetActiveItem();
		if (activeItem != null && activeItem.GetHeldEntity() is global::Boomerang)
		{
			base.ClientRPC(global::RpcTarget.Player("SetClientPlayer", this.creatorPlayer), activeItem.uid.Value);
		}
	}

	// Token: 0x06002F3F RID: 12095 RVA: 0x0012DC98 File Offset: 0x0012BE98
	public void CreateWorldModel(global::HitInfo info, Vector3 attackDir)
	{
		float num = Mathf.Max(this.projectile.scanRange, this.projectile.radius);
		num /= 2f;
		global::Item item = global::ItemManager.Create(this.boomerangItem, 1, 0UL, true);
		global::BaseEntity baseEntity;
		bool flag;
		if (info.HitEntity == null || !info.HitEntity.IsValid())
		{
			baseEntity = item.CreateWorldObject(info.HitPositionWorld + -attackDir * num * 0.3f, Quaternion.LookRotation(-attackDir), null, 0U);
			flag = (info.HitMaterial != global::Projectile.WaterMaterialID());
			if (!info.HitEntity.IsValid())
			{
				flag = false;
			}
		}
		else if (info.HitBone == 0U)
		{
			Vector3 hitPositionLocal = info.HitPositionLocal;
			baseEntity = item.CreateWorldObject(hitPositionLocal, Quaternion.LookRotation(info.HitEntity.transform.InverseTransformDirection(attackDir.normalized)), info.HitEntity, 0U);
			flag = false;
		}
		else
		{
			baseEntity = item.CreateWorldObject(info.HitPositionWorld, Quaternion.LookRotation(info.HitEntity.transform.InverseTransformDirection(attackDir.normalized)), null, 0U);
			flag = false;
		}
		if (flag)
		{
			global::DroppedItem droppedItem = baseEntity as global::DroppedItem;
			if (droppedItem != null)
			{
				droppedItem.StickIn();
			}
			else
			{
				baseEntity.GetComponent<Rigidbody>().isKinematic = true;
			}
		}
		else
		{
			baseEntity.GetComponent<Rigidbody>().AddTorque(attackDir.normalized * UnityEngine.Random.Range(5f, 10f), ForceMode.Impulse);
		}
		item.condition = this.Condition;
		item.SetItemOwnership(this.ItemOwnership);
		baseEntity.OwnerID = base.OwnerID;
		baseEntity.creatorEntity = this.creatorEntity;
	}

	// Token: 0x06002F40 RID: 12096 RVA: 0x0012DE40 File Offset: 0x0012C040
	public void OnHit()
	{
		if (this.originEntityItem != null)
		{
			global::Item item = this.originEntityItem.GetItem();
			if (item != null)
			{
				float num = item.maxCondition * 0.1f;
				this.Condition -= num;
				item.UseItem(1);
				item.SetParent(null);
			}
		}
	}

	// Token: 0x06002F41 RID: 12097 RVA: 0x0012DE94 File Offset: 0x0012C094
	private void KillThrownBoomerang()
	{
		base.CancelInvoke(new Action(this.CheckReturnToHand));
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06002F42 RID: 12098 RVA: 0x0012DEB0 File Offset: 0x0012C0B0
	public void CheckReturnToHand()
	{
		if (this.creatorPlayer == null)
		{
			return;
		}
		if (this.creatorPlayer.IsDead())
		{
			return;
		}
		if (this.creatorPlayer.IsSleeping())
		{
			return;
		}
		if (Vector3.Distance(this.creatorPlayer.transform.position, base.transform.position) <= 1.5f)
		{
			global::Item activeItem = this.creatorPlayer.GetActiveItem();
			if (activeItem != null)
			{
				global::Boomerang boomerang = activeItem.GetHeldEntity() as global::Boomerang;
				if (boomerang != null)
				{
					if (!boomerang.HasThrown)
					{
						return;
					}
					if (boomerang != this.originEntityItem)
					{
						return;
					}
					boomerang.SetHasThrown(false);
					this.KillThrownBoomerang();
				}
			}
		}
	}

	// Token: 0x04001ABF RID: 6847
	[Header("References")]
	public global::ItemDefinition boomerangItem;

	// Token: 0x04001AC0 RID: 6848
	[Header("Settings")]
	public float timeToReturnOnArc = 3f;

	// Token: 0x04001AC1 RID: 6849
	public float secondsUntilStartArc = 0.9f;

	// Token: 0x04001AC2 RID: 6850
	public float lerpSpeed = 20f;

	// Token: 0x04001AC3 RID: 6851
	private const float CATCH_DISTANCE = 1.5f;

	// Token: 0x04001AC4 RID: 6852
	private const float HOMING_TO_PLAYER_DISTANCE = 6f;

	// Token: 0x04001AC5 RID: 6853
	private Vector3 lastMoveDirection;

	// Token: 0x04001AC6 RID: 6854
	private Vector3 gravityVelocity = Vector3.zero;

	// Token: 0x04001AC7 RID: 6855
	private bool calculated;

	// Token: 0x04001AC8 RID: 6856
	private float returnTimer;

	// Token: 0x04001AC9 RID: 6857
	private float timeToReturn;

	// Token: 0x04001ACA RID: 6858
	private Vector3 startLocation;

	// Token: 0x04001ACB RID: 6859
	private Vector3 midLocation;

	// Token: 0x04001ACC RID: 6860
	private Vector3 endLocation;

	// Token: 0x04001ACD RID: 6861
	private Vector3 spawnLocation = Vector3.zero;

	// Token: 0x04001ACE RID: 6862
	private global::ThrownBoomerangServerProjectile projectile;

	// Token: 0x04001ACF RID: 6863
	private global::BasePlayer creatorPlayer;

	// Token: 0x04001AD0 RID: 6864
	private global::Boomerang originEntityItem;

	// Token: 0x04001AD1 RID: 6865
	[NonSerialized]
	public global::ItemOwnershipShare ItemOwnership;

	// Token: 0x04001AD2 RID: 6866
	[NonSerialized]
	public float Condition;
}
