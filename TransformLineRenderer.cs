using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

// Token: 0x0200072D RID: 1837
public class TransformLineRenderer : MonoBehaviour, IClientComponent
{
	// Token: 0x04003133 RID: 12595
	public Transform[] TransformSequence;

	// Token: 0x04003134 RID: 12596
	public LineRenderer TargetRenderer;

	// Token: 0x04003135 RID: 12597
	public bool IsEnabled = true;

	// Token: 0x04003136 RID: 12598
	[Tooltip("Will keep the line renderer enabled when IsEnabled is false, allowing you to freeze the update while keeping the visuals.")]
	public bool KeepLastUpdate;

	// Token: 0x0200072E RID: 1838
	internal struct LineRendererUpdateJob : IJobParallelForTransform
	{
		// Token: 0x060043AD RID: 17325 RVA: 0x00196318 File Offset: 0x00194518
		public void Execute(int index, [Unity.Collections.ReadOnly] TransformAccess transform)
		{
			this.ResultWorldPositions[index] = transform.position;
		}

		// Token: 0x04003137 RID: 12599
		[NativeMatchesParallelForLength]
		[WriteOnly]
		public NativeArray<Vector3> ResultWorldPositions;
	}
}
