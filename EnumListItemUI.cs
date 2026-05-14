using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001007 RID: 4103
public class EnumListItemUI : MonoBehaviour
{
	// Token: 0x06006A29 RID: 27177 RVA: 0x00269494 File Offset: 0x00267694
	public void Init(object value, string valueText, global::EnumListUI list)
	{
		this.Value = value;
		this.list = list;
		this.TextValue.text = valueText;
	}

	// Token: 0x06006A2A RID: 27178 RVA: 0x002694B0 File Offset: 0x002676B0
	public void Clicked()
	{
		this.list.ItemClicked(this.Value);
	}

	// Token: 0x04005AE8 RID: 23272
	public object Value;

	// Token: 0x04005AE9 RID: 23273
	public RustText TextValue;

	// Token: 0x04005AEA RID: 23274
	private global::EnumListUI list;
}
