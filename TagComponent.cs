using System;
using UnityEngine;

// Token: 0x0200127D RID: 4733
public class TagComponent : MonoBehaviour
{
	// Token: 0x06006EE8 RID: 28392 RVA: 0x00275B4C File Offset: 0x00273D4C
	public bool HasTag(global::GameObjectTag tag)
	{
		return (this.Tag & tag) == tag;
	}

	// Token: 0x06006EE9 RID: 28393 RVA: 0x00275B5C File Offset: 0x00273D5C
	public void AddTag(global::GameObjectTag tag)
	{
		this.Tag |= tag;
	}

	// Token: 0x06006EEA RID: 28394 RVA: 0x00275B6C File Offset: 0x00273D6C
	public void RemoveTag(global::GameObjectTag tag)
	{
		this.Tag &= ~tag;
	}

	// Token: 0x06006EEB RID: 28395 RVA: 0x00275B80 File Offset: 0x00273D80
	public void SetTag(global::GameObjectTag tag, bool state)
	{
		if (state)
		{
			this.AddTag(tag);
			return;
		}
		this.RemoveTag(tag);
	}

	// Token: 0x0400684C RID: 26700
	public global::GameObjectTag Tag;
}
