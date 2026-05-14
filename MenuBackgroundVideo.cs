using System;
using System.Collections;
using System.IO;
using System.Linq;
using Rust;
using UnityEngine;
using UnityEngine.Video;

// Token: 0x02001183 RID: 4483
public class MenuBackgroundVideo : SingletonComponent<global::MenuBackgroundVideo>
{
	// Token: 0x06006C7E RID: 27774 RVA: 0x0026F04C File Offset: 0x0026D24C
	protected override void Awake()
	{
		base.Awake();
		if (global::MenuBackgroundVideo.RestrictMP4)
		{
			this.forceWebmOnly = true;
		}
		this._videoPlayer = base.GetComponent<VideoPlayer>();
		this._videoPlayer.source = VideoSource.Url;
		if (UnityEngine.Application.platform == RuntimePlatform.LinuxPlayer || UnityEngine.Application.platform == RuntimePlatform.LinuxEditor)
		{
			this.forceWebmOnly = true;
		}
		this._videoPlayer.errorReceived += this.OnVideoError;
		this.LoadVideoList();
		this.NextVideo();
	}

	// Token: 0x06006C7F RID: 27775 RVA: 0x0026F0C4 File Offset: 0x0026D2C4
	private void OnVideoError(VideoPlayer source, string message)
	{
		this.errored = true;
		this.forceWebmOnly = true;
		this._videoPlayer.Stop();
		this.NextVideo();
	}

	// Token: 0x06006C80 RID: 27776 RVA: 0x0026F0E8 File Offset: 0x0026D2E8
	public void LoadVideoList()
	{
		string path = Path.Combine(UnityEngine.Application.streamingAssetsPath, "MenuVideo");
		string path2 = Path.Combine(path, "mp4");
		string path3 = Path.Combine(path, "webm");
		if (Directory.Exists(path2))
		{
			this.mp4Videos = (from x in Directory.EnumerateFiles(path2, "*.mp4")
			orderby Guid.NewGuid()
			select x).ToArray<string>();
		}
		else
		{
			this.mp4Videos = Array.Empty<string>();
		}
		if (Directory.Exists(path3))
		{
			this.webmVideos = (from x in Directory.EnumerateFiles(path3, "*.webm")
			orderby Guid.NewGuid()
			select x).ToArray<string>();
			return;
		}
		this.webmVideos = Array.Empty<string>();
	}

	// Token: 0x06006C81 RID: 27777 RVA: 0x0026F1B8 File Offset: 0x0026D3B8
	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.Keypad2))
		{
			this.LoadVideoList();
		}
		if (Input.GetKeyDown(KeyCode.Keypad1))
		{
			this.NextVideo();
		}
	}

	// Token: 0x06006C82 RID: 27778 RVA: 0x0026F1E0 File Offset: 0x0026D3E0
	private void NextVideo()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		this.errored = false;
		string[] array = this.forceWebmOnly ? this.webmVideos : this.mp4Videos;
		if (array.Length == 0)
		{
			Debug.LogWarning("[MenuBackgroundVideo] No available videos to play.");
			return;
		}
		string[] array2 = array;
		int num = this.index;
		this.index = num + 1;
		string str = array2[num % array.Length];
		if (!this.forceWebmOnly && Global.LaunchCountThisVersion <= 3)
		{
			string text = this.mp4Videos.FirstOrDefault((string x) => x.EndsWith("whatsnew.mp4", StringComparison.OrdinalIgnoreCase));
			if (!string.IsNullOrEmpty(text))
			{
				str = text;
			}
		}
		this._videoPlayer.url = "file://" + str;
		this._videoPlayer.Play();
	}

	// Token: 0x06006C83 RID: 27779 RVA: 0x0026F2A0 File Offset: 0x0026D4A0
	internal IEnumerator ReadyVideo()
	{
		if (this.errored)
		{
			yield break;
		}
		if (this._videoPlayer == null)
		{
			this._videoPlayer = base.GetComponent<VideoPlayer>();
		}
		this.NextVideo();
		while (!this._videoPlayer.isPrepared)
		{
			if (this.errored)
			{
				yield break;
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x06006C84 RID: 27780 RVA: 0x0026F2B0 File Offset: 0x0026D4B0
	[ClientVar]
	public static void ForceNextVideo()
	{
		global::MenuBackgroundVideo[] array = UnityEngine.Object.FindObjectsOfType<global::MenuBackgroundVideo>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].NextVideo();
		}
	}

	// Token: 0x06006C85 RID: 27781 RVA: 0x0026F2DC File Offset: 0x0026D4DC
	[ClientVar]
	public static void EmulateError()
	{
		UnityEngine.Object.FindObjectOfType<global::MenuBackgroundVideo>().OnVideoError(null, null);
	}

	// Token: 0x0400644F RID: 25679
	[ClientVar]
	public static bool RestrictMP4 = true;

	// Token: 0x04006450 RID: 25680
	private int index;

	// Token: 0x04006451 RID: 25681
	private bool errored;

	// Token: 0x04006452 RID: 25682
	private string[] mp4Videos;

	// Token: 0x04006453 RID: 25683
	private string[] webmVideos;

	// Token: 0x04006454 RID: 25684
	private bool forceWebmOnly;

	// Token: 0x04006455 RID: 25685
	private VideoPlayer _videoPlayer;
}
