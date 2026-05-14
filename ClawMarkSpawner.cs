using System;
using System.Collections.Generic;
using ConVar;
using Facepunch;
using UnityEngine;

namespace Rust.Ai.Gen2
{
	// Token: 0x02001893 RID: 6291
	public class ClawMarkSpawner : global::EntityComponent<global::BaseEntity>, IServerComponent
	{
		// Token: 0x06009160 RID: 37216 RVA: 0x0033B5A0 File Offset: 0x003397A0
		[ServerVar]
		public static void ShowClawMarks(ConsoleSystem.Arg arg)
		{
			bool @bool = arg.GetBool(0, !ClawMarkSpawner.showClawMarks);
			if (@bool == ClawMarkSpawner.showClawMarks)
			{
				arg.ReplyWith("Claw marks are already " + (ClawMarkSpawner.showClawMarks ? "visible" : "hidden") + ".");
				return;
			}
			ClawMarkSpawner.showClawMarks = @bool;
			BaseNPC2[] array;
			if (ClawMarkSpawner.showClawMarks)
			{
				array = global::BaseEntity.Util.FindAll<BaseNPC2>();
				for (int i = 0; i < array.Length; i++)
				{
					ClawMarkSpawner component = array[i].GetComponent<ClawMarkSpawner>();
					if (component != null)
					{
						component.SpawnClawMarks();
					}
				}
				arg.ReplyWith("Claw marks are now visible.");
				return;
			}
			array = global::BaseEntity.Util.FindAll<BaseNPC2>();
			for (int i = 0; i < array.Length; i++)
			{
				ClawMarkSpawner component2 = array[i].GetComponent<ClawMarkSpawner>();
				if (component2 != null)
				{
					component2.ClearClawMarks();
				}
			}
			arg.ReplyWith("Claw marks are now hidden.");
		}

		// Token: 0x06009161 RID: 37217 RVA: 0x0033B670 File Offset: 0x00339870
		public override void InitShared()
		{
			base.UpdateBaseEntity();
			if (ClawMarkSpawner.showClawMarks)
			{
				this.SpawnClawMarks();
			}
		}

		// Token: 0x06009162 RID: 37218 RVA: 0x0033B688 File Offset: 0x00339888
		public override void DestroyShared()
		{
			this.ClearClawMarks();
		}

		// Token: 0x06009163 RID: 37219 RVA: 0x0033B690 File Offset: 0x00339890
		private void SpawnClawMarks()
		{
			if (!base.baseEntity.isServer)
			{
				return;
			}
			if (ConVar.AI.logIssues && this.clawMarks.Count > 0)
			{
				Debug.LogWarning(string.Format("Claw marks already spawned for {0}.", base.baseEntity));
				return;
			}
			using (PooledList<global::TreeEntity> pooledList = Facepunch.Pool.Get<PooledList<global::TreeEntity>>())
			{
				global::BaseEntity.Query.Server.GetInSphere<global::TreeEntity>(base.baseEntity.transform.position, this.radius, pooledList, global::BaseEntity.Query.DistanceCheckType.OnlyCenter);
				this.clawMarks.Capacity = pooledList.Count;
				foreach (global::TreeEntity treeEntity in pooledList)
				{
					if (UnityEngine.Random.value <= this.ratioOfTreesMarked && !(treeEntity.serverCollider == null))
					{
						float num = Mathf.Min(treeEntity.bounds.extents.x, treeEntity.bounds.extents.z);
						if (num >= this.minTreeRadius)
						{
							Vector3 a = treeEntity.transform.position + Vector3.up * this.height;
							Vector3 forward = treeEntity.transform.forward;
							RaycastHit raycastHit;
							if (treeEntity.serverCollider.Raycast(new Ray(a - forward * num, forward), out raycastHit, num))
							{
								global::ClawMark clawMark = global::GameManager.server.CreateEntity(this.clawDecal.resourcePath, raycastHit.point, Quaternion.LookRotation(-raycastHit.normal), true) as global::ClawMark;
								if (clawMark == null)
								{
									if (ConVar.AI.logIssues)
									{
										Debug.LogWarning(string.Format("Failed to create claw mark for {0}.", base.baseEntity));
									}
								}
								else
								{
									this.clawMarks.Add(clawMark);
									clawMark.SetParent(treeEntity, true, false);
									clawMark.Spawn();
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06009164 RID: 37220 RVA: 0x0033B8A0 File Offset: 0x00339AA0
		private void ClearClawMarks()
		{
			if (!base.baseEntity.isServer)
			{
				return;
			}
			foreach (global::ClawMark clawMark in this.clawMarks)
			{
				clawMark.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			this.clawMarks.Clear();
		}

		// Token: 0x04008B3D RID: 35645
		public global::GameObjectRef clawDecal;

		// Token: 0x04008B3E RID: 35646
		public float radius = 130f;

		// Token: 0x04008B3F RID: 35647
		public float height = 1.8f;

		// Token: 0x04008B40 RID: 35648
		public float minTreeRadius = 1.4f;

		// Token: 0x04008B41 RID: 35649
		[Range(0f, 1f)]
		public float ratioOfTreesMarked = 0.5f;

		// Token: 0x04008B42 RID: 35650
		private static bool showClawMarks;

		// Token: 0x04008B43 RID: 35651
		private List<global::ClawMark> clawMarks = new List<global::ClawMark>();
	}
}
