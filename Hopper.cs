using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

// Token: 0x02000A21 RID: 2593
public class Hopper : global::IndustrialEntity, global::IIndustrialStorage
{
	// Token: 0x06005298 RID: 21144 RVA: 0x001D9534 File Offset: 0x001D7734
	public override int ConsumptionAmount()
	{
		return 8;
	}

	// Token: 0x06005299 RID: 21145 RVA: 0x001D9538 File Offset: 0x001D7738
	public override int DesiredPower(int inputIndex = 0)
	{
		return 8;
	}

	// Token: 0x17000669 RID: 1641
	// (get) Token: 0x0600529A RID: 21146 RVA: 0x001D953C File Offset: 0x001D773C
	public global::BaseEntity cachedParent
	{
		get
		{
			if (this._cachedParent == null)
			{
				this._cachedParent = base.GetParentEntity();
			}
			return this._cachedParent;
		}
	}

	// Token: 0x1700066A RID: 1642
	// (get) Token: 0x0600529B RID: 21147 RVA: 0x001D9560 File Offset: 0x001D7760
	public global::ItemContainer Container
	{
		get
		{
			if (this.cachedContainer == null)
			{
				global::StorageContainer storageContainer = this.cachedParent as global::StorageContainer;
				this.cachedContainer = ((storageContainer != null) ? storageContainer.inventory : null);
			}
			return this.cachedContainer;
		}
	}

	// Token: 0x0600529C RID: 21148 RVA: 0x001D9590 File Offset: 0x001D7790
	public Vector2i InputSlotRange(int slotIndex)
	{
		if (this.Container != null)
		{
			return new Vector2i(0, this.Container.capacity - 1);
		}
		return new Vector2i(0, 0);
	}

	// Token: 0x0600529D RID: 21149 RVA: 0x001D95B8 File Offset: 0x001D77B8
	public Vector2i OutputSlotRange(int slotIndex)
	{
		if (this.Container != null)
		{
			return new Vector2i(0, this.Container.capacity - 1);
		}
		return new Vector2i(0, 0);
	}

	// Token: 0x0600529E RID: 21150 RVA: 0x001D95E0 File Offset: 0x001D77E0
	public void OnStorageItemTransferBegin()
	{
	}

	// Token: 0x0600529F RID: 21151 RVA: 0x001D95E4 File Offset: 0x001D77E4
	public void OnStorageItemTransferEnd()
	{
	}

