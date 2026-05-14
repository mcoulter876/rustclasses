using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000CD6 RID: 3286
public class HarborCraneContainerPickup : global::HarborCrane
{
	// Token: 0x06005DE6 RID: 24038 RVA: 0x00213274 File Offset: 0x00211474
	public override void ServerInit()
	{
		base.ServerInit();
		global::HarborCraneContainerPickup.AllCranes.Add(this);
		List<global::HarborCraneContainerSpawnPoint> list = Pool.Get<List<global::HarborCraneContainerSpawnPoint>>();
		this.FindNearbyContainerSpawns(list);
		this.Stacks = new List<global::HarborCraneContainerPickup.ContainerStack>();
		foreach (global::HarborCraneContainerSpawnPoint harborCraneContainerSpawnPoint in list)
		{
			this.Stacks.Add(new global::HarborCraneContainerPickup.ContainerStack
			{
				RootPoint = harborCraneContainerSpawnPoint.transform,
				MaxStackSize = harborCraneContainerSpawnPoint.MaxStackSize
			});
		}
		Pool.FreeUnmanaged<global::HarborCraneContainerSpawnPoint>(ref list);
		this.UpdateArm();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x06005DE7 RID: 24039 RVA: 0x00213328 File Offset: 0x00211528
	public override void PostMapEntitySpawn()
	{
		base.PostMapEntitySpawn();
		this.startForward = base.transform.forward;
	}

	// Token: 0x06005DE8 RID: 24040 RVA: 0x00213344 File Offset: 0x00211544
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::HarborCraneContainerPickup.AllCranes.Remove(this);
	}

	// Token: 0x06005DE9 RID: 24041 RVA: 0x00213358 File Offset: 0x00211558
	private void FindNearbyContainerSpawns(List<global::HarborCraneContainerSpawnPoint> foundPoints)
	{
		global::Vis.Components<global::HarborCraneContainerSpawnPoint>(base.transform.position, this.MaxMoveDistance, foundPoints, 1218652417, QueryTriggerInteraction.Collide);
	}

	// Token: 0x06005DEA RID: 24042 RVA: 0x00213378 File Offset: 0x00211578
	private void ReplenishContainers(int totalContainers)
	{
		for (int i = 0; i < this.Stacks.Count; i++)
		{
			global::HarborCraneContainerPickup.ContainerStack value = this.Stacks[i];
			value.CurrentStackSize = 0;
			this.Stacks[i] = value;
		}
		this.maxTargetHeight = 0f;
		int count = this.Stacks.Count;
		if (count == 0)
		{
			return;
		}
		int num = UnityEngine.Random.Range(0, count);
		int num2 = 0;
		while (totalContainers > 0 && num2 < 50)
		{
			num2++;
			num++;
			if (num >= count)
			{
				num = 0;
			}
			global::HarborCraneContainerPickup.ContainerStack containerStack = this.Stacks[num];
			if (this.<ReplenishContainers>g__SpawnContainerOnStack|23_0(containerStack))
			{
				int currentStackSize = containerStack.CurrentStackSize;
				containerStack.CurrentStackSize = currentStackSize + 1;
				totalContainers--;
				this.Stacks[num] = containerStack;
			}
		}
		this.movesToMake.Reverse();
	}

