using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using MeloongCore;
using MeloongCore.Extensions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;
using PCL.My;
using PCLCS;

namespace PCL;

[StandardModule]
internal sealed class ModSecret
{
	public const string VersionBranchMain = "Official";

	public const string RegFolder = "PCL";

	public const string OAuthClientId = "fe72edc2-3a6f-4280-90e8-e2beb64ce7e1";

	public const string ClsBaseUrl = "https://ap-shanghai.cls.tencentcs.com/track?topic_id=pcl-remote-1253424809";

	public static ModBase.MyColor Color1;

	public static ModBase.MyColor Color2;

	public static ModBase.MyColor Color3;

	public static ModBase.MyColor Color4;

	public static ModBase.MyColor Color5;

	public static ModBase.MyColor Color6;

	public static ModBase.MyColor Color7;

	public static ModBase.MyColor Color8;

	public static ModBase.MyColor ColorBg0;

	public static ModBase.MyColor ColorBg1;

	public static ModBase.MyColor ColorGray1;

	public static ModBase.MyColor ColorGray2;

	public static ModBase.MyColor ColorGray3;

	public static ModBase.MyColor ColorGray4;

	public static ModBase.MyColor ColorGray5;

	public static ModBase.MyColor ColorGray6;

	public static ModBase.MyColor ColorGray7;

	public static ModBase.MyColor ColorGray8;

	public static ModBase.MyColor ColorSemiTransparent;

	public static int ThemeNow;

	public static int ColorHue;

	public static int ColorSat;

	public static int ColorLightAdjust;

	public static OneOf<int, int[]> ColorHueTopbarDelta;

	public static int ThemeDontClick;

	private static bool IsThemeColorfulLoaded;

	private static int ColorHueDelta;

	public static JObject ServerConfig;

	public static ModLoader.LoaderTask<int, int> ServerLoader;

	private static List<string> _PotatoFeatures;

	private const string EcdsaPublicKey = "RUNTMSAAAAC4QTUNAewh23Q4Q6koHkyIrDIIZUSbua23sf2DiZmIRwSzadISDRyTVTbuWniH3KR7rKj8XBsabms1be6i3c+S";

	public static DonationRank CurrentRank
	{
		get
		{
			DonationRank[] array = new DonationRank[5]
			{
				DonationRank.Rank98,
				DonationRank.Rank54,
				DonationRank.Rank23,
				DonationRank.Rank12,
				DonationRank.Rank6
			};
			foreach (DonationRank donationRank in array)
			{
				if (PotatoFeatures.Contains(donationRank.ToString()))
				{
					return donationRank;
				}
			}
			return DonationRank.None;
		}
	}

	private static List<string> PotatoFeatures
	{
		get
		{
			if (_PotatoFeatures == null)
			{
				_PotatoFeatures = new List<string>();
				string[] array = Settings.Get<string>("Potatoes").ToString().Split('|', removeEmptyEntries: true);
				for (int i = 0; i < array.Length; i = checked(i + 1))
				{
					OneOf<List<string>, string> oneOf = CheckPotatoCode(array[i]);
					if (oneOf.Is<List<string>>())
					{
						_PotatoFeatures.AddRange(oneOf.As<List<string>>());
					}
				}
				_PotatoFeatures = _PotatoFeatures.Distinct().ToList();
			}
			return _PotatoFeatures;
		}
	}

