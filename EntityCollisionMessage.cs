using System;
using UnityEngine;

// Token: 0x020007F7 RID: 2039
public class EntityCollisionMessage : global::EntityComponent<global::BaseEntity>
{
	// Token: 0x060047E6 RID: 18406 RVA: 0x001A87E4 File Offset: 0x001A69E4
	private void OnCollisionEnter(Collision collision)
	{
		if (base.baseEntity == null)
		{
			return;
		}
		if (base.baseEntity.IsDestroyed)
		{
			return;
		}
		global::BaseEntity baseEntity = collision.GetEntity();
		if (baseEntity == base.baseEntity)
		{
			return;
		}
		if (baseEntity != null)
		{
			if (baseEntity.IsDestroyed)
			{
				return;
			}
			if (base.baseEntity.isServer)
			{
				baseEntity = baseEntity.ToServer<global::BaseEntity>();
			}
		}
		base.baseEntity.OnCollision(collision, baseEntity);
	}
}
