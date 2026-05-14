using System;
using Facepunch;
using ProtoBuf;
using Rust;
using UnityEngine;

// Token: 0x02000B43 RID: 2883
public class Spawnable : MonoBehaviour, IServerComponent
{
	// Token: 0x060056E9 RID: 22249 RVA: 0x001EDBFC File Offset: 0x001EBDFC
	protected void OnEnable()
	{
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		this.Add();
	}

	// Token: 0x060056EA RID: 22250 RVA: 0x001EDC0C File Offset: 0x001EBE0C
	protected void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		if (Rust.Application.isLoadingSave)
		{
			return;
		}
		this.Remove();
	}

	// Token: 0x060056EB RID: 22251 RVA: 0x001EDC24 File Offset: 0x001EBE24
	private void Add()
	{
		this.SpawnPosition = base.transform.position;
		this.SpawnRotation = base.transform.rotation;
		if (SingletonComponent<global::SpawnHandler>.Instance)
		{
			if (this.Population != null)
			{
				SingletonComponent<global::SpawnHandler>.Instance.AddInstance(this);
				return;
			}
			if (Rust.Application.isLoading && !Rust.Application.isLoadingSave)
			{
				global::BaseEntity component = base.GetComponent<global::BaseEntity>();
				if (component != null && component.enableSaving && !component.syncPosition)
				{
					SingletonComponent<global::SpawnHandler>.Instance.AddRespawn(new global::SpawnIndividual(component.prefabID, this.SpawnPosition, this.SpawnRotation));
				}
			}
		}
	}

	// Token: 0x060056EC RID: 22252 RVA: 0x001EDCC8 File Offset: 0x001EBEC8
	private void Remove()
	{
		if (SingletonComponent<global::SpawnHandler>.Instance && this.Population != null)
		{
			SingletonComponent<global::SpawnHandler>.Instance.RemoveInstance(this);
		}
	}

	// Token: 0x060056ED RID: 22253 RVA: 0x001EDCF0 File Offset: 0x001EBEF0
	internal void Save(global::BaseNetworkable.SaveInfo info)
	{
		if (this.Population == null)
		{
			return;
		}
		info.msg.spawnable = Pool.Get<ProtoBuf.Spawnable>();
		info.msg.spawnable.population = this.Population.FilenameStringId;
	}

	// Token: 0x060056EE RID: 22254 RVA: 0x001EDD2C File Offset: 0x001EBF2C
	internal void Load(global::BaseNetworkable.LoadInfo info)
	{
		if (info.msg.spawnable != null)
		{
			this.Population = FileSystem.Load<global::SpawnPopulationBase>(global::StringPool.Get(info.msg.spawnable.population), true);
		}
		this.Add();
	}

	// Token: 0x060056EF RID: 22255 RVA: 0x001EDD64 File Offset: 0x001EBF64
	protected void OnValidate()
	{
		this.Population = null;
	}

	// Token: 0x04004514 RID: 17684
	[ReadOnly]
	public global::SpawnPopulationBase Population;

	// Token: 0x04004515 RID: 17685
	[SerializeField]
	private bool ForceSpawnOnly;

	// Token: 0x04004516 RID: 17686
	[SerializeField]
	private string ForceSpawnInfoMessage = string.Empty;

	// Token: 0x04004517 RID: 17687
	internal bool SpawnIndividual;

	// Token: 0x04004518 RID: 17688
	internal Vector3 SpawnPosition;

	// Token: 0x04004519 RID: 17689
	internal Quaternion SpawnRotation;
}
