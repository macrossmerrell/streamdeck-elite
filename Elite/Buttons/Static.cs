using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using BarRaider.SdTools;
using EliteJournalReader.Events;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// ReSharper disable StringLiteralTypo

//using EliteAPI.Logging;

namespace Elite.Buttons
{

    [PluginActionId("com.mhwlng.elite.static")]
    public class Static : EliteKeypadBase
    {
        protected class PluginSettings
        {
            public static PluginSettings CreateDefaultSettings()
            {
                var instance = new PluginSettings
                {
                    Function = string.Empty,
                    ClickSoundFilename = string.Empty,
                    ImageFilename = string.Empty,
                    Text = string.Empty,
                    TextColor = "#ffffff",
                    TextVerticalPosition = "80",
                    TextBold = "true"
				};

                return instance;
            }

            [JsonProperty(PropertyName = "function")]
            public string Function { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "clickSound")]
            public string ClickSoundFilename { get; set; }

            [FilenameProperty]
            [JsonProperty(PropertyName = "image")]
            public string ImageFilename { get; set; }

            [JsonProperty(PropertyName = "text")]
            public string Text { get; set; }

            [JsonProperty(PropertyName = "textColor")]
            public string TextColor { get; set; }

            [JsonProperty(PropertyName = "textVerticalPosition")]
            public string TextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "textBold")]
            public string TextBold { get; set; }

		}


		PluginSettings settings;
        private CachedSound _clickSound = null;
        private Bitmap _image = null;
        private bool _imageIsGif = false;
        private string _imageFile;


		public Static(SDConnection connection, InitialPayload payload) : base(connection, payload)
        {
            if (payload.Settings == null || payload.Settings.Count == 0)
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Static Constructor #1");

                settings = PluginSettings.CreateDefaultSettings();
                Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();

            }
            else
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Static Constructor #2");

                settings = payload.Settings.ToObject<PluginSettings>();
                InitializeSettings();
            }

            AsyncHelper.RunSync(HandleDisplay);

        }


        public override void KeyPressed(KeyPayload payload)
        {
            EliteKeys.SendKeypress(settings.Function);

            if (_clickSound != null)
            {
                try
                {
                    AudioPlaybackEngine.Instance.PlaySound(_clickSound);
                }
                catch (Exception ex)
                {
                    Logger.Instance.LogMessage(TracingLevel.FATAL, $"PlaySound: {ex}");
                }
            }

		}

		public override void Dispose()
        {
            base.Dispose();

            _image?.Dispose();

				//Logger.Instance.LogMessage(TracingLevel.DEBUG, "Destructor called #1");
		}


        public override void ReceivedSettings(ReceivedSettingsPayload payload)
        {
            //Logger.Instance.LogMessage(TracingLevel.DEBUG, "ReceivedSettings");

            // New in StreamDeck-Tools v2.0:
            BarRaider.SdTools.Tools.AutoPopulateSettings(settings, payload.Settings);
            InitializeSettings();
            AsyncHelper.RunSync(HandleDisplay);
        }

        private async Task HandleDisplay()
        {
            if (string.IsNullOrEmpty(settings.Text))
            {
                if (!string.IsNullOrEmpty(_imageFile))
                    await Connection.SetImageAsync(_imageFile);
                return;
            }

            // An animated GIF can't be drawn onto with GDI+, so just show it as-is.
            if (_imageIsGif)
            {
                await Connection.SetImageAsync(_imageFile);
                return;
            }

            var imgBase64 = _imageFile;

            try
            {
                var converter = new ColorConverter();
                var textColor = string.IsNullOrEmpty(settings.TextColor) ? Color.White : (Color)converter.ConvertFromString(settings.TextColor);
                var vertPos = double.TryParse(settings.TextVerticalPosition, out double vp) ? vp : 80.0;
                var bold = settings.TextBold == "true";

                using (var bitmap = _image != null ? new Bitmap(_image) : new Bitmap(256, 256))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        if (_image == null)
                            graphics.Clear(Color.Black);

                        TextFit.DrawFittedText(graphics, settings.Text, textColor, vertPos, bold, bitmap.Width);
                    }

                    imgBase64 = BarRaider.SdTools.Tools.ImageToBase64(bitmap, true);
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "Static HandleDisplay " + ex);
            }

            if (!string.IsNullOrEmpty(imgBase64))
                await Connection.SetImageAsync(imgBase64);
        }

        private void InitializeSettings()
        {
            if (string.IsNullOrEmpty(settings.TextColor)) settings.TextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.TextVerticalPosition)) settings.TextVerticalPosition = "80";
            if (string.IsNullOrEmpty(settings.TextBold)) settings.TextBold = "true";

            _clickSound = null;
            if (File.Exists(settings.ClickSoundFilename))
            {
                try
                {
                    _clickSound = new CachedSound(settings.ClickSoundFilename);
                }
                catch (Exception ex)
                {
                    Logger.Instance.LogMessage(TracingLevel.FATAL, $"CachedSound: {settings.ClickSoundFilename} {ex}");

					_clickSound = null;
                    settings.ClickSoundFilename = null;
                }
			}

            _image?.Dispose();
            _image = null;
            _imageFile = null;
            _imageIsGif = false;

            if (File.Exists(settings.ImageFilename))
            {
                try
                {
                    _image = StreamDeckCommon.LoadBitmap(settings.ImageFilename);
                    _imageFile = Tools.FileToBase64(settings.ImageFilename, true);
                    _imageIsGif = StreamDeckCommon.CheckForGif(settings.ImageFilename);
                }
                catch (Exception ex)
                {
                    Logger.Instance.LogMessage(TracingLevel.FATAL, $"LoadBitmap: {settings.ImageFilename} {ex}");

                    _image = null;
                    _imageFile = null;
                    _imageIsGif = false;
                    settings.ImageFilename = null;
                }
            }

			Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();
		}

	}
}
