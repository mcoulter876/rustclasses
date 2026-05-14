using System;
using System.Linq;
using UnityEngine;

// Token: 0x02000AB0 RID: 2736
public class GameModeObjectToggle : global::BaseMonoBehaviour
{
	// Token: 0x0600551A RID: 21786 RVA: 0x001E5174 File Offset: 0x001E3374
	public void Awake()
	{
		this.SetToggle(this.defaultState);
		global::BaseGameMode.GameModeChanged += this.OnGameModeChanged;
	}

	// Token: 0x0600551B RID: 21787 RVA: 0x001E5194 File Offset: 0x001E3394
	public void OnDestroy()
	{
		global::BaseGameMode.GameModeChanged -= this.OnGameModeChanged;
	}

	// Token: 0x0600551C RID: 21788 RVA: 0x001E51A8 File Offset: 0x001E33A8
	public void OnGameModeChanged(global::BaseGameMode newGameMode)
	{
		bool toggle = this.ShouldBeVisible(newGameMode);
		this.SetToggle(toggle);
	}

	// Token: 0x0600551D RID: 21789 RVA: 0x001E51C4 File Offset: 0x001E33C4
	public void SetToggle(bool wantsOn)
	{
		foreach (GameObject gameObject in this.toToggle)
		{
			if (gameObject != null)
			{
				gameObject.SetActive(wantsOn);
			}
		}
	}

	// Token: 0x0600551E RID: 21790 RVA: 0x001E51FC File Offset: 0x001E33FC
	public bool ShouldBeVisible(global::BaseGameMode newGameMode)
	{
		if (newGameMode == null)
		{
			return this.defaultState;
		}
		return (this.tagsToDisable.Length == 0 || (!newGameMode.HasAnyGameModeTag(this.tagsToDisable) && !this.tagsToDisable.Contains("*"))) && ((this.gameModeTags.Length != 0 && (newGameMode.HasAnyGameModeTag(this.gameModeTags) || this.gameModeTags.Contains("*"))) || this.defaultState);
	}

	// Token: 0x040042EF RID: 17135
	public string[] gameModeTags;

	// Token: 0x040042F0 RID: 17136
	public string[] tagsToDisable;

	// Token: 0x040042F1 RID: 17137
	public GameObject[] toToggle;

	// Token: 0x040042F2 RID: 17138
	public bool defaultState;
}
