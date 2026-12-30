using System;
using Epic.OnlineServices;
using Epic.OnlineServices.Auth;
using Epic.OnlineServices.Platform;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Unisave.EpicAuthentication.Examples.SimpleDemo
{
    public class ExampleLoginController : MonoBehaviour
    {
        public Button loginButton;
        public TMP_Text guideText;

        private BasicEOSSDKComponent sdkComponent;
        private object activeLogin;
        
        void Start()
        {
            // get the SDK component responsible for the management of the EOS SDK
            sdkComponent = BasicEOSSDKComponent.Instance;
            if (sdkComponent == null)
            {
                guideText.text =
                    "ERROR: The BasicEOSSDKComponent seems to be " +
                    "missing from the scene.";
                loginButton.interactable = false;
                return;
            }
            
            // register the button click handler
            loginButton.onClick.AddListener(OnLoginClick);
        }

        async void OnLoginClick()
        {
            if (!isActiveAndEnabled || activeLogin != null || !loginButton.interactable)
                return;

            // Ignore completions from a previous activation of the demo.
            object attempt = new object();
            activeLogin = attempt;
            loginButton.interactable = false;
            guideText.text = "Getting platform interface...\n";

            try
            {
                PlatformInterface platform = sdkComponent.PlatformInterface;
                if (platform == null)
                {
                    guideText.text +=
                        "ERROR: Platform interface has failed to initialize.\n" +
                        "Check the console for more info.\n";
                    return;
                }

                guideText.text += "Logging EOS in via Auth interface...\n";
                LoginCallbackInfo info = await sdkComponent.AuthLogin(
                    authToolHost: "localhost:6547",
                    authToolCredentialName: "me"
                );
                if (activeLogin != attempt)
                    return;

                if (info.ResultCode != Result.Success)
                {
                    guideText.text += $"ERROR: EOS Auth login failed: {info.ResultCode}\n";
                    return;
                }
                guideText.text +=
                    $"Done. Your EpicAccountId is: {sdkComponent.EpicAccountId}\n";

                guideText.text += "Logging EOS in via Connect interface...\n";
                Result connectResult = await sdkComponent.ConnectLoginOrRegister();
                if (activeLogin != attempt)
                    return;

                if (connectResult != Result.Success)
                {
                    guideText.text += $"ERROR: EOS Connect login failed: {connectResult}\n";
                    return;
                }
                guideText.text +=
                    $"Done. Your ProductUserId is: {sdkComponent.ProductUserId}\n";

                guideText.text += "Logging into Unisave using the Epic user session...\n";
                EpicLoginResponse response = await this.LoginUnisaveViaEpic(platform);
                if (activeLogin != attempt)
                    return;

                guideText.text += $"Done. Your Unisave player ID is: {response.PlayerId}\n";
                guideText.text += "\n<b>Success!</b>\n";
                activeLogin = null;
            }
            catch (Exception e)
            {
                if (activeLogin == attempt)
                    guideText.text += $"ERROR: Epic login failed: {e.GetType().Name}\n";
            }
            finally
            {
                if (activeLogin == attempt)
                    ResetLogin();
            }
        }

        void OnDisable()
        {
            // Unisave may skip the continuation when this component is disabled.
            if (activeLogin != null)
                ResetLogin();
        }

        private void ResetLogin()
        {
            activeLogin = null;
            if (loginButton != null)
                loginButton.interactable = true;
        }
    }
}