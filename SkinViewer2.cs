using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch;
using Rust.UI.MainMenu;
using Rust.Workshop;
using UnityEngine;

// Token: 0x0200002A RID: 42
public class SkinViewer2 : SingletonComponent<global::SkinViewer2>
{
	// Token: 0x1700003A RID: 58
	// (get) Token: 0x0600009E RID: 158 RVA: 0x000040F8 File Offset: 0x000022F8
	// (set) Token: 0x0600009F RID: 159 RVA: 0x00004100 File Offset: 0x00002300
	public GameObject currentSkinGameObject { get; private set; }

	// Token: 0x1700003B RID: 59
	// (get) Token: 0x060000A0 RID: 160 RVA: 0x0000410C File Offset: 0x0000230C
	public bool IsOpen
	{
		get
		{
			return this.parent.activeSelf;
		}
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x0000411C File Offset: 0x0000231C
	protected override void Awake()
	{
		base.Awake();
		this.parent.SetActive(false);
		Rust.UI.MainMenu.UI_MenuManager.OnOpenStateChanged = (Action)Delegate.Combine(Rust.UI.MainMenu.UI_MenuManager.OnOpenStateChanged, new Action(this.OnMenuOpenStateChanged));
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00004150 File Offset: 0x00002350
	protected override void OnDestroy()
	{
		Rust.UI.MainMenu.UI_MenuManager.OnOpenStateChanged = (Action)Delegate.Remove(Rust.UI.MainMenu.UI_MenuManager.OnOpenStateChanged, new Action(this.OnMenuOpenStateChanged));
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00004174 File Offset: 0x00002374
	public bool TrySet(CoverImage target, IPlayerItemDefinition playerItemDef, Action<bool> skinLoadCallback)
	{
		if (playerItemDef == null)
		{
			return false;
		}
		global::ItemDefinition itemDef;
		if (!global::ItemSkinDirectory.TryGetItemFromDefinitionID(playerItemDef.DefinitionId, out itemDef))
		{
			string text = playerItemDef.ItemShortName;
			if (text == "lr300.item")
			{
				text = "rifle.lr300";
			}
			if (!string.IsNullOrEmpty(text))
			{
				itemDef = global::ItemManager.FindItemDefinition(text);
			}
		}
		return this.TrySet(target, itemDef, playerItemDef.DefinitionId, playerItemDef.WorkshopId, skinLoadCallback);
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x000041D4 File Offset: 0x000023D4
	public bool TrySet(CoverImage target, global::ItemDefinition itemDef, int skinID, ulong workshopID, Action<bool> skinLoadCallback)
	{
		GameObject gameObject = null;
		bool flag = false;
		foreach (global::SkinViewerRenderSettings skinViewerRenderSettings in this.renderSettings)
		{
			if (!(skinViewerRenderSettings == null))
			{
				if ((itemDef != null && skinViewerRenderSettings.ItemDefinition == itemDef) || (skinID != 0 && skinViewerRenderSettings.itemID == skinID))
				{
					gameObject = skinViewerRenderSettings.gameObject;
					skinViewerRenderSettings.gameObject.SetActive(true);
					if (skinViewerRenderSettings.CustomLightingRig != null)
					{
						skinViewerRenderSettings.CustomLightingRig.gameObject.SetActive(true);
						flag = true;
					}
				}
				else
				{
					skinViewerRenderSettings.gameObject.SetActive(false);
				}
			}
		}
		this.defaultLightingRig.gameObject.SetActive(!flag);
		if (gameObject == null)
		{
			Action<bool> skinLoadCallback2 = skinLoadCallback;
			if (skinLoadCallback2 != null)
			{
				skinLoadCallback2(false);
			}
			return false;
		}
		this.targetImage = target;
		this.RefreshRenderTexture();
		this.parent.SetActive(true);
		this.currentSkinGameObject = gameObject;
		global::ItemSkinDirectory.Skin skin2 = global::ItemSkinDirectory.FindByInventoryDefinitionId(skinID);
		Rust.Workshop.WorkshopSkin.Reset(base.gameObject);
		if (workshopID != 0UL)
		{
			if (skin2.id == 0)
			{
				Rust.Workshop.WorkshopSkin.Apply(gameObject, workshopID, delegate(Skin skin)
				{
					if (!this.IsOpen)
					{
						return;
					}
					this.RemoveMipMapLimit(skin);
					Action<bool> skinLoadCallback5 = skinLoadCallback;
					if (skinLoadCallback5 == null)
					{
						return;
					}
					skinLoadCallback5(true);
				}, null);
			}
			else if (skin2.id == skinID)
			{
				(skin2.invItem as global::ItemSkin).ApplySkin(gameObject);
				Action<bool> skinLoadCallback3 = skinLoadCallback;
				if (skinLoadCallback3 != null)
				{
					skinLoadCallback3(true);
				}
			}
		}
		else
		{
			if (skin2.id == skinID)
			{
				global::ItemSkin itemSkin = skin2.invItem as global::ItemSkin;
				if (itemSkin != null)
				{
					itemSkin.ApplySkin(gameObject);
				}
			}
			Action<bool> skinLoadCallback4 = skinLoadCallback;
			if (skinLoadCallback4 != null)
			{
				skinLoadCallback4(true);
			}
		}
		return true;
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x000043A8 File Offset: 0x000025A8
	private void RemoveMipMapLimit(Skin skin)
	{
		foreach (Texture2D texture2D in skin.GetAllTextures())
		{
			if (texture2D.isReadable)
			{
				texture2D.requestedMipmapLevel = 0;
				texture2D.ignoreMipmapLimit = true;
			}
		}
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00004404 File Offset: 0x00002604
	public void RefreshRenderTexture()
	{
		if (this.targetImage == null)
		{
			return;
		}
		int num = 1920;
		int num2 = 1080;
		if (this.cam.targetTexture != null && this.cam.targetTexture.width == num && this.cam.targetTexture.height == num2)
		{
			this.targetImage.texture = this.cam.targetTexture;
			return;
		}
		if (this.cam.targetTexture != null)
		{
			this.cam.targetTexture.Release();
			UnityEngine.Object.Destroy(this.cam.targetTexture);
		}
		RenderTexture renderTexture = new RenderTexture(num, num2, 16)
		{
			useMipMap = true,
			autoGenerateMips = true,
			filterMode = FilterMode.Trilinear
		};
		this.cam.targetTexture = renderTexture;
		this.cam.pixelRect = new Rect(0f, 0f, (float)num, (float)num2);
		this.targetImage.texture = renderTexture;
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00004504 File Offset: 0x00002704
	public void Close()
	{
		this.parent.SetActive(false);
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00004514 File Offset: 0x00002714
	public static bool ShouldShow3DSkin(IPlayerItemDefinition playerItemDef)
	{
		if (!SingletonComponent<global::SkinViewer2>.Instance)
		{
			return false;
		}
		if (playerItemDef == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(playerItemDef.ItemShortName))
		{
			string text = playerItemDef.ItemShortName;
			if (text == "lr300.item")
			{
				text = "rifle.lr300";
			}
			if (global::ItemManager.FindItemDefinition(text) != null)
			{
				return true;
			}
		}
		return SingletonComponent<global::SkinViewer2>.Instance.renderSettings.FirstOrDefault((global::SkinViewerRenderSettings x) => x.itemID == playerItemDef.DefinitionId) != null;
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x000045A8 File Offset: 0x000027A8
	private void OnMenuOpenStateChanged()
	{
		if (!global::MainMenu.IsOpen())
		{
			this.Close();
		}
	}

	// Token: 0x060000AA RID: 170 RVA: 0x000045B8 File Offset: 0x000027B8
	[ClientVar(ClientAdmin = true)]
	public static void printSupportedItems(ConsoleSystem.Arg arg)
	{
		using (TextTable textTable = Pool.Get<TextTable>())
		{
			textTable.AddColumns(new string[]
			{
				"Item",
				"Name"
			});
			foreach (global::SkinViewerRenderSettings skinViewerRenderSettings in SingletonComponent<global::SkinViewer2>.Instance.renderSettings)
			{
				global::ItemDefinition itemDefinition = skinViewerRenderSettings.ItemDefinition;
				textTable.AddRow(new string[]
				{
					itemDefinition.shortname,
					itemDefinition.displayName.english
				});
			}
			arg.ReplyWith(textTable.ToString());
		}
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00004678 File Offset: 0x00002878
	public static GameObject GetCurrentSkinGameObject()
	{
		for (int i = 0; i < SingletonComponent<global::SkinViewer2>.Instance.renderSettings.Count; i++)
		{
			GameObject gameObject = SingletonComponent<global::SkinViewer2>.Instance.renderSettings[i].gameObject;
			if (gameObject != null && gameObject.activeInHierarchy)
			{
				return gameObject;
			}
		}
		return null;
	}

	// Token: 0x060000AC RID: 172 RVA: 0x000046CC File Offset: 0x000028CC
	public static void OnEnteredFullScreen()
	{
		global::SkinViewer2.GetCurrentSkinGameObject().BroadcastMessage("OnEnteredFullScreen", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x060000AD RID: 173 RVA: 0x000046E0 File Offset: 0x000028E0
	public static void OnExitFullScreen()
	{
		GameObject currentSkinGameObject = global::SkinViewer2.GetCurrentSkinGameObject();
		if (currentSkinGameObject != null)
		{
			currentSkinGameObject.BroadcastMessage("OnExitFullScreen", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000074 RID: 116
	public Camera cam;

	// Token: 0x04000075 RID: 117
	[SerializeField]
	private GameObject parent;

	// Token: 0x04000076 RID: 118
	[SerializeField]
	private GameObject modelsParent;

	// Token: 0x04000077 RID: 119
	[SerializeField]
	private GameObject defaultLightingRig;

	// Token: 0x04000078 RID: 120
	public List<global::SkinViewerRenderSettings> renderSettings;

	// Token: 0x04000079 RID: 121
	private CoverImage targetImage;

	// Token: 0x0400007A RID: 122
	private static ItemSchema.Item[] schemaItems;
}
