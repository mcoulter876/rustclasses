using System;
using UnityEngine;

// Token: 0x02000AE4 RID: 2788
public class CopyLODValues : MonoBehaviour, IEditorComponent
{
	// Token: 0x060055BA RID: 21946 RVA: 0x001E8288 File Offset: 0x001E6488
	public bool CanCopy()
	{
		return this.source != null && this.destination != null;
	}

	// Token: 0x060055BB RID: 21947 RVA: 0x001E82A8 File Offset: 0x001E64A8
	public void Copy()
	{
		if (!this.CanCopy())
		{
			return;
		}
		LOD[] lods = this.source.GetLODs();
		if (this.scale)
		{
			float num = this.destination.size / this.source.size;
			for (int i = 0; i < lods.Length; i++)
			{
				LOD[] array = lods;
				int num2 = i;
				array[num2].screenRelativeTransitionHeight = array[num2].screenRelativeTransitionHeight * num;
			}
		}
		LOD[] lods2 = this.destination.GetLODs();
		int num3 = 0;
		while (num3 < lods2.Length && num3 < lods.Length)
		{
			int num4 = (num3 == lods2.Length - 1) ? (lods.Length - 1) : num3;
			lods2[num3].screenRelativeTransitionHeight = lods[num4].screenRelativeTransitionHeight;
			Debug.Log(string.Format("Set destination LOD {0} to {1}", num3, lods2[num3].screenRelativeTransitionHeight));
			num3++;
		}
		this.destination.SetLODs(lods2);
	}

	// Token: 0x040043C7 RID: 17351
	[SerializeField]
	private LODGroup source;

	// Token: 0x040043C8 RID: 17352
	[SerializeField]
	private LODGroup destination;

	// Token: 0x040043C9 RID: 17353
	[Tooltip("Is false, exact values are copied. If true, values are scaled based on LODGroup size, so the changeover point will match.")]
	[SerializeField]
	private bool scale = true;
}
