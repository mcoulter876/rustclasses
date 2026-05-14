using System;
using System.Diagnostics;
using Facepunch;
using Rust;
using TMPro;
using UnityEngine;

// Token: 0x0200109F RID: 4255
public class ErrorText : MonoBehaviour
{
	// Token: 0x06006B0D RID: 27405 RVA: 0x0026B144 File Offset: 0x00269344
	public void OnEnable()
	{
		Facepunch.Output.OnMessage += this.CaptureLog;
	}

	// Token: 0x06006B0E RID: 27406 RVA: 0x0026B158 File Offset: 0x00269358
	public void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		Facepunch.Output.OnMessage -= this.CaptureLog;
	}

	// Token: 0x06006B0F RID: 27407 RVA: 0x0026B174 File Offset: 0x00269374
	internal void CaptureLog(string error, string stacktrace, LogType type)
	{
		if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert)
		{
			return;
		}
		if (this.text == null)
		{
			return;
		}
		TextMeshProUGUI textMeshProUGUI = this.text;
		textMeshProUGUI.text = string.Concat(new string[]
		{
			textMeshProUGUI.text,
			error,
			"\n",
			stacktrace,
			"\n\n"
		});
		if (this.text.text.Length > this.maxLength)
		{
			this.text.text = this.text.text.Substring(this.text.text.Length - this.maxLength, this.maxLength);
		}
		this.stopwatch = Stopwatch.StartNew();
	}

	// Token: 0x06006B10 RID: 27408 RVA: 0x0026B230 File Offset: 0x00269430
	protected void Update()
	{
		if (this.stopwatch != null && this.stopwatch.Elapsed.TotalSeconds > 30.0)
		{
			this.text.text = string.Empty;
			this.stopwatch = null;
		}
	}

	// Token: 0x04005E72 RID: 24178
	public TextMeshProUGUI text;

	// Token: 0x04005E73 RID: 24179
	public int maxLength = 1024;

	// Token: 0x04005E74 RID: 24180
	private Stopwatch stopwatch;
}
