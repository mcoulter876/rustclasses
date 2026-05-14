using System;
using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace Prefabs.Misc
{
	// Token: 0x020014D0 RID: 5328
	public class GhostShip : global::JunkPileWater, global::IDeepSeaSpawner
	{
		// Token: 0x060077A5 RID: 30629 RVA: 0x002A24E0 File Offset: 0x002A06E0
		protected override void StartTimeout()
		{
		}

		// Token: 0x060077A6 RID: 30630 RVA: 0x002A24E4 File Offset: 0x002A06E4
		public override void ServerInit()
		{
			base.ServerInit();
			global::DeepSeaManager.ServerGhostShips.Add(this);
			if (this.mapMarkerPrefab.isValid)
			{
				this.spawnedMapMarker = base.gameManager.CreateEntity(this.mapMarkerPrefab.resourcePath, base.transform.position, base.transform.rotation, true);
				this.spawnedMapMarker.Spawn();
			}
			NavMeshSurface componentInChildren = base.GetComponentInChildren<NavMeshSurface>();
			if (componentInChildren && componentInChildren.navMeshData != null)
			{
				Vector3 position = base.transform.position;
				Quaternion rotation = base.transform.rotation;
				this.navMeshInst = NavMesh.AddNavMeshData(componentInChildren.navMeshData, position, rotation);
				this.navMeshInst.owner = this;
				this.navMeshTransf = Matrix4x4.TRS(position, rotation, Vector3.one);
				if (SingletonComponent<global::DynamicNavMesh>.Instance != null)
				{
					SingletonComponent<global::DynamicNavMesh>.Instance.IgnoreRoots.Add(base.transform);
				}
			}
			if (this._spawnGroups.IsEmpty<global::SpawnGroup>())
			{
				this.GetAllSpawnGroups();
			}
		}

		// Token: 0x060077A7 RID: 30631 RVA: 0x002A25EC File Offset: 0x002A07EC
		internal override void DoServerDestroy()
		{
			base.DoServerDestroy();
			global::DeepSeaManager.ServerGhostShips.Remove(this);
			if (this.navMeshInst.valid)
			{
				NavMesh.RemoveNavMeshData(this.navMeshInst);
			}
			if (SingletonComponent<global::DynamicNavMesh>.Instance != null)
			{
				SingletonComponent<global::DynamicNavMesh>.Instance.IgnoreRoots.Remove(base.transform);
			}
			if (this.spawnedMapMarker != null)
			{
				this.spawnedMapMarker.Kill(global::BaseNetworkable.DestroyMode.None);
			}
			this.spawnedMapMarker = null;
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x060077A8 RID: 30632 RVA: 0x002A2668 File Offset: 0x002A0868
		public override Matrix4x4 WorldToNavMeshSpace
		{
			get
			{
				if (!this.navMeshInst.valid)
				{
					return base.WorldToNavMeshSpace;
				}
				return this.navMeshTransf * base.transform.worldToLocalMatrix;
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x060077A9 RID: 30633 RVA: 0x002A2694 File Offset: 0x002A0894
		public override Matrix4x4 NavMeshToWorldSpace
		{
			get
			{
				if (!this.navMeshInst.valid)
				{
					return base.WorldToNavMeshSpace;
				}
				return base.transform.localToWorldMatrix * this.navMeshTransf.inverse;
			}
		}

		// Token: 0x060077AA RID: 30634 RVA: 0x002A26C8 File Offset: 0x002A08C8
		public void SpawnHackableLockedCrate()
		{
			if (this.crateSpawnPoints == null)
			{
				return;
			}
			Transform random = this.crateSpawnPoints.GetRandom<Transform>();
			if (random == null)
			{
				return;
			}
			global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.hackableLockedCratePrefab.resourcePath, random.position, random.rotation, true);
			baseEntity.Spawn();
			baseEntity.SetParent(this, true, false);
		}

		// Token: 0x060077AB RID: 30635 RVA: 0x002A2724 File Offset: 0x002A0924
		public override void OnEntityMessage(global::BaseEntity from, string msg)
		{
			if (from is global::HackableLockedCrate && msg == "HackingStarted")
			{
				this.boatGroupSpawner.SpawnBoatGroup(global::BoatAI.AILoadMode.KillBoat);
			}
		}

		// Token: 0x060077AC RID: 30636 RVA: 0x002A2748 File Offset: 0x002A0948
		public override bool ShouldJunkpileBeDestroyedBy(global::PlayerBoat boat)
		{
			return false;
		}

		// Token: 0x060077AD RID: 30637 RVA: 0x002A274C File Offset: 0x002A094C
		public IEnumerator TriggerSpawnGroups()
		{
			foreach (global::SpawnGroup spawnGroup in this._spawnGroups)
			{
				if (!spawnGroup.HasSpawnedAny() || !spawnGroup.wantsInitialSpawn)
				{
					spawnGroup.Fill();
					yield return null;
				}
			}
			global::SpawnGroup[] array = null;
			yield break;
		}

		// Token: 0x060077AE RID: 30638 RVA: 0x002A275C File Offset: 0x002A095C
		public void GetAllSpawnGroups()
		{
			this._spawnGroups = base.GetComponentsInChildren<global::SpawnGroup>();
		}

		// Token: 0x060077AF RID: 30639 RVA: 0x002A276C File Offset: 0x002A096C
		public override bool ShouldChildrenInheritNetworkGroup()
		{
			return false;
		}

		// Token: 0x060077B0 RID: 30640 RVA: 0x002A2770 File Offset: 0x002A0970
		private void OnDrawGizmos()
		{
			if (this.crateSpawnPoints == null)
			{
				return;
			}
			foreach (Transform transform in this.crateSpawnPoints)
			{
				if (!(transform == null))
				{
					Gizmos.color = Color.yellow;
					Gizmos.DrawSphere(transform.position, 0.1f);
				}
			}
		}

		// Token: 0x0400723E RID: 29246
		public global::GameObjectRef hackableLockedCratePrefab;

		// Token: 0x0400723F RID: 29247
		public Transform[] crateSpawnPoints;

		// Token: 0x04007240 RID: 29248
		public global::GameObjectRef mapMarkerPrefab;

		// Token: 0x04007241 RID: 29249
		public global::BoatGroupSpawner boatGroupSpawner;

		// Token: 0x04007242 RID: 29250
		private global::SpawnGroup[] _spawnGroups = new global::SpawnGroup[0];

		// Token: 0x04007243 RID: 29251
		private global::BaseEntity spawnedMapMarker;

		// Token: 0x04007244 RID: 29252
		private NavMeshDataInstance navMeshInst;

		// Token: 0x04007245 RID: 29253
		private Matrix4x4 navMeshTransf;
	}
}
