using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Facepunch;
using Facepunch.Extend;
using Facepunch.Flexbox;
using Facepunch.Math;
using Facepunch.Models;
using Facepunch.Rust;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02001188 RID: 4488
public class NewsSource : MonoBehaviour
{
	// Token: 0x06006C98 RID: 27800 RVA: 0x0026F4B8 File Offset: 0x0026D6B8
	public void Awake()
	{
		Facepunch.Rust.EventRecord eventRecord = Facepunch.Rust.EventRecord.New("news", false);
		eventRecord.AddField("action", "view");
		eventRecord.Submit();
	}

	// Token: 0x06006C99 RID: 27801 RVA: 0x0026F4DC File Offset: 0x0026D6DC
	public void OnEnable()
	{
		if (global::SteamNewsSource.Stories == null || global::SteamNewsSource.Stories.Length == 0)
		{
			return;
		}
		this.SetStory(global::SteamNewsSource.Stories[0]);
	}

	// Token: 0x06006C9A RID: 27802 RVA: 0x0026F500 File Offset: 0x0026D700
	public void SetStory(global::SteamNewsSource.Story story)
	{
		global::NewsSource.<>c__DisplayClass13_0 CS$<>8__locals1 = new global::NewsSource.<>c__DisplayClass13_0();
		CS$<>8__locals1.story = story;
		PlayerPrefs.SetInt("lastNewsDate", CS$<>8__locals1.story.date);
		this.container.DestroyAllChildren(false);
		this.title.text = CS$<>8__locals1.story.name;
		this.authorName.text = "by " + CS$<>8__locals1.story.author;
		string str = ((long)(Epoch.Current - CS$<>8__locals1.story.date)).FormatSecondsLong();
		this.date.text = "Posted " + str + " ago";
		this.button.onClick.RemoveAllListeners();
		this.button.onClick.AddListener(delegate()
		{
			Facepunch.Models.Manifest.NewsInfo.BlogInfo blogInfo2 = base.<SetStory>g__GetBlogPost|1();
			string text2 = ((blogInfo2 != null) ? blogInfo2.Url : null) ?? CS$<>8__locals1.story.url;
			Debug.Log("Opening URL: " + text2);
			UnityEngine.Application.OpenURL(text2);
		});
		Facepunch.Models.Manifest.NewsInfo.BlogInfo blogInfo = CS$<>8__locals1.<SetStory>g__GetBlogPost|1();
		string text = (blogInfo != null) ? blogInfo.HeaderImage : null;
		global::NewsSource.ParagraphBuilder paragraphBuilder = global::NewsSource.ParagraphBuilder.New();
		this.ParseBbcode(ref paragraphBuilder, CS$<>8__locals1.story.text, ref text, 0);
		this.AppendParagraph(ref paragraphBuilder);
		if (text != null)
		{
			this.coverImage.Load(text);
		}
	}

