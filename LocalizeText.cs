using System;
using Rust.Localization;
using UnityEngine;

// Token: 0x0200122C RID: 4652
public class LocalizeText : MonoBehaviour, IClientComponent, ILocalize
{
	// Token: 0x17000883 RID: 2179
	// (get) Token: 0x06006E01 RID: 28161 RVA: 0x0027357C File Offset: 0x0027177C
	// (set) Token: 0x06006E02 RID: 28162 RVA: 0x00273584 File Offset: 0x00271784
	public string LanguageToken
	{
		get
		{
			return this.token;
		}
		set
		{
			this.token = value;
		}
	}

	// Token: 0x17000884 RID: 2180
	// (get) Token: 0x06006E03 RID: 28163 RVA: 0x00273590 File Offset: 0x00271790
	public string LanguageEnglish
	{
		get
		{
			return Translate.Get(this.token, null, false);
		}
	}

	// Token: 0x04006748 RID: 26440
	[LocalizationToken]
	public string token;

	// Token: 0x04006749 RID: 26441
	public string append;

	// Token: 0x0400674A RID: 26442
	public global::LocalizeText.SpecialMode specialMode;

	// Token: 0x0200122D RID: 4653
	public enum SpecialMode
	{
		// Token: 0x0400674C RID: 26444
		None,
		// Token: 0x0400674D RID: 26445
		AllUppercase,
		// Token: 0x0400674E RID: 26446
		AllLowercase
	}
}
