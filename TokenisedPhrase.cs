using System;
using Facepunch;
using UnityEngine;

// Token: 0x02000694 RID: 1684
[Serializable]
public class TokenisedPhrase : Translate.Phrase
{
	// Token: 0x170004BB RID: 1211
	// (get) Token: 0x0600415F RID: 16735 RVA: 0x00189ABC File Offset: 0x00187CBC
	public override string translated
	{
		get
		{
			return global::TokenisedPhrase.ReplaceTokens(base.translated);
		}
	}

	// Token: 0x06004160 RID: 16736 RVA: 0x00189ACC File Offset: 0x00187CCC
	public static string ReplaceTokens(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return str;
		}
		if (!str.Contains("["))
		{
			return str;
		}
		str = str.Replace("[inventory.toggle]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("inventory.toggle", false).ToUpper()));
		str = str.Replace("[inventory.togglecrafting]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("inventory.togglecrafting", false).ToUpper()));
		str = str.Replace("[+map]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("+map", false).ToUpper()));
		str = str.Replace("[inventory.examineheld]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("inventory.examineheld", false).ToUpper()));
		str = str.Replace("[slot2]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("+slot2", false).ToUpper()));
		str = str.Replace("[attack]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+attack", true)).ToUpper()));
		str = str.Replace("[attack2]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+attack2", false)).ToUpper()));
		str = str.Replace("[attack3]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+attack3", false)).ToUpper()));
		str = str.Replace("[+use]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+use", false)).ToUpper()));
		str = str.Replace("[+altlook]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+altlook", false)).ToUpper()));
		str = str.Replace("[+reload]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+reload", false)).ToUpper()));
		str = str.Replace("[+voice]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+voice", false)).ToUpper()));
		str = str.Replace("[+lockBreakHealthPercent]", string.Format("{0:0%}", 0.2f));
		str = str.Replace("[+gestures]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+gestures", false)).ToUpper()));
		str = str.Replace("[+left]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+left", false)).ToUpper()));
		str = str.Replace("[+right]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+right", false)).ToUpper()));
		str = str.Replace("[+backward]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+backward", false)).ToUpper()));
		str = str.Replace("[+forward]", string.Format("[{0}]", global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+forward", false)).ToUpper()));
		str = str.Replace("[+sprint]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("+sprint", false)).ToUpper());
		str = str.Replace("[+duck]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("+duck", false)).ToUpper());
		str = str.Replace("[+pets]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("+pets", false)).ToUpper());
		str = str.Replace("[lighttoggle]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("lighttoggle", false)).ToUpper());
		str = str.Replace("[+ping]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("+ping", false)).ToUpper());
		str = str.Replace("[clan.toggleclan]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("clan.toggleclan", false)).ToUpper());
		str = str.Replace("[+jump]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("+jump", false)).ToUpper());
		str = str.Replace("[movement]", string.Concat(new string[]
		{
			"[",
			global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+forward", false)),
			global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+left", false)),
			global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+backward", false)),
			global::TokenisedPhrase.TranslateMouseButton(Facepunch.Input.GetButtonWithBind("+right", false)),
			"]"
		}).ToUpper());
		str = str.Replace("[+help]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("+opentutorialhelp", false)).ToUpper());
		str = str.Replace("[chat.open]", string.Format("[{0}]", Facepunch.Input.GetButtonWithBind("chat.open", false)).ToUpper());
		return str;
	}

	// Token: 0x06004161 RID: 16737 RVA: 0x00189FC0 File Offset: 0x001881C0
	public TokenisedPhrase(string t = "", string eng = "") : base(t, eng)
	{
	}

	// Token: 0x06004162 RID: 16738 RVA: 0x00189FCC File Offset: 0x001881CC
	public static string TranslateMouseButton(string mouseButton)
	{
		if (mouseButton == "mouse0")
		{
			return global::TokenisedPhrase.LeftMouse.translated;
		}
		if (mouseButton == "mouse1")
		{
			return global::TokenisedPhrase.RightMouse.translated;
		}
		if (mouseButton == "mouse2")
		{
			return global::TokenisedPhrase.MiddleMouse.translated;
		}
		return mouseButton;
	}

	// Token: 0x06004163 RID: 16739 RVA: 0x0018A024 File Offset: 0x00188224
	private static string GetButtonWithBind(string s)
	{
		if (!UnityEngine.Application.isPlaying)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(s);
			if (num <= 2356994644U)
			{
				if (num <= 929483559U)
				{
					if (num != 853535541U)
					{
						if (num == 929483559U)
						{
							if (s == "inventory.toggle")
							{
								return "tab";
							}
						}
					}
					else if (s == "inventory.togglecrafting")
					{
						return "q";
					}
				}
				else if (num != 1163060404U)
				{
					if (num != 2051247900U)
					{
						if (num == 2356994644U)
						{
							if (s == "+map")
							{
								return "g";
							}
						}
					}
					else if (s == "+attack2")
					{
						return "mouse1";
					}
				}
				else if (s == "+slot2")
				{
					return "2";
				}
			}
			else if (num <= 3646378636U)
			{
				if (num != 3369192399U)
				{
					if (num != 3565620013U)
					{
						if (num == 3646378636U)
						{
							if (s == "+voice")
							{
								return "v";
							}
						}
					}
					else if (s == "+use")
					{
						return "e";
					}
				}
				else if (s == "+reload")
				{
					return "r";
				}
			}
			else if (num != 3724475309U)
			{
				if (num != 4160601298U)
				{
					if (num == 4193981894U)
					{
						if (s == "+attack")
						{
							return "mouse0";
						}
					}
				}
				else if (s == "+altlook")
				{
					return "leftalt";
				}
			}
			else if (s == "inventory.examineheld")
			{
				return "n";
			}
		}
		return Facepunch.Input.GetButtonWithBind(s, false);
	}

	// Token: 0x04002ED1 RID: 11985
	public static readonly Translate.Phrase LeftMouse = new Translate.Phrase("button.mouse.left", "Left Mouse");

	// Token: 0x04002ED2 RID: 11986
	public static readonly Translate.Phrase RightMouse = new Translate.Phrase("button.mouse.right", "Right Mouse");

	// Token: 0x04002ED3 RID: 11987
	public static readonly Translate.Phrase MiddleMouse = new Translate.Phrase("button.mouse.middle", "Middle Mouse");
}
