using System;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020010A7 RID: 4263
public class FPSText : MonoBehaviour
{
	// Token: 0x06006B1B RID: 27419 RVA: 0x0026B400 File Offset: 0x00269600
	protected void Update()
	{
		if (this.fpsTimer.Elapsed.TotalSeconds < 0.5)
		{
			return;
		}
		this.text.enabled = true;
		this.fpsTimer.Reset();
		this.fpsTimer.Start();
		string text = global::Performance.current.frameRate.ToString() + " FPS";
		this.text.text = text;
	}

	// Token: 0x04005E90 RID: 24208
	public Text text;

	// Token: 0x04005E91 RID: 24209
	private Stopwatch fpsTimer = Stopwatch.StartNew();
}
