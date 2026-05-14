using System;
using UnityEngine;

// Token: 0x02000011 RID: 17
public class CopyPasteDataAsset : global::BaseScriptableObject
{
	// Token: 0x06000064 RID: 100 RVA: 0x0000370C File Offset: 0x0000190C
	public void SetData(byte[] newData)
	{
		this.data = newData;
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00003718 File Offset: 0x00001918
	public byte[] GetData()
	{
		return this.data;
	}

	// Token: 0x0400002E RID: 46
	[SerializeField]
	private byte[] data;
}
