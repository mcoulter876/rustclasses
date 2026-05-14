using System;
using UnityEngine;

// Token: 0x020005EF RID: 1519
public class SocketMod_PhysicMaterial : global::SocketMod
{
	// Token: 0x06003FCB RID: 16331 RVA: 0x00181CB0 File Offset: 0x0017FEB0
	public override bool DoCheck(global::Construction.Placement place)
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(place.position + place.rotation.eulerAngles.normalized * 0.5f, -place.rotation.eulerAngles.normalized, out raycastHit, 1f, 161546240, QueryTriggerInteraction.Ignore))
		{
			this.foundMaterial = raycastHit.collider.GetMaterialAt(raycastHit.point);
			PhysicMaterial[] validMaterials = this.ValidMaterials;
			for (int i = 0; i < validMaterials.Length; i++)
			{
				if (validMaterials[i] == this.foundMaterial)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x04002C2F RID: 11311
	public PhysicMaterial[] ValidMaterials;

	// Token: 0x04002C30 RID: 11312
	private PhysicMaterial foundMaterial;
}
