using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200058C RID: 1420
public class ShoutcastStreamer : MonoBehaviour, IClientComponent
{
	// Token: 0x06003EAD RID: 16045 RVA: 0x0017C114 File Offset: 0x0017A314
	public static void CheckBuiltInRadios()
	{
		if (global::ShoutcastStreamer.BuiltinRadios == null)
		{
			global::ShoutcastStreamer.BuiltinRadios = FileSystem.LoadAll<global::RadioPlaylist>("assets/prefabs/voiceaudio/boombox/sound/builtinplaylists", "");
			global::ShoutcastStreamer.ParsedLocalRadioList = new Dictionary<string, string>();
			foreach (global::RadioPlaylist radioPlaylist in global::ShoutcastStreamer.BuiltinRadios)
			{
				global::ShoutcastStreamer.ParsedLocalRadioList.Add(radioPlaylist.LocalName, radioPlaylist.Url);
			}
		}
	}

	// Token: 0x04002A38 RID: 10808
	public string Host = "http://listen.57fm.com:80/rcxmas";

	// Token: 0x04002A39 RID: 10809
	public AudioSource Source;

	// Token: 0x04002A3A RID: 10810
	public static global::RadioPlaylist[] BuiltinRadios;

	// Token: 0x04002A3B RID: 10811
	public static Dictionary<string, string> ParsedLocalRadioList;
}
