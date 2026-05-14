using System;
using Rust;
using UnityEngine;

// Token: 0x02001319 RID: 4889
public class SwapArrows : MonoBehaviour, IClientComponent
{
	// Token: 0x170008CC RID: 2252
	// (get) Token: 0x0600714D RID: 29005 RVA: 0x002809D0 File Offset: 0x0027EBD0
	// (set) Token: 0x0600714E RID: 29006 RVA: 0x002809D8 File Offset: 0x0027EBD8
	public global::ItemDefinition CurrentAmmoType
	{
		get
		{
			return this.curAmmoType;
		}
		set
		{
			this.curAmmoType = value;
		}
	}

	// Token: 0x170008CD RID: 2253
	// (get) Token: 0x0600714F RID: 29007 RVA: 0x002809E4 File Offset: 0x0027EBE4
	// (set) Token: 0x06007150 RID: 29008 RVA: 0x002809EC File Offset: 0x0027EBEC
	public bool WasHidden
	{
		get
		{
			return this.wasHidden;
		}
		set
		{
			this.wasHidden = value;
		}
	}

	// Token: 0x06007151 RID: 29009 RVA: 0x002809F8 File Offset: 0x0027EBF8
	public void SelectArrowType(int iType)
	{
		this.HideAllArrowHeads();
		if (iType < this.arrowModels.Length)
		{
			this.arrowModels[iType].SetActive(true);
		}
	}

	// Token: 0x06007152 RID: 29010 RVA: 0x00280A1C File Offset: 0x0027EC1C
	public void HideAllArrowHeads()
	{
		GameObject[] array = this.arrowModels;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetActive(false);
		}
	}

	// Token: 0x06007153 RID: 29011 RVA: 0x00280A48 File Offset: 0x0027EC48
	public void UpdateAmmoType(global::ItemDefinition ammoType, bool hidden = false)
	{
		if (hidden)
		{
			this.wasHidden = hidden;
			this.HideAllArrowHeads();
			return;
		}
		if (this.curAmmoType == ammoType && hidden == this.wasHidden)
		{
			return;
		}
		this.curAmmoType = ammoType;
		this.wasHidden = hidden;
		if (ammoType == global::ArrowItemDefinitions.WoodenArrowItemDef)
		{
			this.HideAllArrowHeads();
			return;
		}
		if (ammoType == global::ArrowItemDefinitions.BoneArrowItemDef)
		{
			this.SelectArrowType(0);
			return;
		}
		if (ammoType == global::ArrowItemDefinitions.FireArrowItemDef)
		{
			this.SelectArrowType(1);
			return;
		}
		if (ammoType == global::ArrowItemDefinitions.HvArrowItemDef)
		{
			this.SelectArrowType(2);
			return;
		}
		if (ammoType == global::ArrowItemDefinitions.PoisonArrowItemDef)
		{
			this.SelectArrowType(3);
			return;
		}
		if (ammoType == global::ArrowItemDefinitions.StoneArrowItemDef)
		{
			this.SelectArrowType(4);
			return;
		}
		this.HideAllArrowHeads();
	}

	// Token: 0x06007154 RID: 29012 RVA: 0x00280B10 File Offset: 0x0027ED10
	private void Cleanup()
	{
		this.HideAllArrowHeads();
		this.curAmmoType = null;
	}

	// Token: 0x06007155 RID: 29013 RVA: 0x00280B20 File Offset: 0x0027ED20
	public void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		this.Cleanup();
	}

	// Token: 0x06007156 RID: 29014 RVA: 0x00280B30 File Offset: 0x0027ED30
	public void OnEnable()
	{
		this.Cleanup();
	}

	// Token: 0x040069FE RID: 27134
	public GameObject[] arrowModels;

	// Token: 0x040069FF RID: 27135
	[NonSerialized]
	private global::ItemDefinition curAmmoType;

	// Token: 0x04006A00 RID: 27136
	private bool wasHidden;

	// Token: 0x0200131A RID: 4890
	public enum ArrowType
	{
		// Token: 0x04006A02 RID: 27138
		One,
		// Token: 0x04006A03 RID: 27139
		Two,
		// Token: 0x04006A04 RID: 27140
		Three,
		// Token: 0x04006A05 RID: 27141
		Four
	}
}
