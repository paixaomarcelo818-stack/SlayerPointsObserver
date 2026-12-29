package com.nexus.slayercontrolcenter;

import android.app.Activity;
import android.content.pm.PackageInfo;
import android.content.pm.PackageManager;
import android.os.Build;
import android.os.Bundle;
import android.view.Window;
import android.view.WindowManager;
import android.webkit.JavascriptInterface;
import android.webkit.WebChromeClient;
import android.webkit.WebResourceRequest;
import android.webkit.WebSettings;
import android.webkit.WebView;
import android.webkit.WebViewClient;

import org.json.JSONException;
import org.json.JSONObject;

public final class MainActivity extends Activity {
    private static final String GAME_PACKAGE = "com.pabloleban.IdleSlayer";
    private static final String TARGET_VERSION = "7.4.5";
    private WebView webView;

    public final class GameInfoBridge {
        @JavascriptInterface
        public String getInstalledGameInfo() {
            JSONObject result = new JSONObject();
            try {
                PackageInfo info;
                if (Build.VERSION.SDK_INT >= 33) {
                    info = getPackageManager().getPackageInfo(
                        GAME_PACKAGE, PackageManager.PackageInfoFlags.of(0));
                } else {
                    info = getPackageManager().getPackageInfo(GAME_PACKAGE, 0);
                }
                long versionCode = Build.VERSION.SDK_INT >= 28
                    ? info.getLongVersionCode() : info.versionCode;
                String versionName = info.versionName == null ? "desconhecida" : info.versionName;
                result.put("installed", true);
                result.put("packageName", GAME_PACKAGE);
                result.put("versionName", versionName);
                result.put("versionCode", versionCode);
                result.put("status", TARGET_VERSION.equals(versionName)
                    ? "ALVO_CONHECIDO_NAO_VALIDADO"
                    : "VERSAO_DIFERENTE_OU_DESCONHECIDA");
            } catch (PackageManager.NameNotFoundException e) {
                putError(result, "JOGO_NAO_INSTALADO");
            } catch (JSONException e) {
                putError(result, "ERRO_AO_LER_VERSAO");
            }
            return result.toString();
        }

        private void putError(JSONObject result, String status) {
            try {
                result.put("installed", false);
                result.put("packageName", GAME_PACKAGE);
                result.put("status", status);
            } catch (JSONException ignored) {
                // The fallback JSON object remains valid even if an optional field cannot be added.
            }
        }
    }

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        Window window = getWindow();
        window.setStatusBarColor(android.graphics.Color.rgb(7, 9, 22));
        window.setNavigationBarColor(android.graphics.Color.rgb(7, 9, 22));
        window.addFlags(WindowManager.LayoutParams.FLAG_DRAWS_SYSTEM_BAR_BACKGROUNDS);

        webView = new WebView(this);
        webView.setBackgroundColor(android.graphics.Color.rgb(7, 9, 22));
        WebSettings settings = webView.getSettings();
        settings.setJavaScriptEnabled(true);
        settings.setDomStorageEnabled(true);
        // Only the bundled, trusted asset is loaded; external navigation is blocked below.
        settings.setAllowFileAccess(true);
        settings.setAllowContentAccess(false);
        settings.setAllowFileAccessFromFileURLs(false);
        settings.setAllowUniversalAccessFromFileURLs(false);
        settings.setMixedContentMode(WebSettings.MIXED_CONTENT_NEVER_ALLOW);
        webView.addJavascriptInterface(new GameInfoBridge(), "NexusBridge");
        webView.setWebViewClient(new WebViewClient() {
            @Override
            public boolean shouldOverrideUrlLoading(WebView view, WebResourceRequest request) {
                return !request.getUrl().toString().startsWith("file:///android_asset/");
            }

            @Override
            public boolean shouldOverrideUrlLoading(WebView view, String url) {
                return !url.startsWith("file:///android_asset/");
            }
        });
        webView.setWebChromeClient(new WebChromeClient());
        setContentView(webView);
        webView.loadUrl("file:///android_asset/index.html");
    }

    @Override
    public void onBackPressed() {
        if (webView != null && webView.canGoBack()) {
            webView.goBack();
        } else {
            super.onBackPressed();
        }
    }

    @Override
    protected void onDestroy() {
        if (webView != null) {
            webView.removeJavascriptInterface("NexusBridge");
            webView.destroy();
            webView = null;
        }
        super.onDestroy();
    }
}
