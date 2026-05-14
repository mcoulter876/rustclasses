using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02001327 RID: 4903
public class ViewModelRenderer : MonoBehaviour
{
	// Token: 0x04006A36 RID: 27190
	public List<Texture2D> cachedTextureRefs = new List<Texture2D>();

	// Token: 0x04006A37 RID: 27191
	public List<global::ViewModelDrawEvent> opaqueEvents = new List<global::ViewModelDrawEvent>();

	// Token: 0x04006A38 RID: 27192
	public List<global::ViewModelDrawEvent> transparentEvents = new List<global::ViewModelDrawEvent>();

	// Token: 0x04006A39 RID: 27193
	public Matrix4x4 prevModelMatrix;

	// Token: 0x04006A3A RID: 27194
	private Renderer viewModelRenderer;
}
