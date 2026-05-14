using System;
using Facepunch.Flexbox;
using UnityEngine;
using UnityEngine.UI;

namespace Rust.UI.MainMenu
{
	// Token: 0x0200192B RID: 6443
	public class UI_Hero_InfoBox : FacepunchBehaviour
	{
		// Token: 0x04008DB5 RID: 36277
		[Header("References")]
		[SerializeField]
		protected RustText _title;

		// Token: 0x04008DB6 RID: 36278
		[SerializeField]
		protected RustText _subtitle;

		// Token: 0x04008DB7 RID: 36279
		[SerializeField]
		protected RustText _tag;

		// Token: 0x04008DB8 RID: 36280
		[SerializeField]
		protected CoverImage _coverImage;

		// Token: 0x04008DB9 RID: 36281
		[SerializeField]
		protected RustButton _button;

		// Token: 0x04008DBA RID: 36282
		[SerializeField]
		protected FlexTransition _hoverFlex;

		// Token: 0x04008DBB RID: 36283
		[SerializeField]
		protected Image _blackout;

		// Token: 0x04008DBC RID: 36284
		[SerializeField]
		[Header("Settings")]
		private Translate.Phrase _titlePhrase;

		// Token: 0x04008DBD RID: 36285
		[SerializeField]
		private Translate.Phrase _subtitlePhrase;

		// Token: 0x04008DBE RID: 36286
		[SerializeField]
		protected Texture _image;

		// Token: 0x04008DBF RID: 36287
		[SerializeField]
		protected bool _internalLink;

		// Token: 0x04008DC0 RID: 36288
		[SerializeField]
		protected string _linkUrl;
	}
}
