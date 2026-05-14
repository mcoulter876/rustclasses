using System;
using UnityEngine;

// Token: 0x02001321 RID: 4897
public class ViewmodelAttachmentOverride : MonoBehaviour
{
	// Token: 0x04006A21 RID: 27169
	public global::ViewmodelAttachmentOverride.Override[] Overrides;

	// Token: 0x02001322 RID: 4898
	[Serializable]
	public struct Override
	{
		// Token: 0x04006A22 RID: 27170
		public Transform TargetRoot;

		// Token: 0x04006A23 RID: 27171
		public global::ViewmodelAttachment.AttachmentType ForAttachment;

		// Token: 0x04006A24 RID: 27172
		public global::GameObjectRef ForAttachmentObject;
	}
}
