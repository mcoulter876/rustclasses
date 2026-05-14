using System;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200193D RID: 6461
	public class UI_ServerBrowser_TagModifierButton : RustButton
	{
		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06009408 RID: 37896 RVA: 0x00349B4C File Offset: 0x00347D4C
		public string ServerTag
		{
			get
			{
				return this._serverTag;
			}
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06009409 RID: 37897 RVA: 0x00349B54 File Offset: 0x00347D54
		public string CompactTag
		{
			get
			{
				if (this._tag == null)
				{
					this._tag = ServerTagCompressor.ShortenTag(this._serverTag);
				}
				return this._tag;
			}
		}

		// Token: 0x0600940A RID: 37898 RVA: 0x00349B78 File Offset: 0x00347D78
		public void SetCount(int count)
		{
			if (this._countText == null)
			{
				return;
			}
			if (this._countTween != null)
			{
				LeanTween.cancel(this._countTween.id);
			}
			int num;
			int.TryParse(this._countText.text, out num);
			this._countTween = LeanTween.value(base.gameObject, (float)num, (float)count, 0.2f).setEaseOutQuad().setOnUpdate(delegate(float val)
			{
				int num2 = Mathf.RoundToInt(val);
				this._countText.text = num2.ToString();
			});
		}

		// Token: 0x04008E14 RID: 36372
		[SerializeField]
		[Header("Tag Modifier Button")]
		private string _serverTag;

		// Token: 0x04008E15 RID: 36373
		[SerializeField]
		private RustText _countText;

		// Token: 0x04008E16 RID: 36374
		private string _tag;

		// Token: 0x04008E17 RID: 36375
		private LTDescr _countTween;
	}
}
