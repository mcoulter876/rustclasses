using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001207 RID: 4615
public class UIBoatBuildingRequiredItemIcon : MonoBehaviour
{
	// Token: 0x06006DAC RID: 28076 RVA: 0x00272824 File Offset: 0x00270A24
	public void Init(global::ItemDefinition itemDef)
	{
		this.ItemDef = itemDef;
		this.Icon.sprite = itemDef.iconSprite;
	}

	// Token: 0x06006DAD RID: 28077 RVA: 0x00272840 File Offset: 0x00270A40
	public void Highlight(bool flag)
	{
		if (flag)
		{
			this.TileBG.color = new Color(0.3647f, 0.4471f, 0.2235f, 1f);
			this.Icon.color = new Color(1f, 1f, 1f, 1f);
		}
		else
		{
			this.TileBG.color = new Color(0.788f, 0.753f, 0.722f, 0.1f);
			this.Icon.color = new Color(1f, 1f, 1f, 0.5f);
		}
		this.Tick.enabled = flag;
	}

	// Token: 0x06006DAE RID: 28078 RVA: 0x002728F0 File Offset: 0x00270AF0
	public void SetVisible(bool flag)
	{
		base.gameObject.SetActive(flag);
	}

	// Token: 0x040066CB RID: 26315
	public Image Icon;

	// Token: 0x040066CC RID: 26316
	public RustIcon Tick;

	// Token: 0x040066CD RID: 26317
	public Image TileBG;

	// Token: 0x040066CE RID: 26318
	public global::ItemDefinition ItemDef;
}
