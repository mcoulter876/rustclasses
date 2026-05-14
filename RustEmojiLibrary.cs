using System;
using System.Collections.Generic;
using System.IO;
using ConVar;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

// Token: 0x0200102A RID: 4138
public class RustEmojiLibrary : global::BaseScriptableObject
{
	// Token: 0x1700084C RID: 2124
	// (get) Token: 0x06006A55 RID: 27221 RVA: 0x002697C0 File Offset: 0x002679C0
	public static global::RustEmojiLibrary Instance
	{
		get
		{
			if (global::RustEmojiLibrary._instance == null)
			{
				global::RustEmojiLibrary._instance = FileSystem.Load<global::RustEmojiLibrary>("assets/content/ui/gameui/emoji/rustemojilibrary.asset", true);
				global::RustEmojiLibrary._instance.Prewarm();
			}
			return global::RustEmojiLibrary._instance;
		}
	}

	// Token: 0x06006A56 RID: 27222 RVA: 0x002697F0 File Offset: 0x002679F0
	private void Prewarm()
	{
		if (global::RustEmojiLibrary.hasPrewarmed)
		{
			return;
		}
		global::RustEmojiLibrary.hasPrewarmed = true;
		this.all.Clear();
		this.conditionalAccessOnly.Clear();
		foreach (global::RustEmojiConfig rustEmojiConfig in this.Configs)
		{
			if (!rustEmojiConfig.Hide)
			{
				this.all.Add(rustEmojiConfig.Source);
				if (rustEmojiConfig.Source.RequiredItem != null || rustEmojiConfig.Source.RequiredDLC != null)
				{
					this.conditionalAccessOnly.Add(rustEmojiConfig.Source);
				}
			}
		}
		foreach (global::ItemDefinition itemDefinition in global::ItemManager.itemList)
		{
			if (!itemDefinition.Hidden() && !(itemDefinition.iconSprite == null))
			{
				this.all.Add(new global::RustEmojiLibrary.EmojiSource
				{
					Name = itemDefinition.shortname,
					Type = global::RustEmojiLibrary.EmojiType.Item,
					Emoji = new global::EmojiResult[]
					{
						new global::EmojiResult
						{
							Sprite = itemDefinition.iconSprite
						}
					}
				});
			}
		}
	}

	// Token: 0x06006A57 RID: 27223 RVA: 0x0026993C File Offset: 0x00267B3C
	public bool TryGetEmoji(string key, out global::RustEmojiLibrary.EmojiSource er, out int skinVariantIndex, out int allIndex, bool serverSide = false)
	{
		er = default(global::RustEmojiLibrary.EmojiSource);
		skinVariantIndex = 0;
		allIndex = 0;
		this.Prewarm();
		foreach (global::RustEmojiLibrary.EmojiSource emojiSource in (serverSide ? this.conditionalAccessOnly : this.all))
		{
			if (emojiSource.Type != global::RustEmojiLibrary.EmojiType.Server || !ConVar.Global.blockServerEmoji)
			{
				if (emojiSource.StringMatch(key, out skinVariantIndex))
				{
					er = emojiSource;
					return true;
				}
				allIndex++;
			}
		}
		return false;
	}

