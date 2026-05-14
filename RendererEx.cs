using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001290 RID: 4752
public static class RendererEx
{
	// Token: 0x06006F23 RID: 28451 RVA: 0x00276FD4 File Offset: 0x002751D4
	public static void SetSharedMaterials(this Renderer renderer, List<Material> materials)
	{
		if (materials.Count == 0)
		{
			return;
		}
		if (materials.Count > 10)
		{
			throw new ArgumentOutOfRangeException("materials");
		}
		Material[] array = global::RendererEx.ArrayCache.Get(materials.Count);
		for (int i = 0; i < materials.Count; i++)
		{
			array[i] = materials[i];
		}
		renderer.sharedMaterials = array;
	}

	// Token: 0x06006F24 RID: 28452 RVA: 0x00277034 File Offset: 0x00275234
	public static MaterialPropertyBlock[] GetMaterialPropertyBlocksUnsafe(this Renderer renderer)
	{
		if (!renderer.HasPropertyBlock())
		{
			return null;
		}
		if (global::RendererEx.per_material_blocks == null || renderer.sharedMaterials.Length > global::RendererEx.per_material_blocks.Length)
		{
			Array.Resize<MaterialPropertyBlock>(ref global::RendererEx.per_material_blocks, Mathf.NextPowerOfTwo(renderer.sharedMaterials.Length));
			for (int i = 0; i < global::RendererEx.per_material_blocks.Length; i++)
			{
				ref MaterialPropertyBlock ptr = ref global::RendererEx.per_material_blocks[i];
				if (ptr == null)
				{
					ptr = new MaterialPropertyBlock();
				}
			}
		}
		for (int j = 0; j < renderer.sharedMaterials.Length; j++)
		{
			renderer.GetPropertyBlock(global::RendererEx.per_material_blocks[j], j);
			if (global::RendererEx.per_material_blocks[j].isEmpty)
			{
				renderer.GetPropertyBlock(global::RendererEx.per_material_blocks[j]);
			}
		}
		return global::RendererEx.per_material_blocks;
	}

	// Token: 0x04006859 RID: 26713
	private static readonly Memoized<Material[], int> ArrayCache = new Memoized<Material[], int>((int n) => new Material[n]);

	// Token: 0x0400685A RID: 26714
	private static MaterialPropertyBlock[] per_material_blocks;
}
