using System;
using ConVar;
using Rust.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// Token: 0x02001032 RID: 4146
public class UIChat : PriorityListComponent<global::UIChat>
{
	// Token: 0x04005B4D RID: 23373
	public GameObject inputArea;

	// Token: 0x04005B4E RID: 23374
	public GameObject chatArea;

	// Token: 0x04005B4F RID: 23375
	public TMP_InputField inputField;

	// Token: 0x04005B50 RID: 23376
	public TextMeshProUGUI channelLabel;

	// Token: 0x04005B51 RID: 23377
	public ScrollRect scrollRect;

	// Token: 0x04005B52 RID: 23378
	public CanvasGroup canvasGroup;

	// Token: 0x04005B53 RID: 23379
	public bool allowOpeningWhileCursorVisible;

	// Token: 0x04005B54 RID: 23380
	public global::GameObjectRef chatItemPlayer;

	// Token: 0x04005B55 RID: 23381
	public GameObject userPopup;

	// Token: 0x04005B56 RID: 23382
	public global::EmojiGallery emojiGallery;

	// Token: 0x04005B57 RID: 23383
	public GameObject dmPicker;

	// Token: 0x04005B58 RID: 23384
	public GameObject dmNameSection;

	// Token: 0x04005B59 RID: 23385
	public RustText dmName;

	// Token: 0x04005B5A RID: 23386
	public CanvasGroup backgroundCanvasGroup;

	// Token: 0x04005B5B RID: 23387
	public int maxMessageCount = 16;

	// Token: 0x04005B5C RID: 23388
	public bool fadeOutMessages = true;

	// Token: 0x04005B5D RID: 23389
	public bool enableSingleChannel;

	// Token: 0x04005B5E RID: 23390
	public ConVar.Chat.ChatChannel singleChannel;

	// Token: 0x04005B5F RID: 23391
	public global::UIFriendsList friendsList;

	// Token: 0x04005B60 RID: 23392
	[Tooltip("Disable the text input field rather than hiding it.")]
	[Header("Disable Settings")]
	public bool useDisable;

	// Token: 0x04005B61 RID: 23393
	public RustInput rustInput;

	// Token: 0x04005B62 RID: 23394
	[FormerlySerializedAs("forceOpen")]
	public bool isMainMenuChat;
}
