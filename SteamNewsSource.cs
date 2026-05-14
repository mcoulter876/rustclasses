using System;
using System.Collections;
using System.Collections.Generic;
using JSON;
using UnityEngine;

// Token: 0x0200118D RID: 4493
public static class SteamNewsSource
{
	// Token: 0x06006CAD RID: 27821 RVA: 0x0026FE54 File Offset: 0x0026E054
	public static IEnumerator GetStories()
	{
		WWW www = new WWW("https://api.steampowered.com/ISteamNews/GetNewsForApp/v0002/?appid=252490&count=8&format=json&feeds=steam_community_announcements");
		yield return www;
		JSON.Object @object = JSON.Object.Parse(www.text);
		www.Dispose();
		if (@object == null)
		{
			yield break;
		}
		JSON.Array array = @object.GetObject("appnews").GetArray("newsitems");
		List<global::SteamNewsSource.Story> list = new List<global::SteamNewsSource.Story>();
		foreach (Value value in array)
		{
			string text = value.Obj.GetString("contents", "Missing Contents");
			text = text.Replace("\\n", "\n").Replace("\\r", "").Replace("\\\"", "\"");
			list.Add(new global::SteamNewsSource.Story
			{
				name = value.Obj.GetString("title", "Missing Title"),
				url = value.Obj.GetString("url", "Missing URL"),
				date = value.Obj.GetInt("date", 0),
				text = text,
				author = value.Obj.GetString("author", "Missing Author")
			});
		}
		global::SteamNewsSource.Stories = list.ToArray();
		yield break;
	}

	// Token: 0x04006471 RID: 25713
	public static global::SteamNewsSource.Story[] Stories;

	// Token: 0x0200118E RID: 4494
	public struct Story
	{
		// Token: 0x04006472 RID: 25714
		public string name;

		// Token: 0x04006473 RID: 25715
		public string url;

		// Token: 0x04006474 RID: 25716
		public int date;

		// Token: 0x04006475 RID: 25717
		public string text;

		// Token: 0x04006476 RID: 25718
		public string author;
	}
}
