using System;
using UnityEngine;

// Token: 0x02000AD5 RID: 2773
public class LandmarkInfo : MonoBehaviour
{
	// Token: 0x170006AE RID: 1710
	// (get) Token: 0x06005598 RID: 21912 RVA: 0x001E7AF4 File Offset: 0x001E5CF4
	public virtual global::MapLayer MapLayer
	{
		get
		{
			return global::MapLayer.Overworld;
		}
	}

	// Token: 0x06005599 RID: 21913 RVA: 0x001E7AF8 File Offset: 0x001E5CF8
	protected virtual void Awake()
	{
		if (this.isDynamic)
		{
			return;
		}
		if (global::TerrainMeta.Path)
		{
			global::TerrainMeta.Path.Landmarks.Add(this);
		}
	}

	// Token: 0x040043A5 RID: 17317
	[Header("LandmarkInfo")]
	public bool shouldDisplayOnMap;

	// Token: 0x040043A6 RID: 17318
	public bool isLayerSpecific;

	// Token: 0x040043A7 RID: 17319
	public Translate.Phrase displayPhrase;

	// Token: 0x040043A8 RID: 17320
	public Sprite mapIcon;

	// Token: 0x040043A9 RID: 17321
	public bool isDynamic;
}
