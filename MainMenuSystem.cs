using System;
using System.Collections.Generic;
using Development.Attributes;
using Rust.UI;
using UnityEngine;

// Token: 0x02001180 RID: 4480
[Development.Attributes.ResetStaticFields]
public class MainMenuSystem : SingletonComponent<global::MainMenuSystem>
{
	// Token: 0x04006438 RID: 25656
	public static bool isOpen = true;

	// Token: 0x04006439 RID: 25657
	public static Action OnOpenStateChanged;

	// Token: 0x0400643A RID: 25658
	public RustButton SessionButton;

	// Token: 0x0400643B RID: 25659
	public GameObject SessionPanel;

	// Token: 0x0400643C RID: 25660
	public GameObject NewsStoriesAlert;

	// Token: 0x0400643D RID: 25661
	public GameObject ItemStoreAlert;

	// Token: 0x0400643E RID: 25662
	public GameObject CompanionAlert;

	// Token: 0x0400643F RID: 25663
	public GameObject DemoBrowser;

	// Token: 0x04006440 RID: 25664
	public GameObject DemoBrowserButton;

	// Token: 0x04006441 RID: 25665
	public GameObject SuicideButton;

	// Token: 0x04006442 RID: 25666
	public GameObject EndDemoButton;

	// Token: 0x04006443 RID: 25667
	public List<GameObject> ReturnToOptionsPanels;

	// Token: 0x04006444 RID: 25668
	public RustButton OptionsButton;

	// Token: 0x04006445 RID: 25669
	public GameObject ReflexModeOption;

	// Token: 0x04006446 RID: 25670
	public GameObject ReflexLatencyMarkerOption;

	// Token: 0x04006447 RID: 25671
	[SerializeField]
	private GameObject QuitConfirmation;

	// Token: 0x04006448 RID: 25672
	public GameObject QuitTutorialOption;

	// Token: 0x04006449 RID: 25673
	[SerializeField]
	private GameObject Connection;

	// Token: 0x0400644A RID: 25674
	[SerializeField]
	private global::UISafeZoneWarning safeZoneWarning;
}
