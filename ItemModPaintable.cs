using System;
using UnityEngine;

// Token: 0x02000C51 RID: 3153
[RequireComponent(typeof(global::ItemModWearable))]
public class ItemModPaintable : global::ItemModAssociatedEntity<global::PaintedItemStorageEntity>
{
	// Token: 0x1700072A RID: 1834
	// (get) Token: 0x06005BD8 RID: 23512 RVA: 0x002082A0 File Offset: 0x002064A0
	protected override bool AllowNullParenting
	{
		get
		{
			return true;
		}
	}

	// Token: 0x1700072B RID: 1835
	// (get) Token: 0x06005BD9 RID: 23513 RVA: 0x002082A4 File Offset: 0x002064A4
	protected override bool OwnedByParentPlayer
	{
		get
		{
			return true;
		}
	}

	// Token: 0x04004A00 RID: 18944
	public static readonly Translate.Phrase ItemPaintTitle = new Translate.Phrase("item.paint", "Paint");

	// Token: 0x04004A01 RID: 18945
	public static readonly Translate.Phrase ItemPaintDesc = new Translate.Phrase("item.paint.desc", "Paint on this item.");

	// Token: 0x04004A02 RID: 18946
	public global::GameObjectRef ChangeSignTextDialog;

	// Token: 0x04004A03 RID: 18947
	public global::MeshPaintableSource[] PaintableSources;
}
