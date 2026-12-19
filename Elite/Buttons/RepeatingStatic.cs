using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using BarRaider.SdTools;
using EliteJournalReader;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

// ReSharper disable StringLiteralTypo

//using EliteAPI.Logging;

namespace Elite.Buttons
{

    [PluginActionId("com.mhwlng.elite.repeatingstatic")]
    public class RepeatingStatic : EliteKeypadBase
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
                    TopText = string.Empty,
                    TopTextColor = "#ffffff",
                    TopTextVerticalPosition = "5",
                    TopTextBold = "true",
                    BottomText = string.Empty,
                    BottomTextColor = "#ffffff",
                    BottomTextVerticalPosition = "190",
                    BottomTextBold = "true"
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

            [JsonProperty(PropertyName = "topText")]
            public string TopText { get; set; }

            [JsonProperty(PropertyName = "topTextColor")]
            public string TopTextColor { get; set; }

            [JsonProperty(PropertyName = "topTextVerticalPosition")]
            public string TopTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "topTextBold")]
            public string TopTextBold { get; set; }

            [JsonProperty(PropertyName = "bottomText")]
            public string BottomText { get; set; }

            [JsonProperty(PropertyName = "bottomTextColor")]
            public string BottomTextColor { get; set; }

            [JsonProperty(PropertyName = "bottomTextVerticalPosition")]
            public string BottomTextVerticalPosition { get; set; }

            [JsonProperty(PropertyName = "bottomTextBold")]
            public string BottomTextBold { get; set; }
        }


        PluginSettings settings;
        private CachedSound _clickSound = null;
        private Bitmap _image = null;
        private bool _imageIsGif = false;
        private string _imageFile;
        private SolidBrush _topTextBrush = new SolidBrush(Color.White);
        private SolidBrush _bottomTextBrush = new SolidBrush(Color.White);


        public RepeatingStatic(SDConnection connection, InitialPayload payload) : base(connection, payload)
        {
            if (payload.Settings == null || payload.Settings.Count == 0)
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Repeating Static Constructor #1");

                settings = PluginSettings.CreateDefaultSettings();
                Connection.SetSettingsAsync(JObject.FromObject(settings)).Wait();

            }
            else
            {
                //Logger.Instance.LogMessage(TracingLevel.DEBUG, "Repeating Static Constructor #2");

                settings = payload.Settings.ToObject<PluginSettings>();
                InitializeSettings();
            }

            AsyncHelper.RunSync(HandleDisplay);
        }

        public override void KeyPressed(KeyPayload payload)
        {
            EliteKeys.SendKeypressDown(settings.Function);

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

        public override void KeyReleased(KeyPayload payload)
        {
            EliteKeys.SendKeypressUp(settings.Function);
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
            if (string.IsNullOrEmpty(settings.TopText) && string.IsNullOrEmpty(settings.BottomText))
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
                var topBold = settings.TopTextBold == "true";
                var bottomBold = settings.BottomTextBold == "true";
                var topPos = double.TryParse(settings.TopTextVerticalPosition, out double tp) ? tp : 5.0;
                var bottomPos = double.TryParse(settings.BottomTextVerticalPosition, out double bp) ? bp : 190.0;

                using (var bitmap = _image != null ? new Bitmap(_image) : new Bitmap(256, 256))
                {
                    using (var graphics = Graphics.FromImage(bitmap))
                    {
                        if (_image == null)
                            graphics.Clear(Color.Black);

                        TextFit.DrawFittedText(graphics, settings.TopText, _topTextBrush.Color, topPos, topBold, bitmap.Width);
                        TextFit.DrawFittedText(graphics, settings.BottomText, _bottomTextBrush.Color, bottomPos, bottomBold, bitmap.Width);
                    }

                    imgBase64 = BarRaider.SdTools.Tools.ImageToBase64(bitmap, true);
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "RepeatingStatic HandleDisplay " + ex);
            }

            if (!string.IsNullOrEmpty(imgBase64))
                await Connection.SetImageAsync(imgBase64);
        }

        private void InitializeSettings()
        {
            if (string.IsNullOrEmpty(settings.TopTextColor)) settings.TopTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.TopTextVerticalPosition)) settings.TopTextVerticalPosition = "5";
            if (string.IsNullOrEmpty(settings.BottomTextColor)) settings.BottomTextColor = "#ffffff";
            if (string.IsNullOrEmpty(settings.BottomTextVerticalPosition)) settings.BottomTextVerticalPosition = "190";
            if (string.IsNullOrEmpty(settings.TopTextBold)) settings.TopTextBold = "true";
            if (string.IsNullOrEmpty(settings.BottomTextBold)) settings.BottomTextBold = "true";

            try
            {
                var converter = new ColorConverter();
                _topTextBrush = new SolidBrush((Color)converter.ConvertFromString(settings.TopTextColor));
                _bottomTextBrush = new SolidBrush((Color)converter.ConvertFromString(settings.BottomTextColor));
            }
            catch (Exception ex)
            {
                Logger.Instance.LogMessage(TracingLevel.FATAL, "RepeatingStatic InitializeSettings " + ex);
            }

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
