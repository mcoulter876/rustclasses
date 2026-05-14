using System;

namespace Windows
{
	// Token: 0x020014DA RID: 5338
	public class ConsoleInput
	{
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060077BF RID: 30655 RVA: 0x002A2B7C File Offset: 0x002A0D7C
		// (remove) Token: 0x060077C0 RID: 30656 RVA: 0x002A2BB4 File Offset: 0x002A0DB4
		public event Action<string> OnInputText;

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x060077C1 RID: 30657 RVA: 0x002A2BEC File Offset: 0x002A0DEC
		public int StatusLineCount
		{
			get
			{
				if (this.statusText != null)
				{
					return this.statusText.Length;
				}
				return 0;
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x060077C2 RID: 30658 RVA: 0x002A2C00 File Offset: 0x002A0E00
		public int InputCursorTop
		{
			get
			{
				return this.StatusCursorTop - 1;
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x060077C3 RID: 30659 RVA: 0x002A2C0C File Offset: 0x002A0E0C
		public int StatusCursorTop
		{
			get
			{
				return Console.BufferHeight - this.StatusLineCount - 1;
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x060077C4 RID: 30660 RVA: 0x002A2C1C File Offset: 0x002A0E1C
		public bool valid
		{
			get
			{
				return Console.BufferWidth > 0;
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x060077C5 RID: 30661 RVA: 0x002A2C28 File Offset: 0x002A0E28
		public int lineWidth
		{
			get
			{
				return Console.BufferWidth;
			}
		}

		// Token: 0x060077C6 RID: 30662 RVA: 0x002A2C30 File Offset: 0x002A0E30
		public void ClearLine(int numLines)
		{
			Console.CursorLeft = 0;
			Console.Write(new string(' ', this.lineWidth * numLines));
			Console.CursorTop -= numLines;
			Console.CursorLeft = 0;
		}

		// Token: 0x060077C7 RID: 30663 RVA: 0x002A2C60 File Offset: 0x002A0E60
		public void RedrawInputLine(bool clear = true)
		{
			ConsoleColor backgroundColor = Console.BackgroundColor;
			ConsoleColor foregroundColor = Console.ForegroundColor;
			Console.CursorVisible = false;
			try
			{
				if (clear)
				{
					this.ClearLine(1);
				}
				Console.ForegroundColor = ConsoleColor.White;
				Console.CursorLeft = 0;
				Console.BackgroundColor = ConsoleColor.Black;
				Console.ForegroundColor = ConsoleColor.Green;
				if (this.inputString.Length == 0)
				{
					Console.BackgroundColor = backgroundColor;
					Console.ForegroundColor = foregroundColor;
					return;
				}
				if (this.inputString.Length < this.lineWidth - 2)
				{
					Console.Write(this.inputString);
				}
				else
				{
					Console.Write(this.inputString.Substring(this.inputString.Length - (this.lineWidth - 2)));
				}
			}
			catch (Exception)
			{
			}
			Console.BackgroundColor = backgroundColor;
			Console.ForegroundColor = foregroundColor;
			Console.CursorVisible = true;
		}

		// Token: 0x060077C8 RID: 30664 RVA: 0x002A2D2C File Offset: 0x002A0F2C
		public void RedrawStatusText()
		{
			ConsoleColor backgroundColor = Console.BackgroundColor;
			ConsoleColor foregroundColor = Console.ForegroundColor;
			int cursorTop = Console.CursorTop;
			int cursorLeft = Console.CursorLeft;
			try
			{
				Console.CursorTop++;
				Console.ForegroundColor = ConsoleColor.White;
				for (int i = 0; i < this.statusText.Length; i++)
				{
					Console.CursorLeft = 0;
					Console.Write(this.statusText[i].PadRight(this.lineWidth));
				}
			}
			catch
			{
			}
			Console.BackgroundColor = backgroundColor;
			Console.ForegroundColor = foregroundColor;
			try
			{
				Console.CursorTop = cursorTop;
				Console.CursorLeft = cursorLeft;
			}
			catch
			{
			}
		}

		// Token: 0x060077C9 RID: 30665 RVA: 0x002A2DD8 File Offset: 0x002A0FD8
		public void FixBottomOfBuffer()
		{
			try
			{
				Console.CursorTop = this.InputCursorTop;
			}
			catch
			{
			}
		}

		// Token: 0x060077CA RID: 30666 RVA: 0x002A2E08 File Offset: 0x002A1008
		internal void OnBackspace()
		{
			if (this.inputString.Length < 1)
			{
				return;
			}
			this.inputString = this.inputString.Substring(0, this.inputString.Length - 1);
			this.RedrawInputLine(true);
		}

		// Token: 0x060077CB RID: 30667 RVA: 0x002A2E40 File Offset: 0x002A1040
		internal void OnEscape()
		{
			this.inputString = "";
			this.RedrawInputLine(true);
		}

		// Token: 0x060077CC RID: 30668 RVA: 0x002A2E54 File Offset: 0x002A1054
		internal void OnEnter()
		{
			this.ClearLine(this.statusText.Length);
			ConsoleColor foregroundColor = Console.ForegroundColor;
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("> " + this.inputString);
			Console.ForegroundColor = foregroundColor;
			string obj = this.inputString;
			this.inputString = "";
			if (this.OnInputText != null)
			{
				this.OnInputText(obj);
			}
			this.RedrawInputLine(true);
		}

		// Token: 0x060077CD RID: 30669 RVA: 0x002A2EC4 File Offset: 0x002A10C4
		public void Update()
		{
			if (!this.valid)
			{
				return;
			}
			try
			{
				if (!Console.KeyAvailable)
				{
					return;
				}
			}
			catch (Exception)
			{
				return;
			}
			ConsoleKeyInfo consoleKeyInfo = Console.ReadKey();
			if (consoleKeyInfo.Key == ConsoleKey.Enter)
			{
				this.OnEnter();
				return;
			}
			if (consoleKeyInfo.Key == ConsoleKey.Backspace)
			{
				this.OnBackspace();
				return;
			}
			if (consoleKeyInfo.Key == ConsoleKey.Escape)
			{
				this.OnEscape();
				return;
			}
			if (consoleKeyInfo.KeyChar != '\0')
			{
				this.inputString += consoleKeyInfo.KeyChar.ToString();
				this.RedrawInputLine(false);
				return;
			}
		}

		// Token: 0x04007272 RID: 29298
		public string inputString = "";

		// Token: 0x04007273 RID: 29299
		public string[] statusText = new string[]
		{
			"",
			"",
			""
		};
	}
}