	static ModSecret()
	{
		Color1 = new ModBase.MyColor(52.0, 61.0, 74.0);
		Color2 = new ModBase.MyColor(11.0, 91.0, 203.0);
		Color3 = new ModBase.MyColor(19.0, 112.0, 243.0);
		Color4 = new ModBase.MyColor(72.0, 144.0, 245.0);
		Color5 = new ModBase.MyColor(150.0, 192.0, 249.0);
		Color6 = new ModBase.MyColor(213.0, 230.0, 253.0);
		Color7 = new ModBase.MyColor(222.0, 236.0, 253.0);
		Color8 = new ModBase.MyColor(234.0, 242.0, 254.0);
		ColorBg0 = new ModBase.MyColor(150.0, 192.0, 249.0);
		ColorBg1 = new ModBase.MyColor(190.0, Color7);
		ColorGray1 = new ModBase.MyColor(64.0, 64.0, 64.0);
		ColorGray2 = new ModBase.MyColor(115.0, 115.0, 115.0);
		ColorGray3 = new ModBase.MyColor(140.0, 140.0, 140.0);
		ColorGray4 = new ModBase.MyColor(166.0, 166.0, 166.0);
		ColorGray5 = new ModBase.MyColor(204.0, 204.0, 204.0);
		ColorGray6 = new ModBase.MyColor(235.0, 235.0, 235.0);
		ColorGray7 = new ModBase.MyColor(240.0, 240.0, 240.0);
		ColorGray8 = new ModBase.MyColor(245.0, 245.0, 245.0);
		ColorSemiTransparent = new ModBase.MyColor(1.0, Color8);
		ThemeNow = -1;
		ColorHue = 210;
		ColorSat = 85;
		ColorLightAdjust = 0;
		ColorHueTopbarDelta = 0;
		ThemeDontClick = 0;
		IsThemeColorfulLoaded = false;
		ColorHueDelta = 1;
		ServerLoader = new ModLoader.LoaderTask<int, int>("PCL 联机配置", ServerSub, null, ThreadPriority.BelowNormal)
		{
			ReloadTimeout = 3600000
		};
		_PotatoFeatures = null;
	}

	internal static string SecretCdnSign(string UrlWithMark)
	{
		if (ModBase.ApplicationStartTick < 1)
		{
			return UrlWithMark;
		}
		if (!UrlWithMark.EndsWithF("{CDN}"))
		{
			return UrlWithMark;
		}
		string text = UrlWithMark.Replace("{CDN}", "").Replace(" ", "%20");
		string text2 = ModBase.RandomInteger(0, 2147483645).ToString("x").EnsureLength('0', 8);
		string text3 = Conversions.ToString(ModBase.GetUnixTimestampUtc());
		string text4 = text.Substring(checked(text.IndexOfF("://") + 3));
		text4 = text4.Substring(text4.IndexOfF("/"));
		string text5 = CryptographyUtils.ComputeHash(new string[5] { text4, text3, text2, "0", "PCL2Server" }.Join("-"));
		return text + (text.Contains("?") ? "&" : "?") + "sign=" + new string[4] { text3, text2, "0", text5 }.Join("-");
	}

	internal static void SecretHeadersSign(string Url, ref HttpRequestMessage Req, bool SimulateBrowserHeaders = false)
	{
		if (ModBase.ApplicationStartTick < 1)
		{
			return;
		}
		if (!Req.Headers.UserAgent.Any())
		{
			if (Url.Contains("baidupcs.com") || Url.Contains("baidu.com"))
			{
				Req.Headers.Add("User-Agent", "LogStatistic");
			}
			else if (SimulateBrowserHeaders)
			{
				Req.Headers.Add("User-Agent", string.Format("PCL2/{0}.{1} Mozilla/5.0 AppleWebKit/537.36 Chrome/63.0.3239.132 Safari/537.36", ModBase.VersionBaseName, (int)ModBase.BuildType));
			}
			else
			{
				Req.Headers.Add("User-Agent", string.Format("PCL2/{0}.{1}", ModBase.VersionBaseName, (int)ModBase.BuildType));
			}
		}
		if (!SimulateBrowserHeaders)
		{
			Req.Headers.Referrer = new Uri($"http://{ModBase.VersionCode}.pcl2.server/");
		}
		if (Url.Contains("api.curseforge.com") || Url.Contains("forgecdn.net"))
		{
			Req.Headers.Add("x-api-key", Encoding.Default.GetString(Convert.FromBase64String("JDJhJDEwJDdXV1YxV0VMY3dYOFhwN2Q2OE1Icy41Z3JUeVpWYTZTeW55ZVN5TWgxcnNFODluSWEwOXpP")));
		}
	}

