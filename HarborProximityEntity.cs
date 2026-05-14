using System;
using UnityEngine;

// Token: 0x02000CDD RID: 3293
public class HarborProximityEntity : global::BaseEntity
{
	// Token: 0x06005E02 RID: 24066 RVA: 0x0021460C File Offset: 0x0021280C
	public override void ServerInit()
	{
		base.ServerInit();
		global::HarborProximityEntity.harborEntities.Add(this);
	}

	// Token: 0x06005E03 RID: 24067 RVA: 0x00214620 File Offset: 0x00212820
	internal override void DoServerDestroy()
	{
		base.DoServerDestroy();
		global::HarborProximityEntity.harborEntities.Remove(this);
	}

	// Token: 0x06005E04 RID: 24068 RVA: 0x00214634 File Offset: 0x00212834
	public static global::HarborProximityEntity GetEntity(Vector3 worldPos)
	{
		foreach (global::HarborProximityEntity harborProximityEntity in global::HarborProximityEntity.harborEntities)
		{
			if (Vector3.Distance(harborProximityEntity.transform.position.WithY(worldPos.y), worldPos) < 3f)
			{
				return harborProximityEntity;
			}
		}
		return null;
	}

	// Token: 0x06005E05 RID: 24069 RVA: 0x002146AC File Offset: 0x002128AC
	public void NotifyStart()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, true, false, true);
	}

	// Token: 0x06005E06 RID: 24070 RVA: 0x002146BC File Offset: 0x002128BC
	public void NotifyEnd()
	{
		base.SetFlag(global::BaseEntity.Flags.Reserved1, false, false, true);
	}

	// Token: 0x06005E07 RID: 24071 RVA: 0x002146CC File Offset: 0x002128CC
	public override bool SupportsChildDeployables()
	{
		return this.SupportChildDeployables;
	}

	// Token: 0x04004CC3 RID: 19651
	public bool SupportChildDeployables;

	// Token: 0x04004CC4 RID: 19652
	public const global::BaseEntity.Flags IsMoving = global::BaseEntity.Flags.Reserved1;

	// Token: 0x04004CC5 RID: 19653
	private static ListHashSet<global::HarborProximityEntity> harborEntities = new ListHashSet<global::HarborProximityEntity>();
}
