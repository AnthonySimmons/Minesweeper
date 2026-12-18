using System;

using Android.App;
using Android.Content.PM;
using Android.OS;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;
namespace Minesweeper.Android
{
	[Activity(Label = "Minesweeper", MainLauncher = true,
		ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize)]
	public class MainActivity : FormsAppCompatActivity
	{
		protected override void OnCreate (Bundle bundle)
		{
			base.OnCreate (bundle);
			Xamarin.Forms.Forms.Init (this, bundle);

			int width = ConvertPixelsToDp (Resources.DisplayMetrics.WidthPixels);
			int height = ConvertPixelsToDp (Resources.DisplayMetrics.HeightPixels);
			MineFieldFactory.Height = height;
			MineFieldFactory.Width = width;
			LoadApplication (new App ());
		}

		private int ConvertPixelsToDp(float pixels)
		{
			return (int)((pixels) / Resources.DisplayMetrics.Density);
		}
	}
}

