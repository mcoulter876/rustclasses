using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001057 RID: 4183
public class CopyText : MonoBehaviour
{
	// Token: 0x06006AA3 RID: 27299 RVA: 0x0026A95C File Offset: 0x00268B5C
	public void TriggerCopy()
	{
		if (this.TargetText != null)
		{
			GUIUtility.systemCopyBuffer = this.TargetText.text;
		}
	}

	// Token: 0x04005C69 RID: 23657
	public RustText TargetText;
}