	// Token: 0x1700066B RID: 1643
	// (get) Token: 0x060052A0 RID: 21152 RVA: 0x001D95E8 File Offset: 0x001D77E8
	public global::BaseEntity IndustrialEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x060052A1 RID: 21153 RVA: 0x001D95EC File Offset: 0x001D77EC
	private void ScanForItemsTick()
	{
		if (this.ItemTrigger.HasAnyEntityContents && this.ItemTrigger.EnterTime > 0.5f)
		{
			Vector3 position = this.RaycastOriginPoint.position;
			int num = 128;
			NativeArray<RaycastCommand> commands = new NativeArray<RaycastCommand>(num, Allocator.TempJob, NativeArrayOptions.ClearMemory);
			NativeArray<RaycastHit> results = new NativeArray<RaycastHit>(num, Allocator.TempJob, NativeArrayOptions.ClearMemory);
			NativeArray<Vector3> points = new NativeArray<Vector3>(num, Allocator.TempJob, NativeArrayOptions.ClearMemory);
			List<global::Hopper.IHopperTarget> list = Facepunch.Pool.Get<List<global::Hopper.IHopperTarget>>();
			int num2 = 0;
			int count = this.movingItems.Count;
			foreach (global::BaseEntity baseEntity in this.ItemTrigger.entityContents)
			{
				global::Hopper.IHopperTarget hopperTarget = baseEntity as global::Hopper.IHopperTarget;
				if (hopperTarget != null && hopperTarget.ToEntity.isServer)
				{
					global::DroppedItem droppedItem = baseEntity as global::DroppedItem;
					int num3;
					if (droppedItem != null && !droppedItem.HasFlag(global::BaseEntity.Flags.Reserved3) && this.Container.QuickIndustrialPreCheck(droppedItem.item, new Vector2i(0, this.Container.capacity - 1), count, out num3))
					{
						Vector3 value = droppedItem.transform.position;
						if (droppedItem.childCollider != null)
						{
							value = droppedItem.childCollider.bounds.center;
						}
						points[num2++] = value;
						list.Add(hopperTarget);
					}
					else
					{
						global::BaseCorpse baseCorpse = baseEntity as global::BaseCorpse;
						if (baseCorpse != null && !baseCorpse.HasFlag(global::BaseEntity.Flags.Reserved1))
						{
							Vector3 position2 = baseCorpse.transform.position;
							points[num2++] = position2;
							list.Add(hopperTarget);
						}
					}
				}
				if (list.Count == num)
				{
					break;
				}
			}
			JobHandle dependsOn = new global::Hopper.FillRaycastJob
			{
				originPoint = position,
				points = points,
				commands = commands,
				layerMask = 2097152
			}.Schedule(num2, 6, default(JobHandle));
			RaycastCommand.ScheduleBatch(commands, results, 1, 1, dependsOn).Complete();
			int i = 0;
			while (i < num2)
			{
				RaycastHit raycastHit = results[i];
				global::Hopper.IHopperTarget hopperTarget2 = list[i];
				if (raycastHit.collider == null && this.movingItems.Add(new global::Hopper.HopperMove
				{
					Target = hopperTarget2,
					Duration = 0f
				}))
				{
					hopperTarget2.PrepareForHopper();
					if (hopperTarget2.Rigidbody != null)
					{
						hopperTarget2.Rigidbody.useGravity = false;
						hopperTarget2.Rigidbody.velocity = Vector3.zero;
						hopperTarget2.Rigidbody.angularVelocity = Vector3.zero;
					}
					if (ConVar.Server.hopperAnimationBudgetMs <= 0f)
					{
						this.IntakeItem(hopperTarget2);
						break;
					}
					break;
				}
				else
				{
					i++;
				}
			}
			commands.Dispose();
			results.Dispose();
			points.Dispose();
			Facepunch.Pool.FreeUnmanaged<global::Hopper.IHopperTarget>(ref list);
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved1, this.movingItems.Count > 0, false, true);
	}

