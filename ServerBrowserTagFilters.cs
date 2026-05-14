using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x020011A9 RID: 4521
public class ServerBrowserTagFilters : MonoBehaviour
{
	// Token: 0x06006CF0 RID: 27888 RVA: 0x002706A4 File Offset: 0x0026E8A4
	public void Start()
	{
		this._groups = base.gameObject.GetComponentsInChildren<global::ServerBrowserTagGroup>();
		UnityAction call = delegate()
		{
			UnityEvent tagFiltersChanged = this.TagFiltersChanged;
			if (tagFiltersChanged == null)
			{
				return;
			}
			tagFiltersChanged.Invoke();
		};
		global::ServerBrowserTagGroup[] groups = this._groups;
		for (int i = 0; i < groups.Length; i++)
		{
			foreach (global::ServerBrowserTag serverBrowserTag in groups[i].tags)
			{
				serverBrowserTag.button.OnPressed.AddListener(call);
				serverBrowserTag.button.OnReleased.AddListener(call);
			}
		}
	}

	// Token: 0x06006CF1 RID: 27889 RVA: 0x00270724 File Offset: 0x0026E924
	public void DeselectAll()
	{
		if (this._groups == null)
		{
			return;
		}
		foreach (global::ServerBrowserTagGroup serverBrowserTagGroup in this._groups)
		{
			if (serverBrowserTagGroup.tags != null)
			{
				global::ServerBrowserTag[] tags = serverBrowserTagGroup.tags;
				for (int j = 0; j < tags.Length; j++)
				{
					tags[j].button.SetToggleFalse(true);
				}
			}
		}
	}

	// Token: 0x06006CF2 RID: 27890 RVA: 0x00270784 File Offset: 0x0026E984
	public void GetTags(out List<HashSet<string>> searchTagGroups, out HashSet<string> excludeTags)
	{
		searchTagGroups = new List<HashSet<string>>();
		excludeTags = new HashSet<string>();
		foreach (global::ServerBrowserTagGroup serverBrowserTagGroup in this._groups)
		{
			if (serverBrowserTagGroup.AnyActive())
			{
				if (serverBrowserTagGroup.isExclusive)
				{
					HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
					foreach (global::ServerBrowserTag serverBrowserTag in serverBrowserTagGroup.tags)
					{
						if (serverBrowserTag.IsActive)
						{
							if (!serverBrowserTag.excludeOnly)
							{
								hashSet.Add(serverBrowserTag.CompactTag);
								hashSet.Add(serverBrowserTag.serverTag);
							}
						}
						else if (serverBrowserTagGroup.isExclusive)
						{
							excludeTags.Add(serverBrowserTag.CompactTag);
							excludeTags.Add(serverBrowserTag.serverTag);
						}
					}
					if (hashSet.Count > 0)
					{
						searchTagGroups.Add(hashSet);
					}
				}
				else
				{
					foreach (global::ServerBrowserTag serverBrowserTag2 in serverBrowserTagGroup.tags)
					{
						if (serverBrowserTag2.IsActive)
						{
							HashSet<string> hashSet2 = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
							hashSet2.Add(serverBrowserTag2.CompactTag);
							hashSet2.Add(serverBrowserTag2.serverTag);
							searchTagGroups.Add(hashSet2);
						}
						else if (serverBrowserTag2.excludeOnly)
						{
							excludeTags.Add(serverBrowserTag2.CompactTag);
							excludeTags.Add(serverBrowserTag2.serverTag);
						}
					}
				}
			}
		}
	}

	// Token: 0x040064FB RID: 25851
	public UnityEvent TagFiltersChanged = new UnityEvent();

	// Token: 0x040064FC RID: 25852
	private global::ServerBrowserTagGroup[] _groups;

	// Token: 0x040064FD RID: 25853
	private List<bool> _previousState;
}
