using System;
using UnityEngine;

// Token: 0x020003E3 RID: 995
public class JunkPileWater : global::JunkPile, global::IBudgetedFloatingEntity, global::IDestroyableOnPlayerBoatCollision
{
	// Token: 0x06003672 RID: 13938 RVA: 0x0015828C File Offset: 0x0015648C
	public override void Spawn()
	{
		Vector3 position = base.transform.position;
		position.y = global::WaterLevel.GetWaterSurface(base.transform.position, false, false, null);
		base.transform.position = position;
		base.Spawn();
		this.baseRotation = Quaternion.Euler(0f, base.transform.rotation.eulerAngles.y, 0f);
		if (Physics.CheckSphere(base.transform.position, this.VehicleCheckRadius, 134217728))
		{
			base.Kill(global::BaseNetworkable.DestroyMode.None);
		}
	}

	// Token: 0x06003673 RID: 13939 RVA: 0x00158324 File Offset: 0x00156524
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRandomized(new Action(this.EnqueueNearPlayersCheck), 0f, 0.75f, 0.25f);
	}

	// Token: 0x06003674 RID: 13940 RVA: 0x00158350 File Offset: 0x00156550
	public void EnqueueNearPlayersCheck()
	{
		global::JunkPileWater.junkpileWaterWorkQueue.Add(this);
	}

	// Token: 0x06003675 RID: 13941 RVA: 0x00158360 File Offset: 0x00156560
	public void UpdateMovementFixedTick()
	{
		if (!this.isSinking)
		{
			global::JunkPileWater.SimpleBuoyancyUpdate(this.buoyancyPoints, base.transform, ref this.baseRotation, this.Body, ref this.first, this.debugDraw, 1f, this.buoyancyAmplitude);
		}
	}

	// Token: 0x06003676 RID: 13942 RVA: 0x001583A0 File Offset: 0x001565A0
	public static void SimpleBuoyancyUpdate(Transform[] buoyancyPoints, Transform forTransform, ref Quaternion baseRotation, Rigidbody body, ref bool first, bool debugDraw, float movementMultiplier = 1f, float buoyancyAmplitude = 1f)
	{
		if (buoyancyPoints != null && buoyancyPoints.Length >= 3)
		{
			Vector3 position = forTransform.position;
			Vector3 localPosition = buoyancyPoints[0].localPosition;
			Vector3 localPosition2 = buoyancyPoints[1].localPosition;
			Vector3 localPosition3 = buoyancyPoints[2].localPosition;
			Vector3 vector = localPosition + position;
			Vector3 vector2 = localPosition2 + position;
			Vector3 vector3 = localPosition3 + position;
			vector.y = global::WaterLevel.GetWaterSurface(vector, true, false, null);
			vector2.y = global::WaterLevel.GetWaterSurface(vector2, true, false, null);
			vector3.y = global::WaterLevel.GetWaterSurface(vector3, true, false, null);
			Vector3 vector4 = new Vector3(position.x, vector.y - localPosition.y, position.z);
			Vector3 rhs = vector2 - vector;
			Vector3 vector5 = Vector3.Cross(vector3 - vector, rhs);
			Vector3 eulerAngles = Quaternion.LookRotation(new Vector3(vector5.x, vector5.z, vector5.y)).eulerAngles;
			Quaternion lhs = Quaternion.Euler(-eulerAngles.x, 0f, -eulerAngles.y);
			if (first)
			{
				baseRotation = Quaternion.Euler(0f, forTransform.rotation.eulerAngles.y, 0f);
				first = false;
			}
			Vector3 position2 = Vector3.Lerp(forTransform.position, vector4, movementMultiplier);
			Quaternion quaternion = Quaternion.Lerp(forTransform.rotation, lhs * baseRotation, movementMultiplier);
			if (!Mathf.Approximately(buoyancyAmplitude, 1f))
			{
				float waterSurface = global::WaterLevel.GetWaterSurface(vector, false, false, null);
				position2 = Vector3.Lerp(vector4.WithY(waterSurface), vector4, buoyancyAmplitude);
				quaternion = Quaternion.Slerp(baseRotation, quaternion, buoyancyAmplitude);
			}
			if (!body)
			{
				forTransform.SetPositionAndRotation(position2, quaternion);
				return;
			}
			body.MovePosition(position2);
			body.MoveRotation(quaternion);
			return;
		}
		else
		{
			float waterSurface2 = global::WaterLevel.GetWaterSurface(forTransform.position, true, false, null);
			if (!body)
			{
				forTransform.position = new Vector3(forTransform.position.x, waterSurface2, forTransform.position.z);
				return;
			}
			body.MovePosition(new Vector3(body.position.x, waterSurface2, body.position.z));
			return;
		}
	}

	// Token: 0x06003677 RID: 13943 RVA: 0x001585CC File Offset: 0x001567CC
	public void UpdateNearbyPlayers()
	{
		if (this.nextPlayerCheck > 0f)
		{
			return;
		}
		this.nextPlayerCheck = UnityEngine.Random.Range(0.5f, 1f);
		this.hasPlayersNearby = global::BaseNetworkable.HasCloseConnections(base.transform.position, this.updateCullRange);
		base.ToggleNetworkPositionTick(this.hasPlayersNearby);
		if (this.updateMovementFixedTick == null)
		{
			this.updateMovementFixedTick = new Action(this.UpdateMovementFixedTick);
		}
		if (this.hasPlayersNearby)
		{
			if (!base.IsInvokingFixedTime(this.updateMovementFixedTick))
			{
				base.InvokeRepeatingFixedTime(this.updateMovementFixedTick);
				return;
			}
		}
		else
		{
			base.CancelInvokeFixedTime(this.updateMovementFixedTick);
		}
	}

	// Token: 0x170003D1 RID: 977
	// (get) Token: 0x06003678 RID: 13944 RVA: 0x00158678 File Offset: 0x00156878
	public global::BaseEntity Entity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x06003679 RID: 13945 RVA: 0x0015867C File Offset: 0x0015687C
	public bool ShouldBeDestroyedBy(global::PlayerBoat boat)
	{
		return this.ShouldJunkpileBeDestroyedBy(boat);
	}

	// Token: 0x0600367A RID: 13946 RVA: 0x00158688 File Offset: 0x00156888
	public virtual bool ShouldJunkpileBeDestroyedBy(global::PlayerBoat boat)
	{
		return !(boat == null) && global::JunkPileWater.DestroyableByPlayerBoats && boat.rigidBody.mass >= global::JunkPileWater.MinimumPlayerBoatMassToBeDestroyed && boat.rigidBody.velocity.magnitude >= global::JunkPileWater.MinimumPlayerBoatVelocityToBeDestroyed;
	}

	// Token: 0x040021FB RID: 8699
	public Transform[] buoyancyPoints;

	// Token: 0x040021FC RID: 8700
	public bool debugDraw;

	// Token: 0x040021FD RID: 8701
	public float updateCullRange = 16f;

	// Token: 0x040021FE RID: 8702
	public float VehicleCheckRadius = 5f;

	// Token: 0x040021FF RID: 8703
	public Rigidbody Body;

	// Token: 0x04002200 RID: 8704
	[Range(0f, 1f)]
	public float buoyancyAmplitude = 1f;

	// Token: 0x04002201 RID: 8705
	[ServerVar]
	public static bool DestroyableByPlayerBoats = true;

	// Token: 0x04002202 RID: 8706
	[ServerVar]
	public static float MinimumPlayerBoatMassToBeDestroyed = 2000f;

	// Token: 0x04002203 RID: 8707
	[ServerVar]
	public static float MinimumPlayerBoatVelocityToBeDestroyed = 5f;

	// Token: 0x04002204 RID: 8708
	private Action updateMovementFixedTick;

	// Token: 0x04002205 RID: 8709
	private Quaternion baseRotation = Quaternion.identity;

	// Token: 0x04002206 RID: 8710
	private bool first = true;

	// Token: 0x04002207 RID: 8711
	private bool hasPlayersNearby;

	// Token: 0x04002208 RID: 8712
	private TimeUntil nextPlayerCheck;

	// Token: 0x04002209 RID: 8713
	public static global::JunkPileWater.JunkpileWaterWorkQueue junkpileWaterWorkQueue = new global::JunkPileWater.JunkpileWaterWorkQueue();

	// Token: 0x0400220A RID: 8714
	[ServerVar]
	[Help("How many milliseconds to budget for processing junk pile updates per frame")]
	public static float framebudgetms = 0.05f;

	// Token: 0x020003E4 RID: 996
	public class JunkpileWaterWorkQueue : PersistentObjectWorkQueue<global::IBudgetedFloatingEntity>
	{
		// Token: 0x0600367D RID: 13949 RVA: 0x00158748 File Offset: 0x00156948
		protected override void RunJob(global::IBudgetedFloatingEntity entity)
		{
			if (this.ShouldAdd(entity))
			{
				entity.UpdateNearbyPlayers();
			}
		}

		// Token: 0x0600367E RID: 13950 RVA: 0x0015875C File Offset: 0x0015695C
		protected override bool ShouldAdd(global::IBudgetedFloatingEntity entity)
		{
			return base.ShouldAdd(entity) && entity.Entity.IsValid();
		}
	}
}
