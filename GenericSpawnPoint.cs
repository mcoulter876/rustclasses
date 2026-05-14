using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x02000B4F RID: 2895
public class GenericSpawnPoint : global::BaseSpawnPoint
{
	// Token: 0x0600572F RID: 22319 RVA: 0x001EECC4 File Offset: 0x001ECEC4
	public Quaternion GetRandomRotation()
	{
		if (!this.randomRot)
		{
			return Quaternion.identity;
		}
		int maxExclusive = Mathf.FloorToInt(360f / this.randomRotSnapDegrees);
		int num = UnityEngine.Random.Range(0, maxExclusive);
		return Quaternion.Euler(0f, (float)num * this.randomRotSnapDegrees, 0f);
	}

	// Token: 0x06005730 RID: 22320 RVA: 0x001EED14 File Offset: 0x001ECF14
	public override void GetLocation(out Vector3 pos, out Quaternion rot)
	{
		pos = base.transform.position;
		if (this.randomRot)
		{
			rot = base.transform.rotation * this.GetRandomRotation();
		}
		else
		{
			rot = base.transform.rotation;
		}
		if (this.dropToGround)
		{
			base.DropToGround(ref pos, ref rot);
		}
	}

	// Token: 0x06005731 RID: 22321 RVA: 0x001EED7C File Offset: 0x001ECF7C
	public override void ObjectSpawned(global::SpawnPointInstance instance)
	{
		if (this.spawnEffect.isValid)
		{
			global::Effect.server.Run(this.spawnEffect.resourcePath, instance.GetComponent<global::BaseEntity>(), 0U, Vector3.zero, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		this.OnObjectSpawnedEvent.Invoke();
		base.SetSpawningActive(false);
	}

	// Token: 0x06005732 RID: 22322 RVA: 0x001EEDD0 File Offset: 0x001ECFD0
	public override void ObjectRetired(global::SpawnPointInstance instance)
	{
		this.OnObjectRetiredEvent.Invoke();
		base.SetSpawningActive(true);
	}

	// Token: 0x04004546 RID: 17734
	public bool dropToGround = true;

	// Token: 0x04004547 RID: 17735
	public bool randomRot;

	// Token: 0x04004548 RID: 17736
	[Range(1f, 180f)]
	public float randomRotSnapDegrees = 1f;

	// Token: 0x04004549 RID: 17737
	public global::GameObjectRef spawnEffect;

	// Token: 0x0400454A RID: 17738
	public UnityEvent OnObjectSpawnedEvent = new UnityEvent();

	// Token: 0x0400454B RID: 17739
	public UnityEvent OnObjectRetiredEvent = new UnityEvent();
}
