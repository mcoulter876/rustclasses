using System;
using System.Collections.Generic;
using Facepunch;
using UnityEngine;

// Token: 0x020011AC RID: 4524
public class ServerBrowserTagList : MonoBehaviour
{
	// Token: 0x06006CFD RID: 27901 RVA: 0x00270A38 File Offset: 0x0026EC38
	private void Initialize()
	{
		if (this._groups == null)
		{
			this._groups = base.GetComponentsInChildren<global::ServerBrowserTagGroup>(true);
		}
	}

	// Token: 0x06006CFE RID: 27902 RVA: 0x00270A50 File Offset: 0x0026EC50
	public void Awake()
	{
		this.Initialize();
	}

	// Token: 0x06006CFF RID: 27903 RVA: 0x00270A58 File Offset: 0x0026EC58
	public bool Refresh(HashSet<StringView> serverTags)
	{
		this.Initialize();
		int num = 0;
		global::ServerBrowserTagGroup[] groups = this._groups;
		for (int i = 0; i < groups.Length; i++)
		{
			groups[i].Refresh(serverTags, ref num, this.maxTagsToShow);
		}
		return num > 0;
	}

	// Token: 0x06006D00 RID: 27904 RVA: 0x00270A98 File Offset: 0x0026EC98
	public void PremiumButtonClicked()
	{
		SingletonComponent<global::PremiumModal>.Instance.Open();
	}

	// Token: 0x04006502 RID: 25858
	public int maxTagsToShow = 3;

	// Token: 0x04006503 RID: 25859
	private global::ServerBrowserTagGroup[] _groups;
}
