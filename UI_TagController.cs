using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rust.UI.MainMenu
{
	// Token: 0x02001940 RID: 6464
	public class UI_TagController : MonoBehaviour
	{
		// Token: 0x06009411 RID: 37905 RVA: 0x00349CA4 File Offset: 0x00347EA4
		public void ClearTags()
		{
			foreach (UI_TagController.TagData tagData in this._tags)
			{
				if (tagData.TagObject.activeInHierarchy)
				{
					tagData.TagObject.SetActive(false);
				}
			}
		}

		// Token: 0x06009412 RID: 37906 RVA: 0x00349D0C File Offset: 0x00347F0C
		public void EnableTag(string tagName)
		{
			foreach (UI_TagController.TagData tagData in this._tags)
			{
				if (tagData.TagName == tagName && !tagData.TagObject.activeInHierarchy)
				{
					tagData.TagObject.SetActive(true);
					return;
				}
			}
			Debug.LogError("Tag '" + tagName + "' not found in the list.");
		}

		// Token: 0x04008E38 RID: 36408
		[SerializeField]
		private List<UI_TagController.TagData> _tags = new List<UI_TagController.TagData>();

		// Token: 0x02001941 RID: 6465
		[Serializable]
		public class TagData
		{
			// Token: 0x04008E39 RID: 36409
			public string TagName;

			// Token: 0x04008E3A RID: 36410
			public GameObject TagObject;
		}
	}
}
