using System;
using UnityEngine;

// Token: 0x02000B56 RID: 2902
public class RadialSpawnPoint : global::BaseSpawnPoint
{
	// Token: 0x06005754 RID: 22356 RVA: 0x001EF518 File Offset: 0x001ED718
	public Quaternion GetRandomRotation()
	{
		return Quaternion.Euler(this.xRotationEnabled ? UnityEngine.Random.Range(this.xRotationMin, this.xRotationMax) : 0f, this.yRotationEnabled ? UnityEngine.Random.Range(this.yRotationMin, this.yRotationMax) : 0f, this.zRotationEnabled ? UnityEngine.Random.Range(this.zRotationMin, this.zRotationMax) : 0f);
	}

	// Token: 0x06005755 RID: 22357 RVA: 0x001EF58C File Offset: 0x001ED78C
	public override void GetLocation(out Vector3 pos, out Quaternion rot)
	{
		Vector2 vector = UnityEngine.Random.insideUnitCircle * this.radius;
		pos = base.transform.position + new Vector3(vector.x, 0f, vector.y);
		rot = this.GetRandomRotation();
		base.DropToGround(ref pos, ref rot);
		if (this.randomYAxisOffsetEnabled)
		{
			pos.y += UnityEngine.Random.Range(this.yAxisOffsetMin, this.yAxisOffsetMax);
		}
	}

	// Token: 0x06005756 RID: 22358 RVA: 0x001EF610 File Offset: 0x001ED810
	public override bool HasPlayersIntersecting()
	{
		return global::BaseNetworkable.HasCloseConnections(base.transform.position, this.radius + this.playerCheckMargin);
	}

	// Token: 0x06005757 RID: 22359 RVA: 0x001EF630 File Offset: 0x001ED830
	public override void ObjectSpawned(global::SpawnPointInstance instance)
	{
	}

	// Token: 0x06005758 RID: 22360 RVA: 0x001EF634 File Offset: 0x001ED834
	public override void ObjectRetired(global::SpawnPointInstance instance)
	{
	}

	// Token: 0x04004565 RID: 17765
	[SerializeField]
	[Header("Position Settings")]
	[Tooltip("Circle to spawn within")]
	public float radius = 10f;

	// Token: 0x04004566 RID: 17766
	[SerializeField]
	private bool randomYAxisOffsetEnabled;

	// Token: 0x04004567 RID: 17767
	[SerializeField]
	private float yAxisOffsetMin;

	// Token: 0x04004568 RID: 17768
	[SerializeField]
	private float yAxisOffsetMax;

	// Token: 0x04004569 RID: 17769
	[Header("Random Rotation Settings")]
	[SerializeField]
	private bool xRotationEnabled;

	// Token: 0x0400456A RID: 17770
	[Range(-180f, 180f)]
	[SerializeField]
	private float xRotationMin = -180f;

	// Token: 0x0400456B RID: 17771
	[Range(-180f, 180f)]
	[SerializeField]
	private float xRotationMax = 180f;

	// Token: 0x0400456C RID: 17772
	[SerializeField]
	private bool yRotationEnabled = true;

	// Token: 0x0400456D RID: 17773
	[SerializeField]
	[Range(-180f, 180f)]
	private float yRotationMin = -180f;

	// Token: 0x0400456E RID: 17774
	[SerializeField]
	[Range(-180f, 180f)]
	private float yRotationMax = 180f;

	// Token: 0x0400456F RID: 17775
	[SerializeField]
	private bool zRotationEnabled;

	// Token: 0x04004570 RID: 17776
	[SerializeField]
	[Range(-180f, 180f)]
	private float zRotationMin = -180f;

	// Token: 0x04004571 RID: 17777
	[SerializeField]
	[Range(-180f, 180f)]
	private float zRotationMax = 180f;
}
