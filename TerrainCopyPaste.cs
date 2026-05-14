using System;
using UnityEngine;

// Token: 0x020006F9 RID: 1785
public class TerrainCopyPaste : MonoBehaviour, IEditorComponent
{
	// Token: 0x170004E6 RID: 1254
	// (get) Token: 0x06004339 RID: 17209 RVA: 0x001941E8 File Offset: 0x001923E8
	public bool HasCopied
	{
		get
		{
			return this._hasCopied;
		}
	}

	// Token: 0x170004E7 RID: 1255
	// (get) Token: 0x0600433A RID: 17210 RVA: 0x001941F0 File Offset: 0x001923F0
	public bool IsUndo
	{
		get
		{
			return this._isUndo;
		}
	}

	// Token: 0x04003047 RID: 12359
	public Vector3 Size = new Vector3(100f, 10f, 100f);

	// Token: 0x04003048 RID: 12360
	public bool CopyHeightMap = true;

	// Token: 0x04003049 RID: 12361
	public bool CopySplatMap = true;

	// Token: 0x0400304A RID: 12362
	public bool CopyBiomeMap = true;

	// Token: 0x0400304B RID: 12363
	public bool CopyAlphaMap = true;

	// Token: 0x0400304C RID: 12364
	public bool CopyTopologyMap = true;

	// Token: 0x0400304D RID: 12365
	public bool CopyWaterMap = true;

	// Token: 0x0400304E RID: 12366
	[SerializeField]
	[HideInInspector]
	private bool _hasCopied;

	// Token: 0x0400304F RID: 12367
	[SerializeField]
	[HideInInspector]
	private bool _isUndo;

	// Token: 0x04003050 RID: 12368
	[SerializeField]
	[HideInInspector]
	private Vector3 _copySize;

	// Token: 0x04003051 RID: 12369
	[HideInInspector]
	[SerializeField]
	private RectInt _heightMapRect;

	// Token: 0x04003052 RID: 12370
	[HideInInspector]
	[SerializeField]
	private Color[] _heightMapData;

	// Token: 0x04003053 RID: 12371
	[HideInInspector]
	[SerializeField]
	private RectInt _splat0Rect;

	// Token: 0x04003054 RID: 12372
	[HideInInspector]
	[SerializeField]
	private Color[] _splat0Data;

	// Token: 0x04003055 RID: 12373
	[SerializeField]
	[HideInInspector]
	private RectInt _splat1Rect;

	// Token: 0x04003056 RID: 12374
	[SerializeField]
	[HideInInspector]
	private Color[] _splat1Data;

	// Token: 0x04003057 RID: 12375
	[HideInInspector]
	[SerializeField]
	private RectInt _biomeRect;

	// Token: 0x04003058 RID: 12376
	[HideInInspector]
	[SerializeField]
	private Color[] _biomeData;

	// Token: 0x04003059 RID: 12377
	[HideInInspector]
	[SerializeField]
	private RectInt _alphaRect;

	// Token: 0x0400305A RID: 12378
	[HideInInspector]
	[SerializeField]
	private Color[] _alphaData;

	// Token: 0x0400305B RID: 12379
	[SerializeField]
	[HideInInspector]
	private RectInt _topologyRect;

	// Token: 0x0400305C RID: 12380
	[SerializeField]
	[HideInInspector]
	private Color[] _topologyData;

	// Token: 0x0400305D RID: 12381
	[HideInInspector]
	[SerializeField]
	private RectInt _waterRect;

	// Token: 0x0400305E RID: 12382
	[SerializeField]
	[HideInInspector]
	private Color[] _waterData;
}
