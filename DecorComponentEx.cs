using System;
using UnityEngine;

// Token: 0x02000D6D RID: 3437
public static class DecorComponentEx
{
	// Token: 0x06006053 RID: 24659 RVA: 0x00223224 File Offset: 0x00221424
	public static void ApplyDecorComponents(this Transform transform, global::DecorComponent[] components, ref Vector3 pos, ref Quaternion rot, ref Vector3 scale)
	{
		foreach (global::DecorComponent decorComponent in components)
		{
			if (!decorComponent.isRoot)
			{
				return;
			}
			decorComponent.Apply(ref pos, ref rot, ref scale);
		}
	}

	// Token: 0x06006054 RID: 24660 RVA: 0x00223258 File Offset: 0x00221458
	public static void ApplyDecorComponents(this Transform transform, global::DecorComponent[] components)
	{
		Vector3 position = transform.position;
		Quaternion rotation = transform.rotation;
		Vector3 localScale = transform.localScale;
		transform.ApplyDecorComponents(components, ref position, ref rotation, ref localScale);
		transform.position = position;
		transform.rotation = rotation;
		transform.localScale = localScale;
	}

	// Token: 0x06006055 RID: 24661 RVA: 0x0022329C File Offset: 0x0022149C
	public static void ApplyDecorComponentsScaleOnly(this Transform transform, global::DecorComponent[] components)
	{
		Vector3 position = transform.position;
		Quaternion rotation = transform.rotation;
		Vector3 localScale = transform.localScale;
		transform.ApplyDecorComponents(components, ref position, ref rotation, ref localScale);
		transform.localScale = localScale;
	}
}
