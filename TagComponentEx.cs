using System;
using System.Collections.Generic;
using UnityEngine;
using VLB;

// Token: 0x0200127E RID: 4734
public static class TagComponentEx
{
	// Token: 0x06006EED RID: 28397 RVA: 0x00275B9C File Offset: 0x00273D9C
	static TagComponentEx()
	{
		foreach (object obj in Enum.GetValues(typeof(global::GameObjectTag)))
		{
			global::TagComponentEx.strings[(global::GameObjectTag)obj] = obj.ToString();
		}
	}

	// Token: 0x06006EEE RID: 28398 RVA: 0x00275C14 File Offset: 0x00273E14
	public static bool HasCustomTag(this GameObject gameObject, global::GameObjectTag tag)
	{
		string tag2 = global::TagComponentEx.strings[tag];
		if (gameObject.CompareTag(tag2))
		{
			return true;
		}
		global::TagComponent component = gameObject.GetComponent<global::TagComponent>();
		return !(component == null) && component.HasTag(tag);
	}

	// Token: 0x06006EEF RID: 28399 RVA: 0x00275C54 File Offset: 0x00273E54
	public static bool SetCustomTag(this GameObject gameObject, global::GameObjectTag tag, bool apply)
	{
		string text = global::TagComponentEx.strings[tag];
		if (apply)
		{
			if (gameObject.tag == text)
			{
				return false;
			}
			if (gameObject.CompareTag("Untagged"))
			{
				gameObject.tag = text;
				return true;
			}
			global::TagComponent orAddComponent = gameObject.GetOrAddComponent<global::TagComponent>();
			if (orAddComponent.HasTag(tag))
			{
				return false;
			}
			orAddComponent.AddTag(tag);
			return true;
		}
		else
		{
			if (gameObject.tag == text)
			{
				gameObject.CompareTag("Untagged");
				return true;
			}
			global::TagComponent component = gameObject.GetComponent<global::TagComponent>();
			if (component == null)
			{
				return false;
			}
			if (!component.HasTag(tag))
			{
				return false;
			}
			component.RemoveTag(tag);
			return true;
		}
	}

	// Token: 0x0400684D RID: 26701
	private static Dictionary<global::GameObjectTag, string> strings = new Dictionary<global::GameObjectTag, string>();
}
