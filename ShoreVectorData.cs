using System;
using UnityEngine;

// Token: 0x02000844 RID: 2116
public class ShoreVectorData : global::BaseScriptableObject
{
	// Token: 0x1700057D RID: 1405
	// (get) Token: 0x0600491B RID: 18715 RVA: 0x001AC6A4 File Offset: 0x001AA8A4
	public int ShoreVectorDimension
	{
		get
		{
			float[] distances = this.Distances;
			return (int)Mathf.Sqrt((float)((distances != null) ? distances.Length : 0));
		}
	}

	// Token: 0x1700057E RID: 1406
	// (get) Token: 0x0600491C RID: 18716 RVA: 0x001AC6BC File Offset: 0x001AA8BC
	public int SlopeDataDimension
	{
		get
		{
			Vector2[] slopeData = this.SlopeData;
			return (int)Mathf.Sqrt((float)((slopeData != null) ? slopeData.Length : 0));
		}
	}

	// Token: 0x1700057F RID: 1407
	// (get) Token: 0x0600491D RID: 18717 RVA: 0x001AC6D4 File Offset: 0x001AA8D4
	public int WaterHeightDimension
	{
		get
		{
			float[] waterHeightData = this.WaterHeightData;
			return (int)Mathf.Sqrt((float)((waterHeightData != null) ? waterHeightData.Length : 0));
		}
	}

	// Token: 0x17000580 RID: 1408
	// (get) Token: 0x0600491E RID: 18718 RVA: 0x001AC6EC File Offset: 0x001AA8EC
	public int HeightDimension
	{
		get
		{
			short[] heightData = this.HeightData;
			return (int)Mathf.Sqrt((float)((heightData != null) ? heightData.Length : 0));
		}
	}

	// Token: 0x04003554 RID: 13652
	[ReadOnly]
	public float WorldSize;

	// Token: 0x04003555 RID: 13653
	[ReadOnly]
	[Header("Shore Vectors")]
	public float[] Distances;

	// Token: 0x04003556 RID: 13654
	[ReadOnly]
	public Vector4[] Vectors;

	// Token: 0x04003557 RID: 13655
	[ReadOnly]
	[Header("Slope Data")]
	public Vector2[] SlopeData;

	// Token: 0x04003558 RID: 13656
	[Header("WaterHeight")]
	[ReadOnly]
	public float[] WaterHeightData;

	// Token: 0x04003559 RID: 13657
	[Header("HeightData")]
	[ReadOnly]
	public short[] HeightData;

	// Token: 0x0400355A RID: 13658
	[ReadOnly]
	public Vector2 HeightInfo;
}