	// Token: 0x06005DEB RID: 24043 RVA: 0x00213448 File Offset: 0x00211648
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.harborCrane = Pool.Get<ProtoBuf.HarborCrane>();
		info.msg.harborCrane.depth = this.ServerTowerGrab.localPosition.z;
		info.msg.harborCrane.height = this.ServerTowerGrab.localPosition.y;
		info.msg.harborCrane.time = this.GetNetworkTime();
		info.msg.harborCrane.maxMoveHeight = this.maxTargetHeight;
		info.msg.harborCrane.toParent = this.toParent.uid;
		info.msg.harborCrane.startForward = this.startForward;
		info.msg.harborCrane.moveDelay = this.moveDelay;
		if (this.moveInProcess != null)
		{
			info.msg.harborCrane.currentMove = Pool.Get<ProtoBuf.HarborCrane.QueuedMove>();
			this.CreateMove(this.moveInProcess.Value, info.msg.harborCrane.currentMove);
		}
		if (this.movesToMake.Count > 0)
		{
			info.msg.harborCrane.queuedMoves = Pool.Get<List<ProtoBuf.HarborCrane.QueuedMove>>();
			foreach (global::HarborCraneContainerPickup.QueuedMove move in this.movesToMake)
			{
				ProtoBuf.HarborCrane.QueuedMove queuedMove = Pool.Get<ProtoBuf.HarborCrane.QueuedMove>();
				this.CreateMove(move, queuedMove);
				info.msg.harborCrane.queuedMoves.Add(queuedMove);
			}
		}
		info.msg.harborCrane.currentPickupState = (int)this.currentPickupState;
	}

	// Token: 0x06005DEC RID: 24044 RVA: 0x00213600 File Offset: 0x00211800
	private global::HarborCraneContainerPickup.QueuedMove CreateMove(ProtoBuf.HarborCrane.QueuedMove from)
	{
		return new global::HarborCraneContainerPickup.QueuedMove
		{
			TargetEntity = new global::EntityRef<global::CargoShipContainer>(from.targetEntity),
			TargetWorldPosition = from.targetWorldPosition,
			TargetWorldRotation = new Quaternion(from.targetWorldRotation.x, from.targetWorldRotation.y, from.targetWorldRotation.z, from.targetWorldRotation.w),
			HasTarget = from.hasTarget
		};
	}

	// Token: 0x06005DED RID: 24045 RVA: 0x0021367C File Offset: 0x0021187C
	private void CreateMove(global::HarborCraneContainerPickup.QueuedMove move, ProtoBuf.HarborCrane.QueuedMove target)
	{
		target.hasTarget = move.HasTarget;
		target.targetEntity = move.TargetEntity.uid;
		target.targetWorldPosition = move.TargetWorldPosition;
		target.targetWorldRotation = new Vector4(move.TargetWorldRotation.x, move.TargetWorldRotation.y, move.TargetWorldRotation.z, move.TargetWorldRotation.w);
	}

	// Token: 0x06005DEE RID: 24046 RVA: 0x002136EC File Offset: 0x002118EC
	private void CountdownDelay()
	{
		this.moveDelay -= Time.deltaTime;
		if (this.moveDelay <= 0f)
		{
			this.moveDelay = 0f;
			base.CancelInvoke(new Action(this.CountdownDelay));
			this.CheckMoveQueue();
		}
	}

	// Token: 0x06005DEF RID: 24047 RVA: 0x0021373C File Offset: 0x0021193C
	private void CheckMoveQueue()
	{
		if (this.moveDelay > 0f && this.movesToMake.Count > 0 && !base.IsInvoking(new Action(this.CountdownDelay)))
		{
			base.InvokeRepeating(new Action(this.CountdownDelay), 0f, 0f);
			return;
		}
		if (this.movesToMake.Count > 0 && !base.IsBusy())
		{
			if (!this.movesToMake[0].HasTarget)
			{
				return;
			}
			this.moveInProcess = new global::HarborCraneContainerPickup.QueuedMove?(this.movesToMake[0]);
			this.movesToMake.RemoveAt(0);
			this.currentPickupState = global::HarborCraneContainerPickup.PickupState.RotateToFace;
			this.lockOnTime = 0f;
			base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
			base.InvokeRepeating(new Action(this.ProcessCraneMovement), 0f, 0f);
		}
	}

	// Token: 0x06005DF0 RID: 24048 RVA: 0x00213820 File Offset: 0x00211A20
	private void ProcessCraneMovement()
	{
		if (this.moveInProcess == null)
		{
			return;
		}
		global::HarborCraneContainerPickup.QueuedMove value = this.moveInProcess.Value;
		global::CargoShipContainer cargoShipContainer = value.TargetEntity.Get(true);
		if (cargoShipContainer == null)
		{
			return;
		}
		Vector3 position = base.transform.position;
		float num = Mathf.Max(15.585f, Mathf.Max(value.TargetWorldPosition.y, this.maxTargetHeight));
		float num2 = num;
		Vector3 v = cargoShipContainer.transform.position;
		Vector3 vector = v.WithY(position.y) - position;
		float num3 = Vector3.Angle(base.transform.forward, vector.normalized);
		Vector3 vector2 = this.ServerTowerGrab.localPosition;
		bool flag = false;
		float num4 = 0f;
		switch (this.currentPickupState)
		{
		case global::HarborCraneContainerPickup.PickupState.RotateToFace:
			cargoShipContainer.SetTargeted(true);
			if (num3 < 2f)
			{
				num2 = base.transform.InverseTransformPoint(new Vector3(0f, cargoShipContainer.transform.position.y + cargoShipContainer.bounds.max.y, 0f)).y;
				if (Mathf.Abs(num2 - vector2.y) < 0.1f)
				{
					this.lockOnTime += Time.deltaTime;
					if (this.lockOnTime > this.LockTime)
					{
						this.currentPickupState = global::HarborCraneContainerPickup.PickupState.Lift;
						this.lockOnTime = 0f;
					}
				}
			}
			break;
		case global::HarborCraneContainerPickup.PickupState.Lift:
			flag = true;
			if (Mathf.Abs(num2 - vector2.y) < 0.1f)
			{
				this.currentPickupState = global::HarborCraneContainerPickup.PickupState.RotateToTarget;
			}
			break;
		case global::HarborCraneContainerPickup.PickupState.RotateToTarget:
			flag = true;
			v = value.TargetWorldPosition;
			vector = v.WithY(position.y) - position;
			num3 = Vector3.Angle(base.transform.forward, vector.normalized);
			cargoShipContainer.transform.rotation = Quaternion.RotateTowards(cargoShipContainer.transform.rotation, value.TargetWorldRotation, this.PickedUpObjectRotationSpeed * Time.deltaTime);
			if (num3 < 0.1f)
			{
				this.currentPickupState = global::HarborCraneContainerPickup.PickupState.Drop;
			}
			break;
		case global::HarborCraneContainerPickup.PickupState.Drop:
			flag = true;
			v = value.TargetWorldPosition;
			vector = v.WithY(position.y) - position;
			num2 = base.transform.InverseTransformPoint(value.TargetWorldPosition).y + cargoShipContainer.bounds.size.y;
			cargoShipContainer.transform.rotation = Quaternion.RotateTowards(cargoShipContainer.transform.rotation, value.TargetWorldRotation, this.PickedUpObjectRotationSpeed * Time.deltaTime);
			if (Mathf.Abs(num2 - vector2.y) < 0.1f)
			{
				this.lockOnTime += Time.deltaTime;
				if (this.lockOnTime > this.LockTime)
				{
					this.currentPickupState = global::HarborCraneContainerPickup.PickupState.Reset;
					cargoShipContainer.transform.SetPositionAndRotation(value.TargetWorldPosition, (this.PickedUpObjectRotationSpeed > 0f) ? value.TargetWorldRotation : cargoShipContainer.transform.rotation);
					cargoShipContainer.SetParent(this.toParent.Get(true), true, false);
					cargoShipContainer.SetTargeted(false);
					this.lockOnTime = 0f;
				}
			}
			break;
		case global::HarborCraneContainerPickup.PickupState.Reset:
			num2 = num;
			v = base.transform.position + this.startForward * 26f;
			vector = v.WithY(position.y) - position;
			num3 = Vector3.Angle(base.transform.forward, vector.normalized);
			if (num3 < 0.1f)
			{
				this.lockOnTime += Time.deltaTime;
				if (this.lockOnTime > 5f)
				{
					this.lockOnTime = 0f;
					base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
					base.CancelInvoke(new Action(this.ProcessCraneMovement));
					this.CheckMoveQueue();
				}
			}
			break;
		}
		cargoShipContainer.ToggleHurtCollider(this.currentPickupState == global::HarborCraneContainerPickup.PickupState.Drop);
		Quaternion to = Quaternion.LookRotation(vector.normalized, Vector3.up);
		base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, to, 5f * Time.deltaTime);
		float z = (num4 > 0f) ? num4 : Vector3.Distance(v.WithY(position.y), position);
		Vector3 vector3 = new Vector3(0f, num2, z);
		vector2 = Vector3.MoveTowards(vector2, vector3, Time.deltaTime * 2f);
		this.ServerTowerGrab.localPosition = vector2;
		this.CraneGrab.position = this.ServerTowerGrab.position + this.grabOffset;
		if (flag)
		{
			cargoShipContainer.transform.position = this.ServerTowerGrab.position - Vector3.up * cargoShipContainer.bounds.size.y;
		}
		this.UpdateArm();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		global::CargoShip cargoShip = this.toParent.Get(true);
		if (cargoShip != null && !cargoShip.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			foreach (global::HarborCraneContainerPickup.QueuedMove queuedMove in this.movesToMake)
			{
				global::EntityRef<global::CargoShipContainer> targetEntity = queuedMove.TargetEntity;
				targetEntity.Get(true).Kill(global::BaseNetworkable.DestroyMode.None);
			}
			if (cargoShipContainer != null && this.currentPickupState != global::HarborCraneContainerPickup.PickupState.Reset)
			{
				cargoShipContainer.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			v = base.transform.position + this.startForward * 26f;
			vector = v.WithY(position.y) - position;
			num2 = num;
			z = Vector3.Distance(v.WithY(position.y), position);
			vector3 = new Vector3(0f, num2, z);
			base.transform.rotation = Quaternion.LookRotation(vector.normalized, Vector3.up);
			this.ServerTowerGrab.localPosition = vector3;
			this.CraneGrab.position = this.ServerTowerGrab.position + this.grabOffset;
			this.UpdateArm();
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
			base.CancelInvoke(new Action(this.ProcessCraneMovement));
		}
	}

	// Token: 0x06005DF1 RID: 24049 RVA: 0x00213E94 File Offset: 0x00212094
	public void ReplenishContainers()
	{
		this.ReplenishContainers(UnityEngine.Random.Range(2, 4));
	}

	// Token: 0x06005DF2 RID: 24050 RVA: 0x00213EA4 File Offset: 0x002120A4
	public void AssignDestination(List<Transform> destinations, global::CargoShip targetShip, float delay)
	{
		if (this.startForward == Vector3.zero)
		{
			this.startForward = targetShip.transform.forward;
		}
		this.toParent.Set(targetShip);
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < this.movesToMake.Count; i++)
		{
			global::HarborCraneContainerPickup.QueuedMove queuedMove = this.movesToMake[i];
			Transform transform = destinations[num];
			queuedMove.TargetWorldRotation = transform.rotation;
			queuedMove.TargetWorldPosition = transform.position + Vector3.up * ((float)num2 * 3f);
			this.maxTargetHeight = Mathf.Max(queuedMove.TargetWorldPosition.y, this.maxTargetHeight);
			queuedMove.HasTarget = true;
			this.movesToMake[i] = queuedMove;
			num++;
			if (num >= destinations.Count)
			{
				num = 0;
				num2++;
			}
		}
		this.moveDelay = delay;
		this.CheckMoveQueue();
	}

	// Token: 0x06005DF3 RID: 24051 RVA: 0x00213F9C File Offset: 0x0021219C
	public bool IsDestinationValidForCrane(global::CargoShipContainerDestination destination)
	{
		Vector3 position = base.transform.position;
		Vector3 a = destination.transform.position.WithY(position.y);
		Vector3 b = position;
		return Vector3.Distance(a, b) < this.MaxMoveDistance - 2f;
	}

	// Token: 0x06005DF4 RID: 24052 RVA: 0x00213FE4 File Offset: 0x002121E4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (base.isServer)
		{
			this.startForward = info.msg.harborCrane.startForward;
			this.ServerTowerGrab.localPosition = new Vector3(0f, info.msg.harborCrane.height, info.msg.harborCrane.depth);
			this.toParent.uid = info.msg.harborCrane.toParent;
			this.moveDelay = info.msg.harborCrane.moveDelay;
			if (this.moveDelay > 0f && !base.IsInvoking(new Action(this.CountdownDelay)))
			{
				base.InvokeRepeating(new Action(this.CountdownDelay), 0f, 0f);
			}
			if (info.msg.harborCrane.currentMove != null)
			{
				this.moveInProcess = new global::HarborCraneContainerPickup.QueuedMove?(this.CreateMove(info.msg.harborCrane.currentMove));
			}
			this.movesToMake.Clear();
			if (info.msg.harborCrane.queuedMoves != null)
			{
				foreach (ProtoBuf.HarborCrane.QueuedMove from in info.msg.harborCrane.queuedMoves)
				{
					this.movesToMake.Add(this.CreateMove(from));
				}
				Pool.Free<ProtoBuf.HarborCrane.QueuedMove>(ref info.msg.harborCrane.queuedMoves, false);
			}
			this.currentPickupState = (global::HarborCraneContainerPickup.PickupState)info.msg.harborCrane.currentPickupState;
			if (base.IsBusy() && !base.IsInvoking(new Action(this.ProcessCraneMovement)))
			{
				base.InvokeRepeating(new Action(this.ProcessCraneMovement), 0f, 0f);
			}
			this.maxTargetHeight = info.msg.harborCrane.maxMoveHeight;
		}
	}

	// Token: 0x06005DF5 RID: 24053 RVA: 0x002141E4 File Offset: 0x002123E4
	private void UpdateArm()
	{
		if (this.ArmRoot != null && this.CraneGrab != null)
		{
			Vector3 position = base.transform.position;
			Vector3 position2 = this.CraneGrab.position;
			float num = Vector3.Distance(position, position2.WithY(position.y));
			if (num < this.MaxMoveDistance + 2f)
			{
				float num2 = Mathf.Acos(num / (this.MaxMoveDistance + 3f));
				this.ArmRoot.localEulerAngles = new Vector3(-(num2 * 57.29578f), 90f, 0f);
			}
		}
		base.UpdateArmSupports(base.transform.right);
	}

	// Token: 0x06005DF8 RID: 24056 RVA: 0x002142FC File Offset: 0x002124FC
	[CompilerGenerated]
	private bool <ReplenishContainers>g__SpawnContainerOnStack|23_0(global::HarborCraneContainerPickup.ContainerStack stack)
	{
		if (stack.CurrentStackSize >= this.MaxContainerStackSize || stack.CurrentStackSize >= stack.MaxStackSize)
		{
			return false;
		}
		if (global::CargoShip.docking_debug)
		{
			Debug.Log(string.Format("Spawning container on stack {0}", stack.RootPoint.position));
		}
		Vector3 position = stack.RootPoint.position;
		position.y += (float)stack.CurrentStackSize * 3f;
		List<global::BaseEntity> list = Pool.Get<List<global::BaseEntity>>();
		global::Vis.Entities<global::BaseEntity>(new OBB(position, stack.RootPoint.rotation, new Bounds(new Vector3(0f, 1.5f, 0f), new Vector3(4.5f, 1.5f, 1.5f) * 0.8f)), list, 1218685185, QueryTriggerInteraction.Collide);
		bool flag = list.Count == 0;
		if (!flag && global::CargoShip.docking_debug)
		{
			Debug.Log("Container spawn blocked by " + list[0].gameObject.name, list[0]);
		}
		Pool.FreeUnmanaged<global::BaseEntity>(ref list);
		if (!flag)
		{
			return false;
		}
		global::CargoShipContainer cargoShipContainer = global::GameManager.server.CreateEntity(this.ContainerPrefab.resourcePath, position, stack.RootPoint.rotation, true) as global::CargoShipContainer;
		cargoShipContainer.Spawn();
		global::HarborCraneContainerPickup.QueuedMove item = default(global::HarborCraneContainerPickup.QueuedMove);
		item.TargetEntity.Set(cargoShipContainer);
		item.HasTarget = false;
		this.movesToMake.Add(item);
		return true;
	}

	// Token: 0x04004C92 RID: 19602
	public Transform ServerTowerGrab;

	// Token: 0x04004C93 RID: 19603
	public float LockTime = 5f;

	// Token: 0x04004C94 RID: 19604
	public float MaxMoveDistance = 32f;

	// Token: 0x04004C95 RID: 19605
	public float PickedUpObjectRotationSpeed = 30f;

	// Token: 0x04004C96 RID: 19606
	private List<global::HarborCraneContainerPickup.ContainerStack> Stacks;

	// Token: 0x04004C97 RID: 19607
	public global::GameObjectRef ContainerPrefab;

	// Token: 0x04004C98 RID: 19608
	private const float ContainerSize = 3f;

	// Token: 0x04004C99 RID: 19609
	public int MaxContainerStackSize = 3;

	// Token: 0x04004C9A RID: 19610
	public bool DebugContainerSpawns;

	// Token: 0x04004C9B RID: 19611
	public bool DebugContainerDestinations;

	// Token: 0x04004C9C RID: 19612
	private Vector3 grabOffset = new Vector3(0f, 19f, 0f);

	// Token: 0x04004C9D RID: 19613
	public static ListHashSet<global::HarborCraneContainerPickup> AllCranes = new ListHashSet<global::HarborCraneContainerPickup>();

	// Token: 0x04004C9E RID: 19614
	private Vector3 startForward;

	// Token: 0x04004C9F RID: 19615
	private List<global::HarborCraneContainerPickup.QueuedMove> movesToMake = new List<global::HarborCraneContainerPickup.QueuedMove>();

	// Token: 0x04004CA0 RID: 19616
	private global::HarborCraneContainerPickup.QueuedMove? moveInProcess;

	// Token: 0x04004CA1 RID: 19617
	private global::EntityRef<global::CargoShip> toParent;

	// Token: 0x04004CA2 RID: 19618
	private float moveDelay;

	// Token: 0x04004CA3 RID: 19619
	private global::HarborCraneContainerPickup.PickupState currentPickupState;

	// Token: 0x04004CA4 RID: 19620
	private float lockOnTime;

	// Token: 0x04004CA5 RID: 19621
	private float maxTargetHeight;

	// Token: 0x02000CD7 RID: 3287
	public struct ContainerStack
	{
		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06005DF9 RID: 24057 RVA: 0x0021446C File Offset: 0x0021266C
		// (set) Token: 0x06005DFA RID: 24058 RVA: 0x00214474 File Offset: 0x00212674
		public int CurrentStackSize { readonly get; set; }

		// Token: 0x04004CA6 RID: 19622
		public Transform RootPoint;

		// Token: 0x04004CA8 RID: 19624
		public int MaxStackSize;
	}

	// Token: 0x02000CD8 RID: 3288
	private struct QueuedMove
	{
		// Token: 0x04004CA9 RID: 19625
		public global::EntityRef<global::CargoShipContainer> TargetEntity;

		// Token: 0x04004CAA RID: 19626
		public Vector3 TargetWorldPosition;

		// Token: 0x04004CAB RID: 19627
		public Quaternion TargetWorldRotation;

		// Token: 0x04004CAC RID: 19628
		public bool HasTarget;
	}

	// Token: 0x02000CD9 RID: 3289
	private enum PickupState
	{
		// Token: 0x04004CAE RID: 19630
		RotateToFace,
		// Token: 0x04004CAF RID: 19631
		Lift,
		// Token: 0x04004CB0 RID: 19632
		RotateToTarget,
		// Token: 0x04004CB1 RID: 19633
		Drop,
		// Token: 0x04004CB2 RID: 19634
		Reset
	}
}
