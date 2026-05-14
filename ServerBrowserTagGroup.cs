using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch;
using UnityEngine;

// Token: 0x020011AA RID: 4522
public class ServerBrowserTagGroup : MonoBehaviour
{
	// Token: 0x06006CF5 RID: 27893 RVA: 0x00270920 File Offset: 0x0026EB20
	private void Initialize()
	{
		if (this.tags == null)
		{
			this.tags = (from x in base.GetComponentsInChildren<global::ServerBrowserTag>(true)
			orderby x.priority descending
			select x).ToArray<global::ServerBrowserTag>();
		}
	}

	// Token: 0x06006CF6 RID: 27894 RVA: 0x00270960 File Offset: 0x0026EB60
	public void Awake()
	{
		this.Initialize();
	}

	// Token: 0x06006CF7 RID: 27895 RVA: 0x00270968 File Offset: 0x0026EB68
	public bool AnyActive()
	{
		foreach (global::ServerBrowserTag serverBrowserTag in this.tags)
		{
			if (serverBrowserTag.IsActive)
			{
				return true;
			}
			if (serverBrowserTag.excludeOnly)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06006CF8 RID: 27896 RVA: 0x002709A4 File Offset: 0x0026EBA4
	public void Refresh(HashSet<StringView> serverTags, ref int tagsEnabled, int maxTags)
	{
		this.Initialize();
		bool flag = false;
		foreach (global::ServerBrowserTag serverBrowserTag in this.tags)
		{
			if ((!this.isExclusive || !flag) && tagsEnabled < maxTags && serverBrowserTag.ContainsTag(serverTags))
			{
				serverBrowserTag.SetActive(true);
				tagsEnabled++;
				flag = true;
			}
			else
			{
				serverBrowserTag.SetActive(false);
			}
		}
		base.gameObject.SetActive(flag);
	}

	// Token: 0x040064FE RID: 25854
	[Tooltip("If set then queries will filter out servers matching unselected tags in the group")]
	public bool isExclusive;

	// Token: 0x040064FF RID: 25855
	[NonSerialized]
	public global::ServerBrowserTag[] tags;
}
