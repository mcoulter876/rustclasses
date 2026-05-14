using System;
using System.Collections.Generic;
using Facepunch;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000911 RID: 2321
public class VineSwingingTree : global::TreeEntity
{
	// Token: 0x06004D23 RID: 19747 RVA: 0x001BFC0C File Offset: 0x001BDE0C
	public global::VineMountable GetSpawnedVine(global::VineLaunchPoint point)
	{
		int index = point.Index();
		this.EnsureVineArrayLength(index);
		return this.SpawnedVines[index].Get(base.isServer);
	}

	// Token: 0x06004D24 RID: 19748 RVA: 0x001BFC44 File Offset: 0x001BDE44
	private void EnsureVineArrayLength(int index)
	{
		if (this.SpawnedVines.Count <= index)
		{
			while (this.SpawnedVines.Count <= index)
			{
				this.SpawnedVines.Add(default(global::EntityRef<global::VineMountable>));
			}
		}
	}

	// Token: 0x06004D25 RID: 19749 RVA: 0x001BFC84 File Offset: 0x001BDE84
	public void SetSpawnedVine(global::VineLaunchPoint point, global::VineMountable vine)
	{
		int index = point.Index();
		this.EnsureVineArrayLength(index);
		global::EntityRef<global::VineMountable> value = default(global::EntityRef<global::VineMountable>);
		value.Set(vine);
		this.SpawnedVines[index] = value;
	}

	// Token: 0x06004D26 RID: 19750 RVA: 0x001BFCBC File Offset: 0x001BDEBC
	public Vector3 GetVineSpawnPos(List<global::VineLaunchPoint> possibleDestinations)
	{
		if (possibleDestinations.Count == 0)
		{
			return Vector3.zero;
		}
		Vector3 vector = Vector3.zero;
		foreach (global::VineLaunchPoint vineLaunchPoint in possibleDestinations)
		{
			vector += vineLaunchPoint.transform.position;
		}
		vector /= (float)possibleDestinations.Count;
		Vector3 vector2 = base.transform.position + base.transform.up * this.VineSpawnHeight;
		vector = vector.WithY(vector2.y);
		Vector3 normalized = (vector - vector2).normalized;
		return vector2 + normalized * this.VineSpawnRadius;
	}

