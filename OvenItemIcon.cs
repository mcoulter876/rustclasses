using System;
using System.Collections.Generic;
using System.Linq;
using Rust.UI;
using UnityEngine;

// Token: 0x02001137 RID: 4407
public class OvenItemIcon : MonoBehaviour
{
	// Token: 0x06006C05 RID: 27653 RVA: 0x0026DC10 File Offset: 0x0026BE10
	private void Start()
	{
		global::OvenItemIcon.OvenSlotConfig ovenSlotConfig = this.SlotConfigs.FirstOrDefault((global::OvenItemIcon.OvenSlotConfig x) => x.Type == this.SlotType);
		if (ovenSlotConfig == null)
		{
			Debug.LogError(string.Format("Can't find slot config for '{0}'", this.SlotType));
			return;
		}
		this.ItemIcon.emptySlotBackgroundSprite = ovenSlotConfig.BackgroundImage;
		this.MaterialLabel.SetPhrase(ovenSlotConfig.SlotPhrase, Array.Empty<object>());
		this.UpdateLabels();
	}

	// Token: 0x06006C06 RID: 27654 RVA: 0x0026DC80 File Offset: 0x0026BE80
	private void Update()
	{
		if (this.ItemIcon.item == this._item)
		{
			return;
		}
		this._item = this.ItemIcon.item;
		this.UpdateLabels();
	}

	// Token: 0x06006C07 RID: 27655 RVA: 0x0026DCB0 File Offset: 0x0026BEB0
	private void UpdateLabels()
	{
		this.CanvasGroup.alpha = ((this._item != null) ? 1f : this.DisabledAlphaScale);
		RustText itemLabel = this.ItemLabel;
		if (itemLabel == null)
		{
			return;
		}
		itemLabel.SetPhrase((this._item == null) ? this.EmptyPhrase : this._item.info.displayName, Array.Empty<object>());
	}

	// Token: 0x04006238 RID: 25144
	public global::ItemIcon ItemIcon;

	// Token: 0x04006239 RID: 25145
	public RustText ItemLabel;

	// Token: 0x0400623A RID: 25146
	public RustText MaterialLabel;

	// Token: 0x0400623B RID: 25147
	public global::OvenSlotType SlotType;

	// Token: 0x0400623C RID: 25148
	public Translate.Phrase EmptyPhrase = new Translate.Phrase("empty", "empty");

	// Token: 0x0400623D RID: 25149
	public List<global::OvenItemIcon.OvenSlotConfig> SlotConfigs = new List<global::OvenItemIcon.OvenSlotConfig>();

	// Token: 0x0400623E RID: 25150
	public float DisabledAlphaScale;

	// Token: 0x0400623F RID: 25151
	public CanvasGroup CanvasGroup;

	// Token: 0x04006240 RID: 25152
	private global::Item _item;

	// Token: 0x02001138 RID: 4408
	[Serializable]
	public class OvenSlotConfig
	{
		// Token: 0x04006241 RID: 25153
		public global::OvenSlotType Type;

		// Token: 0x04006242 RID: 25154
		public Sprite BackgroundImage;

		// Token: 0x04006243 RID: 25155
		public Translate.Phrase SlotPhrase;
	}
}
