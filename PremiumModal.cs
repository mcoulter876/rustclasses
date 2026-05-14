using System;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001197 RID: 4503
public class PremiumModal : SingletonComponent<global::PremiumModal>
{
	// Token: 0x06006CCF RID: 27855 RVA: 0x0027033C File Offset: 0x0026E53C
	public void Open()
	{
	}

	// Token: 0x06006CD0 RID: 27856 RVA: 0x00270340 File Offset: 0x0026E540
	public void Close()
	{
	}

	// Token: 0x06006CD1 RID: 27857 RVA: 0x00270344 File Offset: 0x0026E544
	private void UpdateInfo()
	{
	}

	// Token: 0x06006CD2 RID: 27858 RVA: 0x00270348 File Offset: 0x0026E548
	public void RefreshButtonClicked()
	{
	}

	// Token: 0x0400648F RID: 25743
	public RustText UsernameLabel;

	// Token: 0x04006490 RID: 25744
	public RustText MoneyLabel;

	// Token: 0x04006491 RID: 25745
	public RustText ActiveStatusLabel;

	// Token: 0x04006492 RID: 25746
	public RawImage ProfilePicture;

	// Token: 0x04006493 RID: 25747
	public RustButton RefreshButton;

	// Token: 0x04006494 RID: 25748
	public Translate.Phrase ActivePhrase;

	// Token: 0x04006495 RID: 25749
	public Translate.Phrase InactivePhrase;

	// Token: 0x04006496 RID: 25750
	public Translate.Phrase SearchingPhrase;

	// Token: 0x04006497 RID: 25751
	public static Translate.Phrase ErrorPhrase = new Translate.Phrase("premium.error", "Error");

	// Token: 0x04006498 RID: 25752
	public GameObject[] BackgroundImages;

	// Token: 0x04006499 RID: 25753
	public static TimeSpan ButtonTimeout = TimeSpan.FromSeconds(65.0);
}