	public static void ThemeRefresh(int NewTheme = -1)
	{
		checked
		{
			try
			{
				if ((ThemeNow == NewTheme && NewTheme >= 0) || !ThemeCheckOne((NewTheme >= 0) ? NewTheme : ThemeNow))
				{
					return;
				}
				if (NewTheme >= 0)
				{
					ThemeNow = NewTheme;
				}
				switch (ThemeNow)
				{
				case 10:
					ColorHue = 5;
					ColorSat = 70;
					ColorLightAdjust = -5;
					ColorHueTopbarDelta = 0;
					break;
				case 9:
					ColorHue = 25;
					ColorSat = 75;
					ColorLightAdjust = 5;
					ColorHueTopbarDelta = 0;
					break;
				case 4:
					ColorHue = 35;
					ColorSat = 30;
					ColorLightAdjust = 0;
					ColorHueTopbarDelta = 0;
					break;
				case 8:
					ColorHue = 50;
					ColorSat = 65;
					ColorLightAdjust = 10;
					ColorHueTopbarDelta = 0;
					break;
				case 3:
					ColorHue = 75;
					ColorSat = 50;
					ColorLightAdjust = 0;
					ColorHueTopbarDelta = 0;
					break;
				case 2:
					ColorHue = 130;
					ColorSat = 40;
					ColorLightAdjust = 0;
					ColorHueTopbarDelta = new int[3] { 5, -5, 5 };
					break;
				case 42:
					ColorHue = 225;
					ColorSat = 60;
					ColorLightAdjust = -15;
					ColorHueTopbarDelta = 0;
					break;
				case 1:
					ColorHue = 180;
					ColorSat = 50;
					ColorLightAdjust = 0;
					ColorHueTopbarDelta = 0;
					break;
				case 0:
					ColorHue = 210;
					ColorSat = 85;
					ColorLightAdjust = 0;
					ColorHueTopbarDelta = 0;
					break;
				case 5:
					ColorHue = 225;
					ColorSat = 10;
					ColorLightAdjust = -20;
					ColorHueTopbarDelta = 0;
					break;
				case 11:
					ColorHue = 230;
					ColorSat = 60;
					ColorLightAdjust = -5;
					ColorHueTopbarDelta = 0;
					break;
				case 7:
					ColorHue = 285;
					ColorSat = 50;
					ColorLightAdjust = 0;
					ColorHueTopbarDelta = 0;
					break;
				case 13:
					ColorHue = 290;
					ColorSat = 50;
					ColorLightAdjust = 0;
					ColorHueTopbarDelta = new int[3] { -30, 10, 50 };
					break;
				case 6:
					ColorHue = 345;
					ColorSat = 70;
					ColorLightAdjust = 15;
					ColorHueTopbarDelta = 0;
					break;
				case 12:
					if (!IsThemeColorfulLoaded)
					{
						IsThemeColorfulLoaded = true;
						ColorHue = ModBase.RandomInteger(0, 359);
						ColorHueDelta = (ModBase.RandomInteger(0, 1) * 2 - 1) * 4;
					}
					unchecked
					{
						ColorHue = checked(ColorHue + ColorHueDelta) % 360;
						ColorSat = 45;
						ColorLightAdjust = 0;
						break;
					}
				case 14:
					ColorHue = Settings.Get<int>("UiLauncherHue");
					ColorSat = Settings.Get<int>("UiLauncherSat");
					ColorLightAdjust = Settings.Get<int>("UiLauncherLight") - 20;
					ColorHueTopbarDelta = Settings.Get<int>("UiLauncherDelta") - 90;
					break;
				default:
					ColorHue = 210;
					ColorSat = 85;
					ColorLightAdjust = 0;
					break;
				}
				switch (ThemeDontClick)
				{
				case 1:
					ColorLightAdjust = 999;
					break;
				case 2:
					ColorHue = ModBase.RandomInteger(0, 359);
					ColorSat = ModBase.RandomInteger(40, 70);
					ColorLightAdjust = ModBase.RandomInteger(-20, 20);
					break;
				}
				Color1 = new ModBase.MyColor().FromHSL2(ColorHue, (double)ColorSat * 0.2, 25.0 + (double)ColorLightAdjust * 0.3);
				Color2 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 45 + ColorLightAdjust);
				Color3 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 55 + ColorLightAdjust);
				Color4 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 65 + ColorLightAdjust);
				Color5 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 80.0 + (double)ColorLightAdjust * 0.4);
				Color6 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 91.0 + (double)ColorLightAdjust * 0.1);
				Color7 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 95.0);
				Color8 = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 97.0);
				ColorBg0 = Color4 * 0.4 + Color5 * 0.4 + ColorGray4 * 0.2;
				ColorBg1 = new ModBase.MyColor(190.0, Color7);
				ColorSemiTransparent = new ModBase.MyColor(1.0, Color8);
				System.Windows.Application.Current.Resources["ColorBrush1"] = new SolidColorBrush(Color1);
				System.Windows.Application.Current.Resources["ColorBrush2"] = new SolidColorBrush(Color2);
				System.Windows.Application.Current.Resources["ColorBrush3"] = new SolidColorBrush(Color3);
				System.Windows.Application.Current.Resources["ColorBrush4"] = new SolidColorBrush(Color4);
				System.Windows.Application.Current.Resources["ColorBrush5"] = new SolidColorBrush(Color5);
				System.Windows.Application.Current.Resources["ColorBrush6"] = new SolidColorBrush(Color6);
				System.Windows.Application.Current.Resources["ColorBrush7"] = new SolidColorBrush(Color7);
				System.Windows.Application.Current.Resources["ColorBrush8"] = new SolidColorBrush(Color8);
				System.Windows.Application.Current.Resources["ColorBrushBg0"] = new SolidColorBrush(ColorBg0);
				System.Windows.Application.Current.Resources["ColorBrushBg1"] = new SolidColorBrush(ColorBg1);
				System.Windows.Application.Current.Resources["ColorObject1"] = (Color)Color1;
				System.Windows.Application.Current.Resources["ColorObject2"] = (Color)Color2;
				System.Windows.Application.Current.Resources["ColorObject3"] = (Color)Color3;
				System.Windows.Application.Current.Resources["ColorObject4"] = (Color)Color4;
				System.Windows.Application.Current.Resources["ColorObject5"] = (Color)Color5;
				System.Windows.Application.Current.Resources["ColorObject6"] = (Color)Color6;
				System.Windows.Application.Current.Resources["ColorObject7"] = (Color)Color7;
				System.Windows.Application.Current.Resources["ColorObject8"] = (Color)Color8;
				System.Windows.Application.Current.Resources["ColorObjectBg0"] = (Color)ColorBg0;
				System.Windows.Application.Current.Resources["ColorObjectBg1"] = (Color)ColorBg1;
				ThemeRefreshMain();
				if (ThemeNow != 12 && ThemeNow != 14 && ThemeDontClick != 2)
				{
					Logger.LogInterpolatedStringHandler<Logger.InfoLogLevel> handler = new Logger.LogInterpolatedStringHandler<Logger.InfoLogLevel>(5, 1, out var isEnabled);
					if (isEnabled)
					{
						handler.AppendLiteral("刷新主题：");
						handler.AppendFormatted(ThemeNow);
					}
					Logger.Info(ref handler, LogBehavior.None, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Logger.Error(ex, "刷新主题颜色失败", LogBehavior.Toast, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
				ProjectData.ClearProjectError();
			}
		}
	}

	public static void ThemeRefreshMain()
	{
		ModBase.RunInUi(checked(() =>
		{
			if (ModMain.FrmMain.IsLoaded)
			{
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush
				{
					EndPoint = new Point(1.0, 0.0),
					StartPoint = new Point(0.0, 0.0)
				};
				if (ThemeNow == 5)
				{
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 25.0)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.5,
						Color = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 15.0)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 1.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue, ColorSat, 25.0)
					});
					ModMain.FrmMain.PanTitle.Background = linearGradientBrush;
					ModMain.FrmMain.PanTitle.Background.Freeze();
				}
				else if (ThemeNow != 12 && ThemeDontClick != 2)
				{
					int[] array = ColorHueTopbarDelta.Switch((int d) => new int[3]
					{
						-d,
						0,
						d
					}, (int[] d) => d);
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + array[0], ColorSat, 48 + ColorLightAdjust)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.5,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + array[1], ColorSat, 54 + ColorLightAdjust)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 1.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + array[2], ColorSat, 48 + ColorLightAdjust)
					});
					ModMain.FrmMain.PanTitle.Background = linearGradientBrush;
					ModMain.FrmMain.PanTitle.Background.Freeze();
				}
				else
				{
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue - 21, ColorSat, 53 + ColorLightAdjust)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.33,
						Color = new ModBase.MyColor().FromHSL2(ColorHue - 7, ColorSat, 47 + ColorLightAdjust)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.67,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + 7, ColorSat, 47 + ColorLightAdjust)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 1.0,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + 21, ColorSat, 53 + ColorLightAdjust)
					});
					ModMain.FrmMain.PanTitle.Background = linearGradientBrush;
				}
				if (ThemeNow >= 5 && ThemeNow != 14)
				{
					ModMain.FrmMain.ImgTitle.Source = $"{ModBase.PathImage}Themes/{ThemeNow}.png";
				}
				else
				{
					ModMain.FrmMain.ImgTitle.Source = null;
				}
				ModMain.FrmMain.ImgTitle.Opacity = ((ThemeNow == 13) ? 0.25 : 0.5);
				if (Settings.Get<bool>("UiBackgroundColorful"))
				{
					linearGradientBrush = new LinearGradientBrush
					{
						EndPoint = new Point(0.1, 1.0),
						StartPoint = new Point(0.9, 0.0)
					};
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = -0.1,
						Color = new ModBase.MyColor().FromHSL2(ColorHue - 15, (double)ColorSat * 0.8, 91.0)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 0.4,
						Color = new ModBase.MyColor().FromHSL2(ColorHue, (double)ColorSat * 0.8, 91.0)
					});
					linearGradientBrush.GradientStops.Add(new GradientStop
					{
						Offset = 1.1,
						Color = new ModBase.MyColor().FromHSL2(ColorHue + 15, (double)ColorSat * 0.8, 91.0)
					});
					ModMain.FrmMain.PanForm.Background = linearGradientBrush;
				}
				else
				{
					ModMain.FrmMain.PanForm.Background = new ModBase.MyColor(245.0, 245.0, 245.0);
				}
				ModMain.FrmMain.PanForm.Background.Freeze();
			}
		}));
	}

	internal static void ThemeCheckAll(bool EffectSetup)
	{
		ModBase.RunInUi(checked(() =>
		{
			try
			{
				int num = Settings.Get<int>("UiLauncherTheme");
				if (!ThemeCheckOne(num))
				{
					Logger.LogInterpolatedStringHandler<Logger.WarnLogLevel> handler = new Logger.LogInterpolatedStringHandler<Logger.WarnLogLevel>(20, 1, out var isEnabled);
					if (isEnabled)
					{
						handler.AppendLiteral("检测到尚未解锁的主题：");
						handler.AppendFormatted(num);
						handler.AppendLiteral("，已重置为默认主题");
					}
					Logger.Warn(ref handler, LogBehavior.ToastIfDebug, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
					Settings.Set("UiLauncherTheme", 0);
				}
				if (EffectSetup && ModMain.FrmSetupUI != null)
				{
					List<int> list = new List<int>();
					int num2 = 0;
					do
					{
						if (ThemeCheckOne(num2))
						{
							list.Add(num2);
						}
						num2++;
					}
					while (num2 <= 14);
					list.Add(42);
					ModAnimation.AniControlEnabled++;
					if (list.Contains(5))
					{
						ModMain.FrmSetupUI.RadioLauncherTheme5.Opacity = 1.0;
						ModMain.FrmSetupUI.RadioLauncherTheme5Gray.Visibility = Visibility.Collapsed;
					}
					if (list.Contains(6))
					{
						ModMain.FrmSetupUI.RadioLauncherTheme6.IsEnabled = true;
					}
					if (list.Contains(7))
					{
						ModMain.FrmSetupUI.RadioLauncherTheme7.IsEnabled = true;
					}
					if (list.Contains(8))
					{
						ModMain.FrmSetupUI.RadioLauncherTheme8.IsEnabled = true;
					}
					if (list.Contains(9))
					{
						ModMain.FrmSetupUI.RadioLauncherTheme9.IsEnabled = true;
					}
					if (list.Contains(10))
					{
						ModMain.FrmSetupUI.RadioLauncherTheme10.IsEnabled = true;
					}
					if (list.Contains(11))
					{
						ModMain.FrmSetupUI.RadioLauncherTheme11.IsEnabled = true;
					}
					if (list.Contains(12))
					{
						ModMain.FrmSetupUI.RadioLauncherTheme12.IsEnabled = true;
					}
					if (list.Contains(13))
					{
						ModMain.FrmSetupUI.RadioLauncherTheme13.IsEnabled = true;
					}
					if (list.Contains(14))
					{
						ModMain.FrmSetupUI.RadioLauncherTheme14.IsEnabled = true;
					}
					ModAnimation.AniControlEnabled--;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				if ((ex2.InnerException ?? ex2) is FormatException)
				{
					Logger.Error(ex2, "解锁的主题列表存档已损坏，主题解锁已被重置", LogBehavior.Alert, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
					Settings.Set("UiLauncherThemeHide2", "");
				}
				else
				{
					Logger.Error(ex2, "检查主题失败", LogBehavior.AlertThenFeedback, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
				}
				ProjectData.ClearProjectError();
			}
		}));
	}

	internal static bool ThemeCheckOne(int Id)
	{
		return true;
	}

	internal static bool ThemeUnlock(int Id, bool ShowDoubleHint = true, string UnlockHint = null)
	{
		if (ModMain.FrmMain == null)
		{
			return false;
		}
		if (Id == 8)
		{
			throw new Exception("不可使用此方式解锁秋仪金！");
		}
		List<string> list = new List<string>(Settings.Get<string>("UiLauncherThemeHide2").ToString().Split("|"));
		if (list.Contains(Id.ToString()))
		{
			if (ShowDoubleHint)
			{
				ModMain.Hint("该隐藏主题已被解锁！");
			}
			return false;
		}
		Logger.LogInterpolatedStringHandler<Logger.InfoLogLevel> handler = new Logger.LogInterpolatedStringHandler<Logger.InfoLogLevel>(7, 1, out var isEnabled);
		if (isEnabled)
		{
			handler.AppendLiteral("解锁隐藏主题：");
			handler.AppendFormatted(Id);
		}
		Logger.Info(ref handler, LogBehavior.None, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
		if (UnlockHint != null)
		{
			ModMain.Hint(UnlockHint, ModMain.HintType.Green, Log: false);
		}
		list.Add(Id.ToString());
		Settings.Set("UiLauncherThemeHide2", list.Join("|"));
		ThemeCheckAll(EffectSetup: true);
		return true;
	}

	// 仅获取联机所需配置；不请求公告文件，也不下载或安装启动器更新。
	private static void ServerSub(ModLoader.LoaderTask<int, int> Loader)
	{
		string cachePath = ModBase.PathTemp + "Cache\\ServerConfig.json";
		Loader.Progress = 0.2;
		try
		{
			if (FileUtils.Exists(cachePath))
			{
				ServerConfig = JObject.Parse(FileUtils.ReadAsString(cachePath));
				Logger.Info("已读取本地缓存的联机配置", LogBehavior.None, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Logger.Warn(ex, "读取联机配置失败", LogBehavior.ToastIfDebug, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
			ServerConfig = null;
			FileUtils.Delete(cachePath);
			ProjectData.ClearProjectError();
		}
		Loader.Progress = 0.4;
		try
		{
			string remoteConfig = ModNet.NetRequestByClientRetry("https://pcl2-server-1253424809.file.myqcloud.com/ServerConfig.json{CDN}");
			ServerConfig = JObject.Parse(remoteConfig);
			FileUtils.Write(cachePath, remoteConfig);
			Logger.Info("已刷新联机配置", LogBehavior.None, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Logger.Warn(ex2, "获取 PCL 联机配置失败", LogBehavior.ToastIfDebug, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
			ProjectData.ClearProjectError();
		}
		Loader.Progress = 1.0;
	}

	private static OneOf<List<string>, string> CheckPotatoCode(string Key)
	{
		OneOf<List<string>, string> result;
		if (string.IsNullOrEmpty(Key))
		{
			result = "输入的土豆码为空。";
		}
		else if (Key.Length < 30 && Key.ContainsIgnoreCase(ModBase.Identify))
		{
			result = string.Format("你输入的是识别码，不是土豆码。{0}要获取土豆码，请在爱发电私信发送【土豆 {1}】。", "\r\n", ModBase.Identify);
		}
		else if (Key.Length > 85 && Key.Length < 90 && Key.EndsWithF("="))
		{
			result = string.Format("你输入的是解锁码，不是土豆码。{0}要获取土豆码，请在爱发电私信发送【土豆】。", "\r\n");
		}
		else if (Key.Length > 150 && Key.Length < 165 && Key.EndsWithF("11"))
		{
			result = string.Format("你输入的是更新密钥，不是土豆码。{0}要获取土豆码，请在爱发电私信发送【土豆】。", "\r\n");
		}
		else if (!Key.StartsWithF("CD", ignoreCase: true) || !Key.Contains("#"))
		{
			result = string.Format("你输入的不是土豆码……有一说一，这是啥玩意儿？{0}要获取土豆码，请在爱发电私信发送【土豆 {1}】。", "\r\n", ModBase.Identify);
		}
		else if (Key[2] > '1')
		{
			result = string.Format("这个土豆码需要较新版本的 PCL 才能使用。{0}当前 PCL 无法识别或使用此土豆码。", "\r\n");
		}
		else if ('1' > Key[3])
		{
			result = string.Format("这个土豆码不太新鲜，已经过期了。{0}请在爱发电私信重新发送【土豆 {1}】，获取更新鲜的土豆码。", "\r\n", ModBase.Identify);
		}
		else if (!Key.StartsWithF("CD"))
		{
			result = string.Format("土豆码区分大小写，但你把一些大写的东西输成小写的了。{0}你可以选中文本，然后右键复制粘贴，不必手动输入。", "\r\n");
		}
		else
		{
			try
			{
				string[] array = Key.Substring(4).Replace("p", "=").Replace("%", "p")
					.Split('#');
				string text = Encoding.UTF8.GetString(Convert.FromBase64String(array[1]));
				CryptographyUtils.EcdsaVerify(ModBase.Identify + Conversions.ToString(Key[2]) + Conversions.ToString(Key[3]) + text, array[0], "RUNTMSAAAAC4QTUNAewh23Q4Q6koHkyIrDIIZUSbua23sf2DiZmIRwSzadISDRyTVTbuWniH3KR7rKj8XBsabms1be6i3c+S");
				result = text.Split(',', removeEmptyEntries: true).ToList();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Logger.Warn(ex2, "土豆码校验失败（" + Key + "）", LogBehavior.ToastIfDebug, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
				result = string.Format("土豆码有误，请检查：{0}- 私信显示的识别码应当为 {1}，如果不是，请在私信发送【土豆 {2}】{3}- 你输入的以下土豆码是否与私信中的一致：{4}{5}{6}{7}错误原因：{8}", "\r\n", ModBase.Identify, ModBase.Identify, "\r\n", "\r\n", Key, "\r\n", "\r\n", ex2.Message);
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	internal static string GetIdentify()
	{
		string result;
		try
		{
			if (ModBase.ApplicationStartTick < 1)
			{
				result = "0000-0000-0000-0000";
			}
			else
			{
				string text;
				try
				{
					text = RegistryUtils.TryRead(string.Format("HKEY_LOCAL_MACHINE\\SYSTEM\\Har{0}wareConfig", "D".Lower()), "LastConfig", "Unknown").ToString().Upper()
						.Trim('{', '}');
				}
				catch (Exception ex)
				{
					ProjectData.SetProjectError(ex);
					Logger.Warn(ex, "获取主板标识码失败", LogBehavior.ToastIfDebug, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
					text = "Unknown";
					ProjectData.ClearProjectError();
				}
				string text2;
				try
				{
					text2 = Settings.Get<string>("Identify");
				}
				catch (Exception projectError)
				{
					ProjectData.SetProjectError(projectError);
					text2 = "";
					ProjectData.ClearProjectError();
				}
				if (text2.Length < 3)
				{
					text2 = Conversions.ToString(ModBase.GetTimeMs()) + Conversions.ToString(MyWpfExtension.Computer.Info.AvailablePhysicalMemory);
					Settings.Set("Identify", text2);
				}
				string text3 = (text + text2).GetStableHashCode().ToString("X").EnsureLength('7', 16);
				result = text3.Substring(4, 4) + "-" + text3.Substring(12, 4) + "-" + text3.Substring(0, 4) + "-" + text3.Substring(8, 4);
			}
		}
		catch (Exception ex2)
		{
			ProjectData.SetProjectError(ex2);
			Logger.Error(ex2, string.Format("PCL 无法获取设备识别码，这可能会导致部分设置无法正常存储。{0}{1}详细的错误信息", "\r\n", "\r\n"), LogBehavior.AlertThenFeedback, "E:\\Projects\\PCL\\本体代码\\Plain Craft Launcher 2\\Modules\\ModSecret.vb");
			result = "0000-0000-0000-0000";
			ProjectData.ClearProjectError();
		}
		return result;
	}
}