	// Token: 0x060052A2 RID: 21154 RVA: 0x001D9924 File Offset: 0x001D7B24
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		if (base.isServer)
		{
			bool flag = next.HasFlag(global::BaseEntity.Flags.Reserved8) || this.DebugMode;
			if (!base.IsInvoking(this.queueScanAction) && flag)
			{
				base.InvokeRepeating(this.queueScanAction, 0.5f, 0.5f);
			}
			else if (base.IsInvoking(this.queueScanAction) && !flag)
			{
				base.CancelInvoke(this.queueScanAction);
			}
			bool flag2 = next.HasFlag(global::BaseEntity.Flags.Reserved1);
			if (!global::Hopper.WorkQueue.Contains(this) && flag2)
			{
				global::Hopper.WorkQueue.Add(this);
				return;
			}
			if (global::Hopper.WorkQueue.Contains(this) && !flag2)
			{
				global::Hopper.WorkQueue.Remove(this);
			}
		}
	}

	// Token: 0x060052A3 RID: 21155 RVA: 0x001D99FC File Offset: 0x001D7BFC
	public override void ServerInit()
	{
		base.ServerInit();
		this.queueScanAction = new Action(this.QueueScan);
		if (this.DebugMode)
		{
			this.OnFlagsChanged(this.flags, this.flags);
		}
	}

	// Token: 0x060052A4 RID: 21156 RVA: 0x001D9A30 File Offset: 0x001D7C30
	internal override void DoServerDestroy()
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			this.ResetAllMovingItems();
		}
		base.DoServerDestroy();
	}

	// Token: 0x060052A5 RID: 21157 RVA: 0x001D9A4C File Offset: 0x001D7C4C
	public override void OnPickedUp(global::Item createdItem, global::BasePlayer player)
	{
		if (base.HasFlag(global::BaseEntity.Flags.Reserved1))
		{
			this.ResetAllMovingItems();
		}
		base.OnPickedUp(createdItem, player);
	}

	// Token: 0x060052A6 RID: 21158 RVA: 0x001D9A6C File Offset: 0x001D7C6C
	private void ResetAllMovingItems()
	{
		global::Hopper.WorkQueue.Remove(this);
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, false);
		foreach (global::Hopper.HopperMove hopperMove in this.movingItems)
		{
			if (hopperMove.Target != null && hopperMove.Target.ToEntity != null)
			{
				Rigidbody rigidbody;
				if (hopperMove.Target.ToEntity.TryGetComponent<Rigidbody>(out rigidbody))
				{
					rigidbody.useGravity = true;
				}
				hopperMove.Target.HopperCancelled();
			}
		}
	}

	// Token: 0x060052A7 RID: 21159 RVA: 0x001D9B14 File Offset: 0x001D7D14
	public override void OnParentChanging(global::BaseEntity oldParent, global::BaseEntity newParent)
	{
		base.OnParentChanging(oldParent, newParent);
		global::Hopper.MountType mountType = global::Hopper.MountType.Flat;
		if (newParent != null)
		{
			global::BoxStorage boxStorage = newParent as global::BoxStorage;
			if (boxStorage != null)
			{
				mountType = boxStorage.HopperMountType;
			}
		}
		base.SetFlag(global::BaseEntity.Flags.Reserved3, mountType == global::Hopper.MountType.Barrel, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved2, mountType == global::Hopper.MountType.Flat, false, true);
	}

	// Token: 0x060052A8 RID: 21160 RVA: 0x001D9B68 File Offset: 0x001D7D68
	private void QueueScan()
	{
		global::IndustrialEntity.Queue.Add(this);
	}

	// Token: 0x060052A9 RID: 21161 RVA: 0x001D9B78 File Offset: 0x001D7D78
	protected override void RunJob()
	{
		base.RunJob();
		if (!this.IsPowered() && !this.DebugMode)
		{
			return;
		}
		this.ScanForItemsTick();
	}

	// Token: 0x060052AA RID: 21162 RVA: 0x001D9B9C File Offset: 0x001D7D9C
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		if (inputSlot == 0)
		{
			bool b = inputAmount >= this.ConsumptionAmount() && inputAmount > 0;
			base.SetFlag(global::BaseEntity.Flags.Reserved8, b, false, true);
			this.currentEnergy = inputAmount;
			this.ensureOutputsUpdated = true;
			this.MarkDirty();
		}
	}

	// Token: 0x060052AB RID: 21163 RVA: 0x001D9BE8 File Offset: 0x001D7DE8
	private void MovingItemsTick()
	{
		if (this.movingItems.Count == 0)
		{
			return;
		}
		if (this.cachedCheckNull == null)
		{
			this.cachedCheckNull = new Predicate<global::Hopper.HopperMove>(global::Hopper.<MovingItemsTick>g__CheckNull|44_0);
		}
		this.movingItems.RemoveWhere(this.cachedCheckNull);
		using (PooledList<global::Hopper.IHopperTarget> pooledList = Facepunch.Pool.Get<PooledList<global::Hopper.IHopperTarget>>())
		{
			float num = this.ItemMoveSpeed * (0.016666668f * UnityEngine.Time.timeScale);
			Vector3 position = this.ItemMoveTarget.position;
			Quaternion rotation = this.ItemMoveTarget.rotation;
			foreach (global::Hopper.HopperMove hopperMove in this.movingItems)
			{
				if (hopperMove.Target != null && !(hopperMove.Target.ToEntity == null))
				{
					Vector3 position2 = hopperMove.Target.ToEntity.transform.position;
					Quaternion rotation2 = hopperMove.Target.ToEntity.transform.rotation;
					float num2 = Mathf.Clamp01(Vector3.Distance(position2, position.WithY(position2.y)) / 3f);
					float num3 = this.ItemHeightCurve.Evaluate(num2);
					float num4 = this.ItemSpeedMultiplierCurve.Evaluate(1f - num2);
					Vector3 vector = Vector3.MoveTowards(position2, position, num * num4);
					vector.y = Mathf.MoveTowards(vector.y, position.y + num3, UnityEngine.Time.deltaTime * this.ItemHeightChangeSpeed.Evaluate(1f - num2));
					Quaternion rotation3 = Quaternion.RotateTowards(rotation2, rotation, UnityEngine.Time.deltaTime * this.ItemRotationSpeed.Evaluate(1f - num2));
					hopperMove.Target.ToEntity.transform.SetPositionAndRotation(vector, rotation3);
					if (hopperMove.Target.Rigidbody != null)
					{
						hopperMove.Target.Rigidbody.velocity = Vector3.zero;
						hopperMove.Target.Rigidbody.angularVelocity = Vector3.zero;
					}
					float num5 = 0.015f * hopperMove.Target.EndPositionToleranceMultiplier;
					if ((vector - position).sqrMagnitude < num5 * num5)
					{
						pooledList.Add(hopperMove.Target);
					}
				}
			}
			foreach (global::Hopper.HopperMove hopperMove2 in this.movingItems)
			{
				if (hopperMove2.Duration > 5f)
				{
					pooledList.Add(hopperMove2.Target);
				}
			}
			foreach (global::Hopper.IHopperTarget targetItem in pooledList)
			{
				this.IntakeItem(targetItem);
			}
			if (this.movingItems.Count == 0)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
			}
		}
	}

	// Token: 0x060052AC RID: 21164 RVA: 0x001D9F34 File Offset: 0x001D8134
	private bool Match(global::Hopper.HopperMove obj)
	{
		return obj.Target == this.matchCheck;
	}

	// Token: 0x060052AD RID: 21165 RVA: 0x001D9F44 File Offset: 0x001D8144
	private void IntakeItem(global::Hopper.IHopperTarget targetItem)
	{
		if (this.cachedRemove == null)
		{
			this.cachedRemove = new Predicate<global::Hopper.HopperMove>(this.Match);
		}
		this.matchCheck = targetItem;
		this.movingItems.RemoveWhere(this.cachedRemove);
		if (this.BloodSpray.isValid && targetItem.ToEntity is global::BaseCorpse)
		{
			global::Effect.server.Run(this.BloodSpray.resourcePath, base.transform.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
		}
		targetItem.TransferAllItemsToContainer(this.Container, this.ItemMoveTarget.position);
	}

	// Token: 0x060052B0 RID: 21168 RVA: 0x001DA00C File Offset: 0x001D820C
	[CompilerGenerated]
	internal static bool <MovingItemsTick>g__CheckNull|44_0(global::Hopper.HopperMove obj)
	{
		return obj.Target == null || obj.Target.ToEntity == null;
	}

	// Token: 0x0400408A RID: 16522
	public global::TriggerEnterTimer ItemTrigger;

	// Token: 0x0400408B RID: 16523
	public Transform ItemMoveTarget;

	// Token: 0x0400408C RID: 16524
	public float ItemMoveSpeed = 2f;

	// Token: 0x0400408D RID: 16525
	public AnimationCurve ItemHeightChangeSpeed;

	// Token: 0x0400408E RID: 16526
	private const float MoveRate = 0.016666668f;

	// Token: 0x0400408F RID: 16527
	public AnimationCurve ItemHeightCurve;

	// Token: 0x04004090 RID: 16528
	public AnimationCurve ItemSpeedMultiplierCurve;

	// Token: 0x04004091 RID: 16529
	public AnimationCurve ItemRotationSpeed;

	// Token: 0x04004092 RID: 16530
	public global::GameObjectRef BloodSpray;

	// Token: 0x04004093 RID: 16531
	public bool DebugMode;

	// Token: 0x04004094 RID: 16532
	public const global::BaseEntity.Flags MovingItems = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04004095 RID: 16533
	public const global::BaseEntity.Flags StandardMount = global::BaseEntity.Flags.Reserved2;

	// Token: 0x04004096 RID: 16534
	public const global::BaseEntity.Flags BarrelMount = global::BaseEntity.Flags.Reserved3;

	// Token: 0x04004097 RID: 16535
	public Transform RaycastOriginPoint;

	// Token: 0x04004098 RID: 16536
	private Action queueScanAction;

	// Token: 0x04004099 RID: 16537
	private HashSet<global::Hopper.HopperMove> movingItems = new HashSet<global::Hopper.HopperMove>();

	// Token: 0x0400409A RID: 16538
	private global::BaseEntity _cachedParent;

	// Token: 0x0400409B RID: 16539
	private global::ItemContainer cachedContainer;

	// Token: 0x0400409C RID: 16540
	private Predicate<global::Hopper.HopperMove> cachedCheckNull;

	// Token: 0x0400409D RID: 16541
	private Predicate<global::Hopper.HopperMove> cachedRemove;

	// Token: 0x0400409E RID: 16542
	private global::Hopper.IHopperTarget matchCheck;

	// Token: 0x0400409F RID: 16543
	public static global::Hopper.HopperAnimationWorkQueue WorkQueue = new global::Hopper.HopperAnimationWorkQueue();

	// Token: 0x02000A22 RID: 2594
	public enum MountType
	{
		// Token: 0x040040A1 RID: 16545
		Flat,
		// Token: 0x040040A2 RID: 16546
		Barrel
	}

	// Token: 0x02000A23 RID: 2595
	private struct HopperMove : IEqualityComparer<global::Hopper.HopperMove>
	{
		// Token: 0x060052B1 RID: 21169 RVA: 0x001DA02C File Offset: 0x001D822C
		public bool Equals(global::Hopper.HopperMove x, global::Hopper.HopperMove y)
		{
			return object.Equals(x.Target, y.Target);
		}

		// Token: 0x060052B2 RID: 21170 RVA: 0x001DA040 File Offset: 0x001D8240
		public int GetHashCode(global::Hopper.HopperMove obj)
		{
			return HashCode.Combine<global::Hopper.IHopperTarget>(obj.Target);
		}

		// Token: 0x040040A3 RID: 16547
		public global::Hopper.IHopperTarget Target;

		// Token: 0x040040A4 RID: 16548
		public TimeSince Duration;
	}

	// Token: 0x02000A24 RID: 2596
	[BurstCompile]
	private struct FillRaycastJob : IJobParallelFor
	{
		// Token: 0x060052B3 RID: 21171 RVA: 0x001DA050 File Offset: 0x001D8250
		public void Execute(int index)
		{
			Vector3 vector = this.points[index];
			if (vector == Vector3.zero)
			{
				return;
			}
			this.commands[index] = new RaycastCommand(vector, (this.originPoint - vector).normalized, Vector3.Distance(vector, this.originPoint), this.layerMask, 1);
		}

		// Token: 0x040040A5 RID: 16549
		[global::ReadOnly]
		public NativeArray<Vector3> points;

		// Token: 0x040040A6 RID: 16550
		public NativeArray<RaycastCommand> commands;

		// Token: 0x040040A7 RID: 16551
		public Vector3 originPoint;

		// Token: 0x040040A8 RID: 16552
		public int layerMask;
	}

	// Token: 0x02000A25 RID: 2597
	public class HopperAnimationWorkQueue : PersistentObjectWorkQueue<global::Hopper>
	{
		// Token: 0x060052B4 RID: 21172 RVA: 0x001DA0B4 File Offset: 0x001D82B4
		protected override void RunJob(global::Hopper entity)
		{
			entity.MovingItemsTick();
		}
	}

	// Token: 0x02000A26 RID: 2598
	public interface IHopperTarget
	{
		// Token: 0x060052B6 RID: 21174
		void PrepareForHopper();

		// Token: 0x060052B7 RID: 21175
		void HopperCancelled();

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060052B8 RID: 21176
		global::BaseEntity ToEntity { get; }

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060052B9 RID: 21177
		Rigidbody Rigidbody { get; }

		// Token: 0x060052BA RID: 21178
		void TransferAllItemsToContainer(global::ItemContainer itemContainer, Vector3 fallbackWorldPos);

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060052BB RID: 21179
		int NumberOfItemsToTransfer { get; }

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060052BC RID: 21180
		float EndPositionToleranceMultiplier { get; }
	}
}
