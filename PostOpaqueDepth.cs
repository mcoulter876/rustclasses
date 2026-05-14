using System;
using UnityEngine;

// Token: 0x02000F11 RID: 3857
[ExecuteInEditMode]
[RequireComponent(typeof(global::CommandBufferManager))]
public class PostOpaqueDepth : MonoBehaviour
{
	// Token: 0x170007EF RID: 2031
	// (get) Token: 0x06006611 RID: 26129 RVA: 0x0024AE08 File Offset: 0x00249008
	public RenderTexture PostOpaque
	{
		get
		{
			return this.postOpaqueDepth;
		}
	}

	// Token: 0x0400557B RID: 21883
	public RenderTexture postOpaqueDepth;
}
