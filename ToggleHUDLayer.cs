using System;
using Facepunch.Extend;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001190 RID: 4496
public class ToggleHUDLayer : MonoBehaviour, IClientComponent
{
	// Token: 0x06006CB4 RID: 27828 RVA: 0x0027002C File Offset: 0x0026E22C
	protected void OnEnable()
	{
		global::UIHUD instance = SingletonComponent<global::UIHUD>.Instance;
		if (instance != null)
		{
			Transform transform = instance.transform.FindChildRecursive(this.hudComponentName);
			if (transform != null)
			{
				this.toggleControl.isOn = transform.gameObject.activeSelf;
				return;
			}
			Debug.LogWarning(base.GetType().Name + ": Couldn't find child: " + this.hudComponentName);
		}
	}

	// Token: 0x06006CB5 RID: 27829 RVA: 0x0027009C File Offset: 0x0026E29C
	public void OnToggleChanged()
	{
		ConsoleSystem.Run(ConsoleSystem.Option.Client, "global.hudcomponent", new object[]
		{
			this.hudComponentName,
			this.toggleControl.isOn
		});
	}

	// Token: 0x0400647A RID: 25722
	public Toggle toggleControl;

	// Token: 0x0400647B RID: 25723
	public TextMeshProUGUI textControl;

	// Token: 0x0400647C RID: 25724
	public string hudComponentName;
}
