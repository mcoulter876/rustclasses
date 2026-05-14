using System;
using Rust.UI;
using UnityEngine;

// Token: 0x02001100 RID: 4352
public class ChangelogButton : MonoBehaviour
{
	// Token: 0x06006BC0 RID: 27584 RVA: 0x0026D4CC File Offset: 0x0026B6CC
	private void Update()
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(false);
		if (activeGameMode != null)
		{
			if (this.CanvasGroup.alpha != 1f)
			{
				this.CanvasGroup.alpha = 1f;
				this.CanvasGroup.blocksRaycasts = true;
				this.Button.Text.SetPhrase(new Translate.Phrase(activeGameMode.shortname, activeGameMode.shortname), Array.Empty<object>());
				return;
			}
		}
		else if (this.CanvasGroup.alpha != 0f)
		{
			this.CanvasGroup.alpha = 0f;
			this.CanvasGroup.blocksRaycasts = false;
		}
	}

	// Token: 0x04006123 RID: 24867
	public RustButton Button;

	// Token: 0x04006124 RID: 24868
	public CanvasGroup CanvasGroup;
}
