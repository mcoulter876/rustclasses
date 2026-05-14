using System;
using UnityEngine;

// Token: 0x02000B9B RID: 2971
public class TriggerRagdollRelocate : global::TriggerBase
{
	// Token: 0x060058DD RID: 22749 RVA: 0x001F6FE4 File Offset: 0x001F51E4
	internal override void OnObjectAdded(GameObject obj, Collider col)
	{
		base.OnObjectAdded(obj, col);
		global::BaseEntity baseEntity = obj.transform.ToBaseEntity(false);
		if (baseEntity != null && baseEntity.isServer)
		{
			this.RepositionTransform(baseEntity.transform);
		}
		global::Ragdoll componentInParent = obj.GetComponentInParent<global::Ragdoll>();
		if (componentInParent != null)
		{
			this.RepositionTransform(componentInParent.transform);
			foreach (Rigidbody rigidbody in componentInParent.rigidbodies)
			{
				if (rigidbody.transform.position.y < base.transform.position.y)
				{
					this.RepositionTransform(rigidbody.transform);
				}
			}
		}
	}

	// Token: 0x060058DE RID: 22750 RVA: 0x001F70AC File Offset: 0x001F52AC
	private void RepositionTransform(Transform t)
	{
		Vector3 position = this.targetLocation.InverseTransformPoint(t.position);
		position.y = 0f;
		position = this.targetLocation.TransformPoint(position);
		t.position = position;
	}

	// Token: 0x04004691 RID: 18065
	public Transform targetLocation;
}