	// Token: 0x06006A58 RID: 27224 RVA: 0x002699DC File Offset: 0x00267BDC
	public static void FindAllServerEmoji()
	{
		if (global::RustEmojiLibrary.hasLoaded)
		{
			return;
		}
		global::RustEmojiLibrary.hasLoaded = true;
		string serverFolder = ConVar.Server.GetServerFolder("serveremoji");
		if (!Directory.Exists(serverFolder))
		{
			return;
		}
		foreach (string text in Directory.EnumerateFiles(serverFolder))
		{
			try
			{
				FileInfo fileInfo = new FileInfo(text);
				bool flag = fileInfo.Extension == ".png";
				bool flag2 = fileInfo.Extension == ".jpg";
				if (!global::RustEmojiLibrary.CheckByteArray(fileInfo.Length))
				{
					Debug.Log(string.Format("{0} file size is too big for emoji, max file size is {1} bytes", serverFolder, 250000L));
				}
				else
				{
					byte[] data = File.ReadAllBytes(text);
					if (flag && !global::ImageProcessing.IsValidPNG(data, 256))
					{
						Debug.Log(text + " is an invalid png");
					}
					else if (flag2 && !global::ImageProcessing.IsValidJPG(data, 256))
					{
						Debug.Log(text + " is an invalid jpg");
					}
					else if (flag || flag2)
					{
						global::FileStorage.Type type = global::FileStorage.Type.jpg;
						if (flag)
						{
							type = global::FileStorage.Type.png;
						}
						uint crc = global::FileStorage.server.Store(data, type, global::RustEmojiLibrary.EmojiStorageNetworkId, 0U);
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text);
						if (!global::RustEmojiLibrary.allServerEmoji.ContainsKey(fileNameWithoutExtension))
						{
							Dictionary<string, global::RustEmojiLibrary.ServerEmojiConfig> dictionary = global::RustEmojiLibrary.allServerEmoji;
							string key = fileNameWithoutExtension;
							global::RustEmojiLibrary.ServerEmojiConfig value = new global::RustEmojiLibrary.ServerEmojiConfig
							{
								CRC = crc,
								FileType = type
							};
							dictionary.Add(key, value);
						}
					}
				}
			}
			catch (Exception arg)
			{
				Debug.Log(string.Format("Exception loading {0} - {1}", text, arg));
			}
		}
		global::RustEmojiLibrary.cachedServerList = new List<string>();
		foreach (KeyValuePair<string, global::RustEmojiLibrary.ServerEmojiConfig> keyValuePair in global::RustEmojiLibrary.allServerEmoji)
		{
			global::RustEmojiLibrary.cachedServerList.Add(keyValuePair.Key);
			List<string> list = global::RustEmojiLibrary.cachedServerList;
			global::RustEmojiLibrary.ServerEmojiConfig value = keyValuePair.Value;
			list.Add(value.CRC.ToString());
			List<string> list2 = global::RustEmojiLibrary.cachedServerList;
			int fileType = (int)keyValuePair.Value.FileType;
			list2.Add(fileType.ToString());
		}
	}

	// Token: 0x06006A59 RID: 27225 RVA: 0x00269C34 File Offset: 0x00267E34
	public static void ResetServerEmoji()
	{
		global::RustEmojiLibrary.hasLoaded = false;
		global::RustEmojiLibrary.allServerEmoji.Clear();
		global::RustEmojiLibrary.FindAllServerEmoji();
	}

	// Token: 0x06006A5A RID: 27226 RVA: 0x00269C4C File Offset: 0x00267E4C
	private static bool CheckByteArray(long arrayLength)
	{
		return arrayLength <= 250000L;
	}

	// Token: 0x06006A5B RID: 27227 RVA: 0x00269C5C File Offset: 0x00267E5C
	public static bool CheckByteArray(int arrayLength)
	{
		return (long)arrayLength <= 250000L;
	}

	// Token: 0x04005B25 RID: 23333
	public static NetworkableId EmojiStorageNetworkId = new NetworkableId(0UL);

	// Token: 0x04005B26 RID: 23334
	[HideInInspector]
	public global::RustEmojiConfig[] Configs;

	// Token: 0x04005B27 RID: 23335
	public RenderTextureDescriptor RenderTextureDesc = new RenderTextureDescriptor(256, 256, GraphicsFormat.R8G8B8A8_UNorm, 0);

	// Token: 0x04005B28 RID: 23336
	public int InitialPoolSize = 10;

	// Token: 0x04005B29 RID: 23337
	private List<global::RustEmojiLibrary.EmojiSource> all = new List<global::RustEmojiLibrary.EmojiSource>();

	// Token: 0x04005B2A RID: 23338
	private List<global::RustEmojiLibrary.EmojiSource> conditionalAccessOnly = new List<global::RustEmojiLibrary.EmojiSource>();

	// Token: 0x04005B2B RID: 23339
	public global::GameObjectRef VideoPlayerRef;

	// Token: 0x04005B2C RID: 23340
	private static global::RustEmojiLibrary _instance = null;

	// Token: 0x04005B2D RID: 23341
	private static bool hasPrewarmed = false;

	// Token: 0x04005B2E RID: 23342
	private const long MAX_FILE_SIZE_BYTES = 250000L;

	// Token: 0x04005B2F RID: 23343
	public const int MAX_TEX_SIZE_PIXELS = 256;

	// Token: 0x04005B30 RID: 23344
	public static Dictionary<string, global::RustEmojiLibrary.ServerEmojiConfig> allServerEmoji = new Dictionary<string, global::RustEmojiLibrary.ServerEmojiConfig>();

	// Token: 0x04005B31 RID: 23345
	private static bool hasLoaded = false;

	// Token: 0x04005B32 RID: 23346
	[NonSerialized]
	public static List<string> cachedServerList = new List<string>();

	// Token: 0x0200102B RID: 4139
	public enum EmojiType
	{
		// Token: 0x04005B34 RID: 23348
		Core,
		// Token: 0x04005B35 RID: 23349
		Item,
		// Token: 0x04005B36 RID: 23350
		Server
	}

	// Token: 0x0200102C RID: 4140
	[Serializable]
	public struct EmojiSource
	{
		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06006A5E RID: 27230 RVA: 0x00269CE0 File Offset: 0x00267EE0
		public bool HasSkinTone
		{
			get
			{
				return this.Emoji.Length > 1;
			}
		}

		// Token: 0x06006A5F RID: 27231 RVA: 0x00269CF0 File Offset: 0x00267EF0
		public global::EmojiResult GetEmojiIndex(int index)
		{
			return this.Emoji[Mathf.Clamp(index, 0, this.Emoji.Length - 1)];
		}

		// Token: 0x06006A60 RID: 27232 RVA: 0x00269D10 File Offset: 0x00267F10
		public bool CanBeUsedBy(global::BasePlayer p, ulong userId)
		{
			if (p != null && !p.DefaultSkinAccess)
			{
				return p.AllSkinsUnlocked;
			}
			if (this.RequiredDLC != null && !this.RequiredDLC.CanUse(p))
			{
				return false;
			}
			if (this.RequiredItem != null)
			{
				if (p == null)
				{
					p = global::BasePlayer.FindByID(userId);
				}
				return p != null && p.blueprints.CheckSkinOwnership(this.RequiredItem.id, p.userID);
			}
			return true;
		}

		// Token: 0x06006A61 RID: 27233 RVA: 0x00269DA4 File Offset: 0x00267FA4
		public bool StringMatch(string input, out int index)
		{
			index = 0;
			if (this.Name.Equals(input, StringComparison.CurrentCultureIgnoreCase))
			{
				return true;
			}
			for (int i = 0; i < this.Emoji.Length; i++)
			{
				if (string.Format("{0}+{1}", this.Name, i).Equals(input, StringComparison.CurrentCultureIgnoreCase))
				{
					index = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04005B37 RID: 23351
		public string Name;

		// Token: 0x04005B38 RID: 23352
		public global::RustEmojiLibrary.EmojiType Type;

		// Token: 0x04005B39 RID: 23353
		public global::EmojiResult[] Emoji;

		// Token: 0x04005B3A RID: 23354
		public global::SteamDLCItem RequiredDLC;

		// Token: 0x04005B3B RID: 23355
		public global::SteamInventoryItem RequiredItem;

		// Token: 0x04005B3C RID: 23356
		public uint ServerCrc;

		// Token: 0x04005B3D RID: 23357
		public global::FileStorage.Type ServerFileType;
	}

	// Token: 0x0200102D RID: 4141
	public struct ServerEmojiConfig
	{
		// Token: 0x04005B3E RID: 23358
		public uint CRC;

		// Token: 0x04005B3F RID: 23359
		public global::FileStorage.Type FileType;
	}
}
