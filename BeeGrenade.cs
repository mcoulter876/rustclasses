using System;
using UnityEngine;

// Token: 0x02000492 RID: 1170
public class BeeGrenade : global::TimedExplosive
{
	// Token: 0x06003978 RID: 14712 RVA: 0x00165794 File Offset: 0x00163994
	public override void Explode()
	{
		if (this.beeSwarmPrefab.isValid && !global::WaterLevel.Test(base.transform.position, true, true, this))
		{
			for (int i = 0; i < Mathf.Max(1, this.beeSwarmAmount); i++)
			{
				Vector3 vector = base.transform.position;
				if (this.beeSwarmAmount > 1)
				{
					Vector2 vector2 = UnityEngine.Random.insideUnitCircle * this.spawnRadius;
					Vector3 vector3 = base.transform.position + new Vector3(vector2.x, 0f, vector2.y);
					RaycastHit raycastHit;
					if (Physics.Linecast(base.transform.position, vector3, out raycastHit, -928830719))
					{
						Vector3 point = raycastHit.point;
						Vector3 normalized = (base.transform.position - point).normalized;
						vector = point + normalized * 1.5f;
					}
					else
					{
						Vector3 normalized2 = (base.transform.position - base.transform.position).normalized;
						vector = vector3;
						vector += normalized2 * 0.5f;
					}
				}
				RaycastHit raycastHit2;
				if (Physics.Raycast(new Ray(vector + Vector3.up * 0.5f, Vector3.down), out raycastHit2, 2f, -928830719))
				{
					vector.y = raycastHit2.point.y;
				}
				vector += Vector3.up * 1.5f;
				RaycastHit raycastHit3;
				if (Physics.Linecast(base.transform.position, vector, out raycastHit3, -928830719))
				{
					vector = raycastHit3.point;
				}
				if (this.creatorPlayer != null)
				{
					Vector3 normalized3 = (this.creatorPlayer.transform.position - base.transform.position).normalized;
					vector += normalized3;
				}
				global::BaseEntity baseEntity = global::GameManager.server.CreateEntity(this.beeSwarmPrefab.resourcePath, vector, Quaternion.identity, true);
				if (this.creatorPlayer != null)
				{
					baseEntity.OwnerID = this.creatorPlayer.userID;
					baseEntity.creatorEntity = this.creatorPlayer;
				}
				baseEntity.Spawn();
			}
		}
		base.Explode();
	}

	// Token: 0x06003979 RID: 14713 RVA: 0x001659EC File Offset: 0x00163BEC
	public void DelayedDestroy()
	{
		base.Kill(global::BaseNetworkable.DestroyMode.Gib);
	}

	// Token: 0x04002572 RID: 9586
	public global::GameObjectRef beeSwarmPrefab;

	// Token: 0x04002573 RID: 9587
	[Header("Spawning Settings")]
	public int beeSwarmAmount = 1;

	// Token: 0x04002574 RID: 9588
	public float spawnRadius = 2f;

	// Token: 0x04002575 RID: 9589
	private const int mask = -928830719;
}
