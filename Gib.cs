using System;
using UnityEngine;

// Token: 0x02000656 RID: 1622
public class Gib : ListComponent<global::Gib>
{
	// Token: 0x060040BA RID: 16570 RVA: 0x00187788 File Offset: 0x00185988
	public static string GetEffect(PhysicMaterial physicMaterial)
	{
		string nameLower = physicMaterial.GetNameLower();
		if (nameLower == "wood")
		{
			return "assets/bundled/prefabs/fx/building/wood_gib.prefab";
		}
		if (nameLower == "concrete")
		{
			return "assets/bundled/prefabs/fx/building/stone_gib.prefab";
		}
		if (nameLower == "metal")
		{
			return "assets/bundled/prefabs/fx/building/metal_sheet_gib.prefab";
		}
		if (nameLower == "rock")
		{
			return "assets/bundled/prefabs/fx/building/stone_gib.prefab";
		}
		if (!(nameLower == "flesh"))
		{
			return "assets/bundled/prefabs/fx/building/wood_gib.prefab";
		}
		return "assets/bundled/prefabs/fx/building/wood_gib.prefab";
	}

	// Token: 0x04002D87 RID: 11655
	public static int gibCount;

	// Token: 0x04002D88 RID: 11656
	public MeshFilter _meshFilter;

	// Token: 0x04002D89 RID: 11657
	public MeshRenderer _meshRenderer;

	// Token: 0x04002D8A RID: 11658
	public MeshCollider _meshCollider;

	// Token: 0x04002D8B RID: 11659
	public BoxCollider _boxCollider;

	// Token: 0x04002D8C RID: 11660
	public SphereCollider _sphereCollider;

	// Token: 0x04002D8D RID: 11661
	public CapsuleCollider _capsuleCollider;

	// Token: 0x04002D8E RID: 11662
	public Rigidbody _rigidbody;
}
