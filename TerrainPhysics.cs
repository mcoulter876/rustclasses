using System;
using UnityEngine;

// Token: 0x02000DEC RID: 3564
public class TerrainPhysics : global::TerrainExtension
{
	// Token: 0x060062E0 RID: 25312 RVA: 0x00230004 File Offset: 0x0022E204
	public override void Setup()
	{
		this.splat = this.terrain.GetComponent<global::TerrainSplatMap>();
		this.materials = this.config.GetPhysicMaterials();
	}

	// Token: 0x060062E1 RID: 25313 RVA: 0x00230028 File Offset: 0x0022E228
	public PhysicMaterial GetMaterial(Vector3 worldPos)
	{
		if (this.splat == null || this.materials.Length == 0)
		{
			return null;
		}
		return this.materials[this.splat.GetSplatMaxIndex(worldPos, -1)];
	}

	// Token: 0x04005134 RID: 20788
	private global::TerrainSplatMap splat;

	// Token: 0x04005135 RID: 20789
	private PhysicMaterial[] materials;
}
