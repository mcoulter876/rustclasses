using System;
using UnityEngine;

// Token: 0x020012E8 RID: 4840
[Serializable]
public class ResettableFloat : ISerializationCallbackReceiver
{
	// Token: 0x060070E7 RID: 28903 RVA: 0x0027F774 File Offset: 0x0027D974
	public ResettableFloat(float value)
	{
		this.defaultValue = value;
		this.currentValue = value;
	}

	// Token: 0x060070E8 RID: 28904 RVA: 0x0027F78C File Offset: 0x0027D98C
	public void OnBeforeSerialize()
	{
	}

	// Token: 0x060070E9 RID: 28905 RVA: 0x0027F790 File Offset: 0x0027D990
	public void OnAfterDeserialize()
	{
		this.currentValue = this.defaultValue;
	}

	// Token: 0x170008C6 RID: 2246
	// (get) Token: 0x060070EA RID: 28906 RVA: 0x0027F7A0 File Offset: 0x0027D9A0
	// (set) Token: 0x060070EB RID: 28907 RVA: 0x0027F7A8 File Offset: 0x0027D9A8
	public float Value
	{
		get
		{
			return this.currentValue;
		}
		set
		{
			this.currentValue = value;
		}
	}

	// Token: 0x170008C7 RID: 2247
	// (get) Token: 0x060070EC RID: 28908 RVA: 0x0027F7B4 File Offset: 0x0027D9B4
	public float DefaultValue
	{
		get
		{
			return this.defaultValue;
		}
	}

	// Token: 0x060070ED RID: 28909 RVA: 0x0027F7BC File Offset: 0x0027D9BC
	public void Reset()
	{
		this.currentValue = this.defaultValue;
	}

	// Token: 0x04006947 RID: 26951
	[SerializeField]
	private float defaultValue;

	// Token: 0x04006948 RID: 26952
	[NonSerialized]
	private float currentValue;
}
