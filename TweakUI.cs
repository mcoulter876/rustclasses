using System;
using UnityEngine;

// Token: 0x02001194 RID: 4500
public class TweakUI : SingletonComponent<global::TweakUI>
{
	// Token: 0x06006CC3 RID: 27843 RVA: 0x0027027C File Offset: 0x0026E47C
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F2) && this.CanToggle())
		{
			this.SetVisible(!global::TweakUI.isOpen);
		}
	}

	// Token: 0x06006CC4 RID: 27844 RVA: 0x002702A0 File Offset: 0x0026E4A0
	protected bool CanToggle()
	{
		return global::LevelManager.isLoaded;
	}

	// Token: 0x06006CC5 RID: 27845 RVA: 0x002702AC File Offset: 0x0026E4AC
	public void SetVisible(bool b)
	{
		if (b)
		{
			global::TweakUI.isOpen = true;
			return;
		}
		global::TweakUI.isOpen = false;
		ConsoleSystem.Run(ConsoleSystem.Option.Client, "writecfg", Array.Empty<object>());
	}

	// Token: 0x04006484 RID: 25732
	public static bool isOpen;
}