	// Token: 0x06006C9B RID: 27803 RVA: 0x0026F618 File Offset: 0x0026D818
	private void ParseBbcode(ref global::NewsSource.ParagraphBuilder currentParagraph, string bbcode, ref string firstImage, int depth = 0)
	{
		foreach (object obj in global::NewsSource.BbcodeParse.Matches(bbcode))
		{
			Match match = (Match)obj;
			string value = match.Groups[1].Value;
			string value2 = match.Groups[2].Value;
			string value3 = match.Groups[3].Value;
			string value4 = match.Groups[4].Value;
			currentParagraph.Append(value);
			string text = value2.ToLowerInvariant();
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 2369466585U)
			{
				if (num <= 706259085U)
				{
					if (num != 217798785U)
					{
						if (num != 632598351U)
						{
							if (num == 706259085U)
							{
								if (text == "noparse")
								{
									currentParagraph.Append(value4);
								}
							}
						}
						else if (text == "strike")
						{
							currentParagraph.Append("<s>");
							this.ParseBbcode(ref currentParagraph, value4, ref firstImage, depth + 1);
							currentParagraph.Append("</s>");
						}
					}
					else if (text == "list")
					{
						currentParagraph.AppendLine();
						foreach (string text2 in global::NewsSource.GetBulletPoints(value4))
						{
							if (!string.IsNullOrWhiteSpace(text2))
							{
								currentParagraph.Append("\t• ");
								this.ParseBbcode(ref currentParagraph, text2.Trim(), ref firstImage, depth + 1);
								currentParagraph.AppendLine();
							}
						}
					}
				}
				else if (num <= 1624406948U)
				{
					if (num != 848251934U)
					{
						if (num == 1624406948U)
						{
							if (text == "previewyoutube")
							{
								if (depth == 0)
								{
									string[] array2 = value3.Split(';', StringSplitOptions.None);
									this.AppendYouTube(ref currentParagraph, array2[0]);
								}
							}
						}
					}
					else if (text == "url")
					{
						if (value4.Contains("[img]", StringComparison.InvariantCultureIgnoreCase))
						{
							this.ParseBbcode(ref currentParagraph, value4, ref firstImage, depth);
						}
						else
						{
							int count = currentParagraph.Links.Count;
							currentParagraph.Links.Add(value3);
							currentParagraph.Append(string.Format("<link={0}><u>", count));
							this.ParseBbcode(ref currentParagraph, value4, ref firstImage, depth + 1);
							currentParagraph.Append("</u></link>");
						}
					}
				}
				else if (num != 2229740804U)
				{
					if (num == 2369466585U)
					{
						if (text == "h4")
						{
							currentParagraph.Append("<size=150%>");
							this.ParseBbcode(ref currentParagraph, value4, ref firstImage, depth + 1);
							currentParagraph.Append("</size>");
						}
					}
				}
				else if (text == "img")
				{
					if (depth == 0)
					{
						string text3 = value4.Trim();
						if (firstImage == null)
						{
							firstImage = text3;
						}
						this.AppendImage(ref currentParagraph, text3);
					}
				}
			}
			else if (num <= 2419799442U)
			{
				if (num != 2386244204U)
				{
					if (num != 2403021823U)
					{
						if (num != 2419799442U)
						{
							continue;
						}
						if (!(text == "h1"))
						{
							continue;
						}
					}
					else if (!(text == "h2"))
					{
						continue;
					}
					currentParagraph.Append("<size=200%>");
					this.ParseBbcode(ref currentParagraph, value4, ref firstImage, depth + 1);
					currentParagraph.Append("</size>");
				}
				else if (text == "h3")
				{
					currentParagraph.Append("<size=175%>");
					this.ParseBbcode(ref currentParagraph, value4, ref firstImage, depth + 1);
					currentParagraph.Append("</size>");
				}
			}
			else if (num <= 3876335077U)
			{
				if (num != 2791659946U)
				{
					if (num == 3876335077U)
					{
						if (text == "b")
						{
							currentParagraph.Append("<b>");
							this.ParseBbcode(ref currentParagraph, value4, ref firstImage, depth + 1);
							currentParagraph.Append("</b>");
						}
					}
				}
				else if (text == "olist")
				{
					currentParagraph.AppendLine();
					string[] bulletPoints = global::NewsSource.GetBulletPoints(value4);
					int num2 = 1;
					foreach (string text4 in bulletPoints)
					{
						if (!string.IsNullOrWhiteSpace(text4))
						{
							currentParagraph.Append(string.Format("\t{0} ", num2++));
							this.ParseBbcode(ref currentParagraph, text4.Trim(), ref firstImage, depth + 1);
							currentParagraph.AppendLine();
						}
					}
				}
			}
			else if (num != 3960223172U)
			{
				if (num == 4027333648U)
				{
					if (text == "u")
					{
						currentParagraph.Append("<u>");
						this.ParseBbcode(ref currentParagraph, value4, ref firstImage, depth + 1);
						currentParagraph.Append("</u>");
					}
				}
			}
			else if (text == "i")
			{
				currentParagraph.Append("<i>");
				this.ParseBbcode(ref currentParagraph, value4, ref firstImage, depth + 1);
				currentParagraph.Append("</i>");
			}
		}
	}

	// Token: 0x06006C9C RID: 27804 RVA: 0x0026FBA8 File Offset: 0x0026DDA8
	private static string[] GetBulletPoints(string listContent)
	{
		return ((listContent != null) ? listContent.Split(global::NewsSource.BulletSeparators, StringSplitOptions.RemoveEmptyEntries) : null) ?? Array.Empty<string>();
	}

	// Token: 0x06006C9D RID: 27805 RVA: 0x0026FBC8 File Offset: 0x0026DDC8
	private void AppendParagraph(ref global::NewsSource.ParagraphBuilder currentParagraph)
	{
		if (currentParagraph.StringBuilder.Length > 0)
		{
			string text = currentParagraph.StringBuilder.ToString();
			RustText rustText = UnityEngine.Object.Instantiate<RustText>(this.paragraphTemplate, this.container);
			rustText.SetActive(true);
			rustText.SetText(text);
			global::NewsParagraph newsParagraph;
			if (rustText.TryGetComponent<global::NewsParagraph>(out newsParagraph))
			{
				newsParagraph.Links = currentParagraph.Links;
			}
		}
		currentParagraph = global::NewsSource.ParagraphBuilder.New();
	}

	// Token: 0x06006C9E RID: 27806 RVA: 0x0026FC30 File Offset: 0x0026DE30
	private void AppendImage(ref global::NewsSource.ParagraphBuilder currentParagraph, string url)
	{
		this.AppendParagraph(ref currentParagraph);
		HttpImage httpImage = UnityEngine.Object.Instantiate<HttpImage>(this.imageTemplate, this.container);
		httpImage.SetActive(true);
		httpImage.Load(url);
	}

	// Token: 0x06006C9F RID: 27807 RVA: 0x0026FC58 File Offset: 0x0026DE58
	private void AppendYouTube(ref global::NewsSource.ParagraphBuilder currentParagraph, string videoId)
	{
		this.AppendParagraph(ref currentParagraph);
		HttpImage httpImage = UnityEngine.Object.Instantiate<HttpImage>(this.youtubeTemplate, this.container);
		httpImage.SetActive(true);
		httpImage.Load("https://img.youtube.com/vi/" + videoId + "/maxresdefault.jpg");
		RustButton component = httpImage.GetComponent<RustButton>();
		if (component != null)
		{
			string videoUrl = "https://www.youtube.com/watch?v=" + videoId;
			component.OnReleased.AddListener(delegate()
			{
				Debug.Log("Opening URL: " + videoUrl);
				UnityEngine.Application.OpenURL(videoUrl);
			});
		}
	}

	// Token: 0x0400645F RID: 25695
	private static readonly Regex BbcodeParse = new Regex("([^\\[]*)(?:\\[(\\w+)(?:=([^\\]]+))?\\](.*?)\\[\\/\\2\\])?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);

	// Token: 0x04006460 RID: 25696
	public RustText title;

	// Token: 0x04006461 RID: 25697
	public RustText date;

	// Token: 0x04006462 RID: 25698
	public RustText authorName;

	// Token: 0x04006463 RID: 25699
	public HttpImage coverImage;

	// Token: 0x04006464 RID: 25700
	public RectTransform container;

	// Token: 0x04006465 RID: 25701
	public Button button;

	// Token: 0x04006466 RID: 25702
	public FlexElement layoutRoot;

	// Token: 0x04006467 RID: 25703
	public RustText paragraphTemplate;

	// Token: 0x04006468 RID: 25704
	public HttpImage imageTemplate;

	// Token: 0x04006469 RID: 25705
	public HttpImage youtubeTemplate;

	// Token: 0x0400646A RID: 25706
	private static readonly string[] BulletSeparators = new string[]
	{
		"[*]"
	};

	// Token: 0x02001189 RID: 4489
	private struct ParagraphBuilder
	{
		// Token: 0x06006CA2 RID: 27810 RVA: 0x0026FD08 File Offset: 0x0026DF08
		public static global::NewsSource.ParagraphBuilder New()
		{
			return new global::NewsSource.ParagraphBuilder
			{
				StringBuilder = new StringBuilder(),
				Links = new List<string>()
			};
		}

		// Token: 0x06006CA3 RID: 27811 RVA: 0x0026FD38 File Offset: 0x0026DF38
		public void AppendLine()
		{
			this.StringBuilder.AppendLine();
		}

		// Token: 0x06006CA4 RID: 27812 RVA: 0x0026FD48 File Offset: 0x0026DF48
		public void Append(string text)
		{
			this.StringBuilder.Append(text);
		}

		// Token: 0x0400646B RID: 25707
		public StringBuilder StringBuilder;

		// Token: 0x0400646C RID: 25708
		public List<string> Links;
	}
}
