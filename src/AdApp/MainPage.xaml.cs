using MiracleGamesAd;
using MiracleGamesAd.Models;
using System;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using Windows.ApplicationModel.Core;
using Windows.UI.Core;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace AdApp
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        /*
         * 1.Downlodad the SDK  https://doc.mg-ads.com/en/docs/AdSdkService/UwpEngineSdk/SdkDownload
         * 2.Reference the SDK  https://doc.mg-ads.com/en/docs/AdSdkService/UwpEngineSdk/VisualStudioConfig
         */
        public MainPage()
        {
            this.InitializeComponent();
            Loaded += MainPage_Loaded;
            AdvertisingManager.ClickAdEvent += AdvertisingManager_ClickAdEvent;
            AdvertisingManager.CloseAdEvent += AdvertisingManager_CloseAdEvent;
            AdvertisingManager.OpenAdEvent += AdvertisingManager_OpenAdEvent;
            AdvertisingManager.LoadAdCreativeEvent += AdvertisingManager_LoadAdCreativeEvent;
        }

        private const string AppId = "69316b6861328938223cc124";
        private const string SecretKey = "MIGTAgEAMBMGByqGSM49AgEGCCqGSM49AwEHBHkwdwIBAQQgZgULOuiIDYZyGiUyYdGr3odHVN6ebZ1uDwXx7PXiHh2gCgYIKoZIzj0DAQehRANCAASf1FWCfsSn/tXFVRt04C7JkpRG12KSC3wnaJRWb5QWin9dsBk1OR31BCsELMYtWsFhA7e6Q6Fi4Mi6+ub24O5a";
        private const string FullScreenAdUnitId = "b871f83c5e8845f1b43325561bcdd6c7";       //Full-screen:1920 x 1080
        private const string ExitScreenAdUnitId = "5076eab6ae1042b6b92f73ea01981475";       //Exit Ad:1920 x 1080
        private const string BannerAdUnitId = "cb7d9688a2d9499992febb6b642b3625";           //Banner:728 x 90
        private const string InterstitialAdUnitId = "2cb66a1301404561881a3f26b6ce5ba7";     //Interstitial:1024 x 768
        private const string CoupletAdUnitId = "b502f6e6281c43e4b28ea22503471039";          //Couplet:300 x 600
        private const string RewardAdUnitId = "2ae60936ba664fbfb7d92ce3a19c2915";           //Rewarded:1024x768
        private const string FeedAdUnitId = "f152f6caf7a8440f8510bc31534baf4e";             //Feed，The control instance created by the developer
        private const string EmbeddedAdUnitId = "4192966a9db343f48dd2f6308ea9ec30";         //Embed，The control instance created by the developer,

        private async void MainPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                ShowMessage($"MainPage loaded appId={AppId}");
                // ========= Step 1: Call OpenCmp (Core Interface) =========
                PopupCmpSettingOptions popupCmpSettingOptions = new PopupCmpSettingOptions();

                // false (Recommended): Popup only appears once after the user's first selection, compliant with GDPR
                // true: Popup appears every time the app starts, suitable for testing environments
                popupCmpSettingOptions.IgnoreExpiredCheck = false;

                var cmpResult = await ApplicationManager.OpenCmp(AppId, SecretKey, popupCmpSettingOptions).AsTask();
                if (cmpResult.ReturnValue)
                {
                    // CMP popup displayed successfully
                    if (cmpResult.Tag is CmpResult cmpData)
                    {
                        if (cmpData.Success)
                        {
                            // User has made a selection, result data can be retrieved if needed 
                            ShowMessage($"This country needs CMP, CMP result={cmpData.Payload}");
                        }
                        // else: User did not make a selection, continue with the following process
                    }
                }
                else
                {
                    // Failed to display CMP popup, log the error if needed and continue initialization
                    ShowMessage($"The CMP pop-up window is not displayed for the following reasons: 1. CMP is not required in this country, and 2. The CMP pop-up does not appear on the second launch.");
                }

                // ========= Optional: Get Region CMP Requirement (Additional Interface, Used in Specific Scenarios) =========
                // bool isRequired = ApplicationManager.UserRegionCmpRequirement;

                // ========= Step 2: Call Initialize (Core Interface) =========
                var initResult = await ApplicationManager.Initialize(AppId, SecretKey);
                if (initResult.ReturnValue)
                {
                    ShowMessage($"Initialization complete:Token={ApplicationManager.AccessToken.Token}, ExpiresIn={ApplicationManager.AccessToken.ExpiresIn}");

                    // Initialization successful, advertising features are available

                    AdvertisingManager.SetupExitunitId(ExitScreenAdUnitId);
                    var ad = await AdvertisingManager.ShowAd(FullScreenAdUnitId, AdType.FullScreen);
                    if (ad.ReturnValue)
                    {
                    }
                }
                else
                {
                    ShowMessage("Initialization failed");
                    // Initialization failed, troubleshoot based on the error message
                    // Common reasons: network failure, VPN conflict, invalid AppKey/Secret, server exception
                }
            }
            catch (Exception ex)
            {
            }
        }

        public async void OpenCmp()
        {
            try
            {
                bool isUserRegionCmpRequired = ApplicationManager.UserRegionCmpRequirement;
                ShowMessage($"CMP is required in this region, value={isUserRegionCmpRequired.ToString()}");

                //if (isUserRegionCmpRequired) // CMP is required for this region.
                {
                    PopupCmpSettingOptions popupCmpSettingOptions = new PopupCmpSettingOptions();
                    // false (Recommended): Popup only appears once after the user's first selection, compliant with GDPR
                    // true: Popup appears every time the app starts, suitable for testing environments
                    popupCmpSettingOptions.IgnoreExpiredCheck = true;

                    var cmpResult = await ApplicationManager.OpenCmp(AppId, SecretKey, popupCmpSettingOptions);
                    if (cmpResult.ReturnValue)
                    {
                        // CMP popup displayed successfully
                        if (cmpResult.Tag is CmpResult cmpData)
                        {
                            if (cmpData.Success)
                            {
                                // User has made a selection, result data can be retrieved if needed
                                string userChoiceData = cmpData.Payload;
                                ShowMessage($"This country needs CMP, CMP result={cmpData.Payload}");
                            }
                            // else: User did not make a selection, continue with the following process
                        }
                    }
                    else
                    {
                        ShowMessage($"The CMP pop-up window is not displayed for the following reasons: CMP is not required in this country");
                        // Failed to display CMP popup, log the error if needed and continue initialization
                    }
                }
            }
            catch (Exception ex)
            {
            }
        }

        #region //ad example 
        private void AdvertisingManager_OpenAdEvent(object sender, AdOpenEventArgs e)
        {
            ShowMessage($"OpenAdEvent, UnitId={e.UnitId}");
        }

        private void AdvertisingManager_CloseAdEvent(object sender, AdCloseEventArgs e)
        {
            ShowMessage($"CloseAdEvent, UnitId={e.UnitId}, CloseReason={e.CloseReason.ToString()}");
        }

        private void AdvertisingManager_ClickAdEvent(object sender, AdClickEventArgs e)
        {
            ShowMessage($"ClickAdEvent, UnitId={e.UnitId}");
        }
        private void AdvertisingManager_LoadAdCreativeEvent(object sender, LoadAdCreativeEventArgs e)
        {
            ShowMessage($"LoadAdCreativeEvent, UnitId={e.UnitId}, AdStatus={e.Success}");
        }

        public async void ShowFullScreenDefault()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {FullScreenAdUnitId}");
                var result = await AdvertisingManager.ShowAd(FullScreenAdUnitId, AdType.FullScreen);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {FullScreenAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {FullScreenAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }

        public async void ShowFullScreenImage()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {FullScreenAdUnitId}");
                FullScreenAdSettingOptions opt = new FullScreenAdSettingOptions();
                opt.MediaType = "image";
                /*MediaType supported types: web, video;
                  Generally, developers do not need to set this.
                  If no value is provided, a value is selected randomly based on the MG backend configuration.
                 */
                var result = await AdvertisingManager.ShowAd(FullScreenAdUnitId, AdType.FullScreen, opt);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {FullScreenAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {FullScreenAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }

        public async void ShowFullScreenWeb()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {FullScreenAdUnitId}");
                FullScreenAdSettingOptions opt = new FullScreenAdSettingOptions();
                opt.MediaType = "web";
                /*MediaType supported types: web, video;
                  Generally, developers do not need to set this.
                  If no value is provided, a value is selected randomly based on the MG backend configuration.
                 */
                var result = await AdvertisingManager.ShowAd(FullScreenAdUnitId, AdType.FullScreen, opt);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {FullScreenAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {FullScreenAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }


        public async void ShowBannerAdDefault()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {BannerAdUnitId}");
                var opt = new BannerAdSettingOptions();
                opt.VerticalAlignment = VerticalAlignment.Bottom;
                opt.HorizontalAlignment = HorizontalAlignment.Center;
                var result = await AdvertisingManager.ShowAd(BannerAdUnitId, AdType.Banner, opt);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {BannerAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {BannerAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }

        public async void CloseBannerAd()
        {
            var dispatcher = CoreApplication.MainView.CoreWindow.Dispatcher;
            await dispatcher.RunAsync(CoreDispatcherPriority.Normal, () =>
            {
                try
                {
                    AdvertisingManager.CloseAd(BannerAdUnitId);
                }
                catch (Exception)
                {
                }
            });
        }

        public async void ShowBannerAdImage()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {BannerAdUnitId}");
                var opt = new BannerAdSettingOptions();
                opt.MediaType = "image";
                var result = await AdvertisingManager.ShowAd(BannerAdUnitId, AdType.Banner, opt);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {BannerAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {BannerAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }

        public async void ShowBannerAdWeb()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {BannerAdUnitId}");
                var opt = new BannerAdSettingOptions();
                opt.MediaType = "web";
                var result = await AdvertisingManager.ShowAd(BannerAdUnitId, AdType.Banner, opt);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {BannerAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {BannerAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }


        public async void ShowInterstitialAdDefault()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {InterstitialAdUnitId}");
                var result = await AdvertisingManager.ShowAd(InterstitialAdUnitId, AdType.Interstitial);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {InterstitialAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {InterstitialAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }
        public async void ShowInterstitialAdImage()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {InterstitialAdUnitId}");
                var opt = new InterstitialAdSettingOptions();
                opt.MediaType = "image";
                var result = await AdvertisingManager.ShowAd(InterstitialAdUnitId, AdType.Interstitial, opt);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {InterstitialAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {InterstitialAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }
        public async void ShowInterstitialAdWeb()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {InterstitialAdUnitId}");
                var opt = new InterstitialAdSettingOptions();
                opt.MediaType = "web";
                var result = await AdvertisingManager.ShowAd(InterstitialAdUnitId, AdType.Interstitial, opt);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {InterstitialAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {InterstitialAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }


        public async void ShowCoupletAdDefault()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {CoupletAdUnitId}");
                var result = await AdvertisingManager.ShowAd(CoupletAdUnitId, AdType.Couplet);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {CoupletAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {CoupletAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }
        public async void ShowCoupletAdImage()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {CoupletAdUnitId}");
                var opt = new CoupletAdSettingOptions();
                opt.MediaType = "image";
                var result = await AdvertisingManager.ShowAd(CoupletAdUnitId, AdType.Couplet, opt);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {CoupletAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {CoupletAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }
        public async void ShowCoupletAdWeb()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {CoupletAdUnitId}");
                var opt = new CoupletAdSettingOptions();
                opt.MediaType = "web";
                var result = await AdvertisingManager.ShowAd(CoupletAdUnitId, AdType.Couplet, opt);
                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {CoupletAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {CoupletAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }

        public async void ShowRewardAdDefault()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {RewardAdUnitId}");

                var json = "{\"coin\":100}";
                var result = await AdvertisingManager.ShowAd(RewardAdUnitId, AdType.Reward,
                    new RewardAdSettingOptions
                    {
                        //MediaType = "web",//Supported types: web, video; Generally, developers do not need to configure this.;If no value is provided, a random selection is made based on the MG backend configuration.
                        Comment = WebUtility.UrlEncode(json),//Developer-Defined Parameters
                        IsFullScreen = false //Whether to display in full screen. Optional; default is false (1024×768). Set to true for full screen. |
                    });

                if (result.ReturnValue && result.Tag is RewardAdCompleteState completeState)
                {
                    if (completeState.IsCompleted)
                    {
                        ShowMessage($"Show ad completed, UnitId = {RewardAdUnitId}，When the user watches the video in its entirety, the reward logic is triggered.");

                        // When the user watches the video in its entirety, the reward logic is triggered.
                        var comment = WebUtility.UrlDecode(completeState.Comment);
                        // Claim Incentive Ad Rewards Through MG Services
                        AdvertisingManager.ReportAdRewardFulfillment(completeState.UnitId, completeState.ResourceId, completeState.MaterialId, completeState.RewardId);
                    }
                    else
                    {
                        ShowMessage("If a user does not watch the entire video, no reward will be issued.");
                    }
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {RewardAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }

        public async void ShowRewardAdWeb()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {RewardAdUnitId}");

                var json = "{\"coin\":100}";
                var result = await AdvertisingManager.ShowAd(RewardAdUnitId, AdType.Reward,
                    new RewardAdSettingOptions
                    {
                        MediaType = "web",
                        Comment = WebUtility.UrlEncode(json),//Developer-Defined Parameters
                    });

                if (result.ReturnValue && result.Tag is RewardAdCompleteState completeState)
                {
                    if (completeState.IsCompleted)
                    {
                        ShowMessage($"Show ad completed, UnitId = {RewardAdUnitId}，When the user watches the video in its entirety, the reward logic is triggered.");

                        // When the user watches the video in its entirety, the reward logic is triggered.
                        var comment = WebUtility.UrlDecode(completeState.Comment);
                        // Claim Incentive Ad Rewards Through MG Services
                        AdvertisingManager.ReportAdRewardFulfillment(completeState.UnitId, completeState.ResourceId, completeState.MaterialId, completeState.RewardId);
                    }
                    else
                    {
                        ShowMessage("If a user does not watch the entire video, no reward will be issued.");
                    }
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {RewardAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }

        public async void ShowRewardAdVideo()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {RewardAdUnitId}");

                var json = "{\"coin\":100}";
                var result = await AdvertisingManager.ShowAd(RewardAdUnitId, AdType.Reward,
                    new RewardAdSettingOptions
                    {
                        MediaType = "video",
                        Comment = WebUtility.UrlEncode(json),//Developer-Defined Parameters
                    });

                if (result.ReturnValue && result.Tag is RewardAdCompleteState completeState)
                {
                    if (completeState.IsCompleted)
                    {
                        ShowMessage($"Show ad completed, UnitId = {RewardAdUnitId}，When the user watches the video in its entirety, the reward logic is triggered.");

                        // When the user watches the video in its entirety, the reward logic is triggered.
                        var comment = WebUtility.UrlDecode(completeState.Comment);
                        // Claim Incentive Ad Rewards Through MG Services
                        AdvertisingManager.ReportAdRewardFulfillment(completeState.UnitId, completeState.ResourceId, completeState.MaterialId, completeState.RewardId);
                    }
                    else
                    {
                        ShowMessage("If a user does not watch the entire video, no reward will be issued.");
                    }
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {RewardAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }



        public async void ShowFeedAdDefault()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {FeedAdUnitId}");

                var adSettingOptions = new FeedAdSettingOptions
                {
                    Container = FeedContainer  // 开发者创建并维护的控件实例
                };
                var result = await AdvertisingManager.ShowAd(FeedAdUnitId, AdType.Feed, adSettingOptions);

                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {FeedAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {FeedAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }

        public async void ShowEmbedAdDefault()
        {
            try
            {
                ShowMessage($"Show ad, UnitId = {EmbeddedAdUnitId}");

                var adSettingOptions = new EmbedAdSettingOptions
                {
                    Container = EmbedContainer  // 开发者创建并维护的控件实例
                };
                var result = await AdvertisingManager.ShowAd(EmbeddedAdUnitId, AdType.Embeded, adSettingOptions);

                if (result.ReturnValue)
                {
                    ShowMessage($"Show ad completed, UnitId = {EmbeddedAdUnitId}");
                }
                else
                {
                    ShowMessage($"Show ad completed, UnitId = {EmbeddedAdUnitId}，The ad was not displayed");
                }
            }
            catch (Exception)
            {
            }
        }
        #endregion

        private object _loglock = new object();
        private async void ShowMessage(string msg)
        {
            try
            {
                await CoreApplication.MainView.CoreWindow.Dispatcher.RunAsync(CoreDispatcherPriority.Normal, () =>
                {
                    lock (_loglock)
                    {
                        StringBuilder sb = new StringBuilder(txtMessage.Text);
                        sb.AppendLine(msg);
                        txtMessage.Text = sb.ToString();
                    }
                });
            }
            catch (Exception)
            {
            }
        }

        #region //preload ad example
        private void EnableShowPreloadAdBtn(string adUnitid)
        {
            foreach (var item in gridPreloadAd.Children)
            {
                if (item is Button button)
                {
                    if (button.Tag.ToString().Contains($"SHOW_{adUnitid}"))
                    {
                        button.IsEnabled = true;
                        return;
                    }
                }
            }
        }

        private async void btnPreloadAd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btnPreload = (Button)sender;
                string btnTag = btnPreload.Tag.ToString();

                string adUnitId = btnTag.Split('_')[1];
                AdType adType = (AdType)Convert.ToInt32(btnTag.Split('_')[2]);
                ShowMessage($"Ad unit [{adUnitId}] [{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] Start Preloading...");

                var result = await AdvertisingManager.PreloadAd(adUnitId, adType);
                if (result.ReturnValue)
                {
                    EnableShowPreloadAdBtn(adUnitId);
                    ShowMessage($"Ad unit [{adUnitId}] [{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] materials are ready.");
                }
                else
                {
                    ShowMessage($"Ad unit [{adUnitId}] [{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] Preload Failed");
                }
            }
            catch (Exception)
            {

            }
        }

        private async void btnShowPreloadAd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = (Button)sender;
                string btnTag = btn.Tag.ToString();
                string adUnitId = btnTag.Split('_')[1];
                AdType adType = (AdType)Convert.ToInt32(btnTag.Split('_')[2]);
                btn.IsEnabled = false;

                var result = await AdvertisingManager.ShowPreloadAd(adUnitId, adType);
                if (result.ReturnValue)
                {
                    ShowMessage($"Ad unit [{adUnitId}] [{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] Already Displayed.");
                }
                else
                {
                    ShowMessage($"Ad unit [{adUnitId}] [{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] Display Failed.");
                }
            }
            catch (Exception)
            {
            }
        }

        public async void btnShowRewardedPreloadAd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = (Button)sender;
                btn.IsEnabled = false;

                var json = "{\"coin\":100}";
                var result = await AdvertisingManager.ShowPreloadAd(RewardAdUnitId, AdType.Reward,
                    new RewardAdSettingOptions
                    {
                        //MediaType = "video",//Supported types: web, video; Generally, developers do not need to configure this.;If no value is provided, a random selection is made based on the MG backend configuration.
                        Comment = WebUtility.UrlEncode(json),//Developer-Defined Parameters
                    });

                if (result.ReturnValue && result.Tag is RewardAdCompleteState completeState)
                {
                    if (completeState.IsCompleted)
                    {
                        ShowMessage($"Rewarded Ad Already Displayed, UnitId = {RewardAdUnitId}，When the user watches the video in its entirety, the reward logic is triggered.");

                        // When the user watches the video in its entirety, the reward logic is triggered.
                        var comment = WebUtility.UrlDecode(completeState.Comment);
                        // Claim Incentive Ad Rewards Through MG Services
                        AdvertisingManager.ReportAdRewardFulfillment(completeState.UnitId, completeState.ResourceId, completeState.MaterialId, completeState.RewardId);
                    }
                    else
                    {
                        ShowMessage("If a user does not watch the rewarded video, no reward will be issued.");
                    }
                }
                else
                {
                    ShowMessage("This ad is not displaying. Please check whether the settings in the MG backend are correct.");
                }
            }
            catch (Exception)
            {
            }
        }

        private async void btnShowFeedPreloadAd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = (Button)sender;
                btn.IsEnabled = false;
                string btnTag = btn.Tag.ToString();
                string adUnitId = btnTag.Split('_')[1];
                AdType adType = (AdType)Convert.ToInt32(btnTag.Split('_')[2]);

                var adSettingOptions = new FeedAdSettingOptions
                {
                    Container = FeedContainer  // Control instances created and maintained by developers
                };
                var result = await AdvertisingManager.ShowPreloadAd(FeedAdUnitId, AdType.Feed, adSettingOptions);
                if (result.ReturnValue)
                {
                    ShowMessage($"Ad unit [{adUnitId}] [{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] Already Displayed.");
                }
                else
                {
                    ShowMessage($"Ad unit [{adUnitId}] [{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] Display Failed.");
                }
            }
            catch (Exception)
            {
            }
        }

        private async void btnShowEmbedPreloadAd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = (Button)sender;
                btn.IsEnabled = false;
                string btnTag = btn.Tag.ToString();
                string adUnitId = btnTag.Split('_')[1];
                AdType adType = (AdType)Convert.ToInt32(btnTag.Split('_')[2]);

                var adSettingOptions = new EmbedAdSettingOptions
                {
                    Container = EmbedContainer  // Control instances created and maintained by developers
                };
                var result = await AdvertisingManager.ShowPreloadAd(EmbeddedAdUnitId, AdType.Embeded, adSettingOptions);
                if (result.ReturnValue)
                {
                    ShowMessage($"Ad unit [{adUnitId}] [{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] Already Displayed.");
                }
                else
                {
                    ShowMessage($"Ad unit [{adUnitId}] [{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}] Display Failed.");
                }
            }
            catch (Exception)
            {
            }
        }
        #endregion
    }
}
