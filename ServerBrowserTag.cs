using System;
using System.Collections.Generic;
using Facepunch;
using Rust.UI;
using UnityEngine;

// Token: 0x020011A8 RID: 4520
public class ServerBrowserTag : MonoBehaviour
{
	// Token: 0x17000869 RID: 2153
	// (get) Token: 0x06006CEC RID: 27884 RVA: 0x002705B4 File Offset: 0x0026E7B4
	public string CompactTag
	{
		get
		{
			if (this._tag == null)
			{
				this._tag = ServerTagCompressor.ShortenTag(this.serverTag);
			}
			return this._tag;
		}
	}

	// Token: 0x1700086A RID: 2154
	// (get) Token: 0x06006CED RID: 27885 RVA: 0x002705D8 File Offset: 0x0026E7D8
	public bool IsActive
	{
		get
		{
			return this.button != null && this.button.IsPressed;
		}
	}

	// Token: 0x06006CEE RID: 27886 RVA: 0x002705F8 File Offset: 0x0026E7F8
	public bool ContainsTag(HashSet<StringView> tags)
	{
		if (tags.Contains(this.CompactTag) || tags.Contains(this.serverTag))
		{
			return true;
		}
		if (this.CompactTag != this.serverTag)
		{
			foreach (StringView stringView in tags)
			{
				if (stringView.Contains(this.CompactTag))
				{
					return true;
				}
			}
		}
		return this.excludeOnly;
	}

	// Token: 0x040064F6 RID: 25846
	public string serverTag;

	// Token: 0x040064F7 RID: 25847
	[Tooltip("Priority will choose what tag will show if multiple in group are defined. Seperate from display order")]
	public int priority;

	// Token: 0x040064F8 RID: 25848
	public bool excludeOnly;

	// Token: 0x040064F9 RID: 25849
	private string _tag;

	// Token: 0x040064FA RID: 25850
	public RustButton button;
}
