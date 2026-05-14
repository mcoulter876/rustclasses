using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D9A RID: 3482
public class PathSequence : global::PrefabAttribute
{
	// Token: 0x060060B2 RID: 24754 RVA: 0x00224B90 File Offset: 0x00222D90
	protected override Type GetIndexedType()
	{
		return typeof(global::PathSequence);
	}

	// Token: 0x060060B3 RID: 24755 RVA: 0x00224B9C File Offset: 0x00222D9C
	public virtual void ApplySequenceReplacement(List<global::Prefab> sequence, ref global::Prefab replacement, global::Prefab[] possibleReplacements, int pathLength, int pathIndex, Vector3 position)
	{
	}
}
