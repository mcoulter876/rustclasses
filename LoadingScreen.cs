using System;
using Rust.UI;
using SoftMasking;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200117F RID: 4479
public class LoadingScreen : SingletonComponent<global::LoadingScreen>
{
	// Token: 0x1700085F RID: 2143
	// (get) Token: 0x06006C73 RID: 27763 RVA: 0x0026EF90 File Offset: 0x0026D190
	public static bool isOpen
	{
		get
		{
			return SingletonComponent<global::LoadingScreen>.Instance != null && SingletonComponent<global::LoadingScreen>.Instance._isOpen;
		}
	}

	// Token: 0x17000860 RID: 2144
	// (get) Token: 0x06006C75 RID: 27765 RVA: 0x0026EFB4 File Offset: 0x0026D1B4
	// (set) Token: 0x06006C74 RID: 27764 RVA: 0x0026EFAC File Offset: 0x0026D1AC
	public static string Text { get; private set; }

	// Token: 0x06006C76 RID: 27766 RVA: 0x0026EFBC File Offset: 0x0026D1BC
	public static void Update(string strType)
	{
	}

	// Token: 0x06006C77 RID: 27767 RVA: 0x0026EFC0 File Offset: 0x0026D1C0
	public static void Update(string strType, string strSubtitle)
	{
	}

	// Token: 0x04006414 RID: 25620
	private bool _isOpen;

	// Token: 0x04006416 RID: 25622
	[Header("Loading Screen References - UI")]
	public Canvas canvas;

	// Token: 0x04006417 RID: 25623
	public CanvasGroup panel;

	// Token: 0x04006418 RID: 25624
	public CanvasGroup blackout;

	// Token: 0x04006419 RID: 25625
	public global::NeedsCursor needsCursor;

	// Token: 0x0400641A RID: 25626
	public SoftMask softMask;

	// Token: 0x0400641B RID: 25627
	public TextMeshProUGUI title;

	// Token: 0x0400641C RID: 25628
	public TextMeshProUGUI subtitle;

	// Token: 0x0400641D RID: 25629
	public RawImage backgroundImage;

	// Token: 0x0400641E RID: 25630
	public Texture2D defaultBackground;

	// Token: 0x0400641F RID: 25631
	public GameObject infoHeader;

	// Token: 0x04006420 RID: 25632
	public GameObject demoBlock;

	// Token: 0x04006421 RID: 25633
	public GameObject serverBlock;

	// Token: 0x04006422 RID: 25634
	public RustButton cancelButton;

	// Token: 0x04006423 RID: 25635
	[Header("Loading Screen References - Server Info")]
	public RustText serverName;

	// Token: 0x04006424 RID: 25636
	public RustText serverPlayers;

	// Token: 0x04006425 RID: 25637
	public RustText serverMode;

	// Token: 0x04006426 RID: 25638
	public RustText serverMap;

	// Token: 0x04006427 RID: 25639
	public RustText serverWiped;

	// Token: 0x04006428 RID: 25640
	public HttpImage serverLogoImage;

	// Token: 0x04006429 RID: 25641
	public global::ServerBrowserTagList serverTags;

	// Token: 0x0400642A RID: 25642
	[Header("Loading Screen References - Demo Info")]
	public RustText demoName;

	// Token: 0x0400642B RID: 25643
	public RustText demoLength;

	// Token: 0x0400642C RID: 25644
	public RustText demoDate;

	// Token: 0x0400642D RID: 25645
	public RustText demoMap;

	// Token: 0x0400642E RID: 25646
	[Header("Loading Screen References - Tips and Warnings")]
	public global::MenuTip menuTip;

	// Token: 0x0400642F RID: 25647
	public GameObject performanceWarning;

	// Token: 0x04006430 RID: 25648
	public GameObject pingWarning;

	// Token: 0x04006431 RID: 25649
	public RustText pingWarningText;

	// Token: 0x04006432 RID: 25650
	[Header("Loading Screen References - Audio")]
	public AudioSource music;

	// Token: 0x04006433 RID: 25651
	[Tooltip("Ping must be at least this many ms higher than the server browser ping")]
	[Header("Loading Screen References - Settings")]
	public int minPingDiffToShowWarning = 50;

	// Token: 0x04006434 RID: 25652
	[Tooltip("Ping must be this many times higher than the server browser ping")]
	public float pingDiffFactorToShowWarning = 2f;

	// Token: 0x04006435 RID: 25653
	[Tooltip("Number of ping samples required before showing the warning")]
	public int requiredPingSampleCount = 10;

	// Token: 0x04006436 RID: 25654
	public static Translate.Phrase pingWarningPhrase = new Translate.Phrase("loading.ping-warning", "<color=#FFF><size=20>PING WARNING</size></color>\nThis server's ping on the server browser ({0} ms) is much lower than the ping you are getting after connecting to the server ({1} ms). This could mean that this server is located far away and you will have a less than ideal playing experience while on this server.");

	// Token: 0x04006437 RID: 25655
	public static Translate.Phrase vanillaPhrase = new Translate.Phrase("loading.mode.vanilla", "vanilla");
}
