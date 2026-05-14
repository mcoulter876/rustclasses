using System;
using System.Runtime.CompilerServices;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x020003E7 RID: 999
public class DeliveryDrone : global::Drone
{
	// Token: 0x06003684 RID: 13956 RVA: 0x001587AC File Offset: 0x001569AC
	public void Setup(global::Marketplace marketplace, global::MarketTerminal terminal, global::VendingMachine vendingMachine)
	{
		this.sourceMarketplace.Set(marketplace);
		this.sourceTerminal.Set(terminal);
		this.targetVendingMachine.Set(vendingMachine);
		this._state = global::DeliveryDrone.State.Takeoff;
		this._sinceLastStateChange = 0f;
		this._pickUpTicks = 0;
	}

	// Token: 0x06003685 RID: 13957 RVA: 0x001587FC File Offset: 0x001569FC
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRandomized(new Action(this.Think), 0f, 0.5f, 0.25f);
		this.CreateMapMarker();
	}

	// Token: 0x06003686 RID: 13958 RVA: 0x0015882C File Offset: 0x00156A2C
	public void CreateMapMarker()
	{
		if (this._mapMarkerInstance != null)
		{
			this._mapMarkerInstance.Kill(global::BaseNetworkable.DestroyMode.None);
		}
		global::GameManager server = global::GameManager.server;
		global::GameObjectRef gameObjectRef = this.mapMarkerPrefab;
		global::BaseEntity baseEntity = server.CreateEntity((gameObjectRef != null) ? gameObjectRef.resourcePath : null, Vector3.zero, Quaternion.identity, true);
		baseEntity.OwnerID = base.OwnerID;
		baseEntity.Spawn();
		baseEntity.SetParent(this, false, false);
		this._mapMarkerInstance = baseEntity;
	}

	// Token: 0x06003687 RID: 13959 RVA: 0x001588A0 File Offset: 0x00156AA0
	public void Think()
	{
		global::DeliveryDrone.<>c__DisplayClass24_0 CS$<>8__locals1;
		CS$<>8__locals1.<>4__this = this;
		if (this._sinceLastStateChange > this.stateTimeout)
		{
			Debug.LogError("Delivery drone hasn't change state in too long, killing", this);
			this.ForceRemove();
			return;
		}
		global::MarketTerminal marketTerminal;
		if (!this.sourceMarketplace.TryGet(true, out CS$<>8__locals1.marketplace) || !this.sourceTerminal.TryGet(true, out marketTerminal))
		{
			Debug.LogError("Delivery drone's marketplace or terminal was destroyed, killing", this);
			this.ForceRemove();
			return;
		}
		global::VendingMachine vendingMachine;
		if (!this.targetVendingMachine.TryGet(true, out vendingMachine) && this._state <= global::DeliveryDrone.State.AscendBeforeReturn)
		{
			this.<Think>g__SetState|24_7(global::DeliveryDrone.State.ReturnToTerminal, ref CS$<>8__locals1);
		}
		CS$<>8__locals1.currentPosition = base.transform.position;
		float num = this.<Think>g__GetMinimumHeight|24_1(Vector3.zero, ref CS$<>8__locals1);
		if (this._goToY != null)
		{
			if (!this.<Think>g__IsAtGoToY|24_6(ref CS$<>8__locals1))
			{
				this.targetPosition = new Vector3?(CS$<>8__locals1.currentPosition.WithY(this._goToY.Value));
				return;
			}
			this._goToY = null;
			this._sinceLastObstacleBlock = 0f;
			this._minimumYLock = new float?(CS$<>8__locals1.currentPosition.y);
		}
		switch (this._state)
		{
		case global::DeliveryDrone.State.Takeoff:
			this.<Think>g__SetGoalPosition|24_3(CS$<>8__locals1.marketplace.droneLaunchPoint.position + Vector3.up * 15f, ref CS$<>8__locals1);
			if (this.<Think>g__IsAtGoalPosition|24_4(ref CS$<>8__locals1))
			{
				this.<Think>g__SetState|24_7(global::DeliveryDrone.State.FlyToVendingMachine, ref CS$<>8__locals1);
			}
			break;
		case global::DeliveryDrone.State.FlyToVendingMachine:
		{
			bool flag;
			float num2 = this.<Think>g__CalculatePreferredY|24_0(out flag, ref CS$<>8__locals1);
			if (flag && CS$<>8__locals1.currentPosition.y < num2)
			{
				this.<Think>g__SetGoToY|24_5(num2 + this.marginAbovePreferredHeight, ref CS$<>8__locals1);
				return;
			}
			Vector3 vector;
			Vector3 position;
			this.config.FindDescentPoints(vendingMachine, num2 + this.marginAbovePreferredHeight, out vector, out position);
			this.<Think>g__SetGoalPosition|24_3(position, ref CS$<>8__locals1);
			if (this.<Think>g__IsAtGoalPosition|24_4(ref CS$<>8__locals1))
			{
				this.<Think>g__SetState|24_7(global::DeliveryDrone.State.DescendToVendingMachine, ref CS$<>8__locals1);
			}
			break;
		}
		case global::DeliveryDrone.State.DescendToVendingMachine:
		{
			Vector3 vector;
			Vector3 position2;
			this.config.FindDescentPoints(vendingMachine, CS$<>8__locals1.currentPosition.y, out position2, out vector);
			this.<Think>g__SetGoalPosition|24_3(position2, ref CS$<>8__locals1);
			if (this.<Think>g__IsAtGoalPosition|24_4(ref CS$<>8__locals1))
			{
				this.<Think>g__SetState|24_7(global::DeliveryDrone.State.PickUpItems, ref CS$<>8__locals1);
			}
			break;
		}
		case global::DeliveryDrone.State.PickUpItems:
			this._pickUpTicks++;
			if (this._pickUpTicks >= this.pickUpDelayInTicks)
			{
				this.<Think>g__SetState|24_7(global::DeliveryDrone.State.AscendBeforeReturn, ref CS$<>8__locals1);
			}
			break;
		case global::DeliveryDrone.State.AscendBeforeReturn:
		{
			Vector3 vector;
			Vector3 position3;
			this.config.FindDescentPoints(vendingMachine, num + this.preferredCruiseHeight, out vector, out position3);
			this.<Think>g__SetGoalPosition|24_3(position3, ref CS$<>8__locals1);
			if (this.<Think>g__IsAtGoalPosition|24_4(ref CS$<>8__locals1))
			{
				this.<Think>g__SetState|24_7(global::DeliveryDrone.State.ReturnToTerminal, ref CS$<>8__locals1);
			}
			break;
		}
		case global::DeliveryDrone.State.ReturnToTerminal:
		{
			bool flag2;
			float num3 = this.<Think>g__CalculatePreferredY|24_0(out flag2, ref CS$<>8__locals1);
			if (flag2 && CS$<>8__locals1.currentPosition.y < num3)
			{
				this.<Think>g__SetGoToY|24_5(num3 + this.marginAbovePreferredHeight, ref CS$<>8__locals1);
				return;
			}
			Vector3 vector2 = this.<Think>g__LandingPosition|24_2(ref CS$<>8__locals1);
			if (Vector3Ex.Distance2D(CS$<>8__locals1.currentPosition, vector2) < 30f)
			{
				vector2.y = Mathf.Max(vector2.y, num3 + this.marginAbovePreferredHeight);
			}
			else
			{
				vector2.y = num3 + this.marginAbovePreferredHeight;
			}
			this.<Think>g__SetGoalPosition|24_3(vector2, ref CS$<>8__locals1);
			if (this.<Think>g__IsAtGoalPosition|24_4(ref CS$<>8__locals1))
			{
				this.<Think>g__SetState|24_7(global::DeliveryDrone.State.Landing, ref CS$<>8__locals1);
			}
			break;
		}
		case global::DeliveryDrone.State.Landing:
			this.<Think>g__SetGoalPosition|24_3(this.<Think>g__LandingPosition|24_2(ref CS$<>8__locals1), ref CS$<>8__locals1);
			if (this.<Think>g__IsAtGoalPosition|24_4(ref CS$<>8__locals1))
			{
				CS$<>8__locals1.marketplace.ReturnDrone(this);
				this.<Think>g__SetState|24_7(global::DeliveryDrone.State.Invalid, ref CS$<>8__locals1);
			}
			break;
		default:
			this.ForceRemove();
			break;
		}
		if (this._minimumYLock != null)
		{
			if (this._sinceLastObstacleBlock > this.obstacleHeightLockDuration)
			{
				this._minimumYLock = null;
				return;
			}
			if (this.targetPosition != null && this.targetPosition.Value.y < this._minimumYLock.Value)
			{
				this.targetPosition = new Vector3?(this.targetPosition.Value.WithY(this._minimumYLock.Value));
			}
		}
	}

	// Token: 0x06003688 RID: 13960 RVA: 0x00158CA4 File Offset: 0x00156EA4
	public void ForceRemove()
	{
		global::Marketplace marketplace;
		if (this.sourceMarketplace.TryGet(true, out marketplace))
		{
			marketplace.ReturnDrone(this);
			return;
		}
		base.Kill(global::BaseNetworkable.DestroyMode.None);
	}

	// Token: 0x06003689 RID: 13961 RVA: 0x00158CD0 File Offset: 0x00156ED0
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (info.forDisk)
		{
			info.msg.deliveryDrone = Pool.Get<ProtoBuf.DeliveryDrone>();
			info.msg.deliveryDrone.marketplaceId = this.sourceMarketplace.uid;
			info.msg.deliveryDrone.terminalId = this.sourceTerminal.uid;
			info.msg.deliveryDrone.vendingMachineId = this.targetVendingMachine.uid;
			info.msg.deliveryDrone.state = (int)this._state;
		}
	}

	// Token: 0x0600368A RID: 13962 RVA: 0x00158D64 File Offset: 0x00156F64
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.deliveryDrone != null)
		{
			this.sourceMarketplace = new global::EntityRef<global::Marketplace>(info.msg.deliveryDrone.marketplaceId);
			this.sourceTerminal = new global::EntityRef<global::MarketTerminal>(info.msg.deliveryDrone.terminalId);
			this.targetVendingMachine = new global::EntityRef<global::VendingMachine>(info.msg.deliveryDrone.vendingMachineId);
			this._state = (global::DeliveryDrone.State)info.msg.deliveryDrone.state;
		}
	}

	// Token: 0x0600368B RID: 13963 RVA: 0x00158DEC File Offset: 0x00156FEC
	public override bool CanControl(ulong playerID)
	{
		return false;
	}

	// Token: 0x0600368D RID: 13965 RVA: 0x00158E4C File Offset: 0x0015704C
	[CompilerGenerated]
	public float <Think>g__CalculatePreferredY|24_0(out bool isBlocked, ref global::DeliveryDrone.<>c__DisplayClass24_0 A_2)
	{
		Vector3 toDirection;
		float num;
		this.body.velocity.WithY(0f).ToDirectionAndMagnitude(out toDirection, out num);
		if (num >= 0.5f)
		{
			float num2 = num * 2f;
			float a = this.<Think>g__GetMinimumHeight|24_1(Vector3.zero, ref A_2);
			float b = this.<Think>g__GetMinimumHeight|24_1(new Vector3(0f, 0f, num2 / 2f), ref A_2);
			float b2 = this.<Think>g__GetMinimumHeight|24_1(new Vector3(0f, 0f, num2), ref A_2);
			float num3 = Mathf.Max(Mathf.Max(a, b), b2) + this.preferredCruiseHeight;
			Quaternion quaternion = Quaternion.FromToRotation(Vector3.forward, toDirection);
			Vector3 vector = this.config.halfExtents.WithZ(num2 / 2f);
			Vector3 vector2 = (A_2.currentPosition.WithY(num3) + quaternion * new Vector3(0f, 0f, vector.z / 2f)).WithY(num3 + 1000f);
			RaycastHit raycastHit;
			isBlocked = Physics.BoxCast(vector2, vector, Vector3.down, out raycastHit, quaternion, 1000f, this.config.layerMask);
			float result;
			if (isBlocked)
			{
				Ray ray = new Ray(vector2, Vector3.down);
				Vector3 b3 = ray.ClosestPoint(raycastHit.point);
				float num4 = Vector3.Distance(ray.origin, b3);
				result = num3 + (1000f - num4) + this.preferredHeightAboveObstacle;
			}
			else
			{
				result = num3;
			}
			return result;
		}
		float num5 = this.<Think>g__GetMinimumHeight|24_1(Vector3.zero, ref A_2) + this.preferredCruiseHeight;
		Vector3 origin = A_2.currentPosition.WithY(num5 + 1000f);
		A_2.currentPosition.WithY(num5);
		RaycastHit raycastHit2;
		isBlocked = Physics.Raycast(origin, Vector3.down, out raycastHit2, 1000f, this.config.layerMask);
		if (!isBlocked)
		{
			return num5;
		}
		return num5 + (1000f - raycastHit2.distance) + this.preferredHeightAboveObstacle;
	}

	// Token: 0x0600368E RID: 13966 RVA: 0x0015903C File Offset: 0x0015723C
	[CompilerGenerated]
	public float <Think>g__GetMinimumHeight|24_1(Vector3 offset, ref global::DeliveryDrone.<>c__DisplayClass24_0 A_2)
	{
		return global::WaterLevel.GetWaterOrTerrainSurface(base.transform.TransformPoint(offset), true, true, null);
	}

	// Token: 0x0600368F RID: 13967 RVA: 0x00159054 File Offset: 0x00157254
	[CompilerGenerated]
	public Vector3 <Think>g__LandingPosition|24_2(ref global::DeliveryDrone.<>c__DisplayClass24_0 A_1)
	{
		return A_1.marketplace.droneLaunchPoint.position;
	}

	// Token: 0x06003690 RID: 13968 RVA: 0x00159068 File Offset: 0x00157268
	[CompilerGenerated]
	public void <Think>g__SetGoalPosition|24_3(Vector3 position, ref global::DeliveryDrone.<>c__DisplayClass24_0 A_2)
	{
		this._goToY = null;
		this._stateGoalPosition = new Vector3?(position);
		this.targetPosition = new Vector3?(position);
	}

	// Token: 0x06003691 RID: 13969 RVA: 0x00159090 File Offset: 0x00157290
	[CompilerGenerated]
	public bool <Think>g__IsAtGoalPosition|24_4(ref global::DeliveryDrone.<>c__DisplayClass24_0 A_1)
	{
		return this._stateGoalPosition != null && Vector3.Distance(this._stateGoalPosition.Value, A_1.currentPosition) < this.targetPositionTolerance;
	}

	// Token: 0x06003692 RID: 13970 RVA: 0x001590C0 File Offset: 0x001572C0
	[CompilerGenerated]
	public void <Think>g__SetGoToY|24_5(float y, ref global::DeliveryDrone.<>c__DisplayClass24_0 A_2)
	{
		this._goToY = new float?(y);
		this.targetPosition = new Vector3?(A_2.currentPosition.WithY(y));
	}

	// Token: 0x06003693 RID: 13971 RVA: 0x001590E8 File Offset: 0x001572E8
	[CompilerGenerated]
	public bool <Think>g__IsAtGoToY|24_6(ref global::DeliveryDrone.<>c__DisplayClass24_0 A_1)
	{
		return this._goToY != null && Mathf.Abs(this._goToY.Value - A_1.currentPosition.y) < this.targetPositionTolerance;
	}

	// Token: 0x06003694 RID: 13972 RVA: 0x00159120 File Offset: 0x00157320
	[CompilerGenerated]
	public void <Think>g__SetState|24_7(global::DeliveryDrone.State newState, ref global::DeliveryDrone.<>c__DisplayClass24_0 A_2)
	{
		this._state = newState;
		this._sinceLastStateChange = 0f;
		this._pickUpTicks = 0;
		this._stateGoalPosition = null;
		this._goToY = null;
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this._state >= global::DeliveryDrone.State.AscendBeforeReturn, false, true);
	}

	// Token: 0x0400220C RID: 8716
	[Header("Delivery Drone")]
	public float stateTimeout = 300f;

	// Token: 0x0400220D RID: 8717
	public float targetPositionTolerance = 1f;

	// Token: 0x0400220E RID: 8718
	public float preferredCruiseHeight = 20f;

	// Token: 0x0400220F RID: 8719
	public float preferredHeightAboveObstacle = 5f;

	// Token: 0x04002210 RID: 8720
	public float marginAbovePreferredHeight = 3f;

	// Token: 0x04002211 RID: 8721
	public float obstacleHeightLockDuration = 3f;

	// Token: 0x04002212 RID: 8722
	public int pickUpDelayInTicks = 3;

	// Token: 0x04002213 RID: 8723
	public global::DeliveryDroneConfig config;

	// Token: 0x04002214 RID: 8724
	public global::GameObjectRef mapMarkerPrefab;

	// Token: 0x04002215 RID: 8725
	public global::EntityRef<global::Marketplace> sourceMarketplace;

	// Token: 0x04002216 RID: 8726
	public global::EntityRef<global::MarketTerminal> sourceTerminal;

	// Token: 0x04002217 RID: 8727
	public global::EntityRef<global::VendingMachine> targetVendingMachine;

	// Token: 0x04002218 RID: 8728
	public global::DeliveryDrone.State _state;

	// Token: 0x04002219 RID: 8729
	public RealTimeSince _sinceLastStateChange;

	// Token: 0x0400221A RID: 8730
	public Vector3? _stateGoalPosition;

	// Token: 0x0400221B RID: 8731
	public float? _goToY;

	// Token: 0x0400221C RID: 8732
	public TimeSince _sinceLastObstacleBlock;

	// Token: 0x0400221D RID: 8733
	public float? _minimumYLock;

	// Token: 0x0400221E RID: 8734
	public int _pickUpTicks;

	// Token: 0x0400221F RID: 8735
	public global::BaseEntity _mapMarkerInstance;

	// Token: 0x020003E8 RID: 1000
	private enum State
	{
		// Token: 0x04002221 RID: 8737
		Invalid,
		// Token: 0x04002222 RID: 8738
		Takeoff,
		// Token: 0x04002223 RID: 8739
		FlyToVendingMachine,
		// Token: 0x04002224 RID: 8740
		DescendToVendingMachine,
		// Token: 0x04002225 RID: 8741
		PickUpItems,
		// Token: 0x04002226 RID: 8742
		AscendBeforeReturn,
		// Token: 0x04002227 RID: 8743
		ReturnToTerminal,
		// Token: 0x04002228 RID: 8744
		Landing
	}
}
