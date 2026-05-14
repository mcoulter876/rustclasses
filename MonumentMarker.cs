using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Facepunch;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010CE RID: 4302
public class MonumentMarker : MonoBehaviour
{
	// Token: 0x06006B67 RID: 27495 RVA: 0x0026C734 File Offset: 0x0026A934
	public void Setup(global::LandmarkInfo info)
	{
		if (info.displayPhrase.IsValid())
		{
			this.text.SetPhrase(info.displayPhrase, Array.Empty<object>());
		}
		else
		{
			string str = global::MonumentMarker.<Setup>g__GetFallbackName|5_0(info.transform.root);
			this.text.SetText(str, false, false);
		}
		if (this.imageBackground != null)
		{
			if (info.mapIcon != null)
			{
				this.image.sprite = info.mapIcon;
				this.text.SetActive(false);
				this.imageBackground.SetActive(true);
			}
			else
			{
				this.text.SetActive(true);
				this.imageBackground.SetActive(false);
			}
		}
		this.SetNightMode(false);
	}

	// Token: 0x06006B68 RID: 27496 RVA: 0x0026C7EC File Offset: 0x0026A9EC
	public void SetNightMode(bool nightMode)
	{
		Color color = nightMode ? this.nightColor : this.dayColor;
		Color color2 = nightMode ? this.dayColor : this.nightColor;
		if (this.text != null)
		{
			this.text.color = color;
		}
		if (this.image != null)
		{
			this.image.color = color;
		}
		if (this.imageBackground != null)
		{
			this.imageBackground.color = color2;
		}
	}

	// Token: 0x06006B6A RID: 27498 RVA: 0x0026C874 File Offset: 0x0026AA74
	[CompilerGenerated]
	internal static string <Setup>g__GetFallbackName|5_0(Transform t)
	{
		GameObject gameObject = t.gameObject;
		foreach (KeyValuePair<string, HashSet<GameObject>> keyValuePair in global::World.SpawnedPrefabs)
		{
			string text;
			HashSet<GameObject> hashSet;
			keyValuePair.Deconstruct(out text, out hashSet);
			string result = text;
			if (hashSet.Contains(gameObject))
			{
				return result;
			}
		}
		return t.name;
	}

	// Token: 0x04005FC9 RID: 24521
	public RustText text;

	// Token: 0x04005FCA RID: 24522
	public Image imageBackground;

	// Token: 0x04005FCB RID: 24523
	public Image image;

	// Token: 0x04005FCC RID: 24524
	public Color dayColor;

	// Token: 0x04005FCD RID: 24525
	public Color nightColor;
}