	// Token: 0x06004D27 RID: 19751 RVA: 0x001BFD90 File Offset: 0x001BDF90
	public override void InitShared()
	{
		base.InitShared();
		foreach (GameObject gameObject in this.BranchRoots)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(true);
			}
		}
		if (this.StumpCollider != null)
		{
			this.StumpCollider.enabled = false;
		}
	}

	// Token: 0x06004D28 RID: 19752 RVA: 0x001BFDE8 File Offset: 0x001BDFE8
	public void RefreshVineState()
	{
		if (Rust.Application.isLoading)
		{
			base.Invoke(new Action(this.RefreshVineState), 0.25f);
			return;
		}
		global::VineLaunchPoint[] launchPoints = this.LaunchPoints;
		for (int i = 0; i < launchPoints.Length; i++)
		{
			launchPoints[i].SpawnVineIfPossible(this);
		}
	}

	// Token: 0x06004D29 RID: 19753 RVA: 0x001BFE34 File Offset: 0x001BE034
	public override void PostMapEntitySpawn()
	{
		base.PostMapEntitySpawn();
		this.RefreshVineState();
	}

	// Token: 0x06004D2A RID: 19754 RVA: 0x001BFE44 File Offset: 0x001BE044
	public override void ServerInit()
	{
		base.ServerInit();
		global::VineLaunchPoint[] launchPoints = this.LaunchPoints;
		for (int i = 0; i < launchPoints.Length; i++)
		{
			launchPoints[i].ServerInit();
		}
		base.Invoke(new Action(this.RefreshVineState), 0.25f);
	}

	// Token: 0x06004D2B RID: 19755 RVA: 0x001BFE8C File Offset: 0x001BE08C
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		foreach (global::VineLaunchPoint vineLaunchPoint in this.LaunchPoints)
		{
			if (vineLaunchPoint != null)
			{
				vineLaunchPoint.DoServerDestroy();
			}
		}
		if (this.StumpPrefab.isValid)
		{
			global::VineSwingingTreeStump vineSwingingTreeStump = base.gameManager.CreateEntity(this.StumpPrefab.resourcePath, base.transform.position, base.transform.rotation, true) as global::VineSwingingTreeStump;
			vineSwingingTreeStump.InitializeTree(this);
			vineSwingingTreeStump.Spawn();
		}
	}

	// Token: 0x06004D2C RID: 19756 RVA: 0x001BFF14 File Offset: 0x001BE114
	public void NotifyNearbyTreesSpawned()
	{
		using (PooledList<global::VineSwingingTree> pooledList = Pool.Get<PooledList<global::VineSwingingTree>>())
		{
			global::Vis.Entities<global::VineSwingingTree>(base.transform.position, 64f, pooledList, 1073741824, QueryTriggerInteraction.Collide);
			foreach (global::VineSwingingTree vineSwingingTree in pooledList)
			{
				if (!vineSwingingTree.isClient && !(vineSwingingTree == this))
				{
					vineSwingingTree.RefreshVineState();
				}
			}
		}
	}

	// Token: 0x06004D2D RID: 19757 RVA: 0x001BFFAC File Offset: 0x001BE1AC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.vineTree = Pool.Get<VineTree>();
		info.msg.vineTree.spawnedVines = Pool.Get<List<NetworkableId>>();
		foreach (global::EntityRef<global::VineMountable> entityRef in this.SpawnedVines)
		{
			info.msg.vineTree.spawnedVines.Add(entityRef.uid);
		}
	}

	// Token: 0x06004D2E RID: 19758 RVA: 0x001C0040 File Offset: 0x001BE240
	protected override void OnFallServer()
	{
		base.OnFallServer();
		this.ToggleClimbColliders(false);
		foreach (GameObject gameObject in this.BranchRoots)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
		}
		using (PooledList<Collider> pooledList = Pool.Get<PooledList<Collider>>())
		{
			base.GetComponentsInChildren<Collider>(pooledList);
			foreach (Collider collider in pooledList)
			{
				if (!collider.isTrigger)
				{
					collider.enabled = false;
				}
			}
			global::VineLaunchPoint[] launchPoints = this.LaunchPoints;
			for (int i = 0; i < launchPoints.Length; i++)
			{
				launchPoints[i].DoServerDestroy();
			}
			if (this.StumpCollider != null)
			{
				this.StumpCollider.enabled = true;
			}
		}
	}

	// Token: 0x06004D2F RID: 19759 RVA: 0x001C0130 File Offset: 0x001BE330
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		if (info.InitiatorPlayer == null || base.isClient)
		{
			return;
		}
		using (PooledList<global::VineMountable> pooledList = Pool.Get<PooledList<global::VineMountable>>())
		{
			global::VineMountable.pointGrid.Query(base.transform.position.x, base.transform.position.z, 10f, pooledList);
			foreach (global::VineMountable vineMountable in pooledList)
			{
				if (!vineMountable.IsOn())
				{
					global::VineLaunchPoint vineLaunchPoint = vineMountable.currentLocation.Get(true);
					if (vineLaunchPoint != null && vineLaunchPoint.ParentTree == this && vineMountable.AttackedByPlayer(info.InitiatorPlayer))
					{
						break;
					}
				}
			}
		}
	}

	// Token: 0x06004D30 RID: 19760 RVA: 0x001C0220 File Offset: 0x001BE420
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		if (info.msg.vineTree != null && info.msg.vineTree.spawnedVines != null)
		{
			this.SpawnedVines.Clear();
			foreach (NetworkableId uid in info.msg.vineTree.spawnedVines)
			{
				this.SpawnedVines.Add(new global::EntityRef<global::VineMountable>(uid));
			}
		}
	}

	// Token: 0x06004D31 RID: 19761 RVA: 0x001C02B8 File Offset: 0x001BE4B8
	private void ToggleClimbColliders(bool state)
	{
		foreach (Collider collider in this.ClimbColliders)
		{
			if (collider != null)
			{
				collider.gameObject.SetActive(state);
			}
		}
	}

	// Token: 0x04003A63 RID: 14947
	public global::GameObjectRef StumpPrefab;

	// Token: 0x04003A64 RID: 14948
	public MeshRenderer[] BranchRenderers;

	// Token: 0x04003A65 RID: 14949
	public GameObject[] BranchRoots;

	// Token: 0x04003A66 RID: 14950
	public MeshRenderer BranchHighlightRenderer;

	// Token: 0x04003A67 RID: 14951
	public float VineSpawnHeight = 15f;

	// Token: 0x04003A68 RID: 14952
	public float VineSpawnRadius = 5f;

	// Token: 0x04003A69 RID: 14953
	public global::VineLaunchPoint[] LaunchPoints;

	// Token: 0x04003A6A RID: 14954
	public Collider[] ClimbColliders;

	// Token: 0x04003A6B RID: 14955
	public Collider StumpCollider;

	// Token: 0x04003A6C RID: 14956
	public List<global::EntityRef<global::VineMountable>> SpawnedVines = new List<global::EntityRef<global::VineMountable>>();
}
