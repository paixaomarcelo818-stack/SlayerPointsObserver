package com.nexus.slayercontrolcenter;

import android.app.Activity;
import android.content.Intent;
import android.net.Uri;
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

import java.io.BufferedReader;
import java.io.InputStreamReader;
import java.net.HttpURLConnection;
import java.net.URL;

public final class MainActivity extends Activity {
    private static final String GAME_PACKAGE = "com.pabloleban.IdleSlayer";
    private static final String TARGET_VERSION = "7.4.5";
    private static final String NEXUS_VERSION = "2.6.0";
    private static final String RELEASES_URL = "https://github.com/paixaomarcelo818-stack/SlayerPointsObserver/releases/latest";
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

        @JavascriptInterface
        public void checkForUpdates() {
            new Thread(() -> {
                HttpURLConnection connection = null;
                JSONObject response = new JSONObject();
                try {
                    URL url = new URL("https://api.github.com/repos/paixaomarcelo818-stack/SlayerPointsObserver/releases/latest");
                    connection = (HttpURLConnection) url.openConnection();
                    connection.setRequestMethod("GET");
                    connection.setConnectTimeout(8000);
                    connection.setReadTimeout(8000);
                    connection.setRequestProperty("Accept", "application/vnd.github+json");
                    connection.setRequestProperty("User-Agent", "NEXUS-Slayer-Control-Center");
                    int status = connection.getResponseCode();
                    if (status == 404) response.put("status", "NO_RELEASE");
                    else if (status != 200) { response.put("status", "ERROR"); response.put("message", "GitHub respondeu HTTP " + status); }
                    else {
                        StringBuilder body = new StringBuilder();
                        try (BufferedReader reader = new BufferedReader(new InputStreamReader(connection.getInputStream()))) {
                            String line; while ((line = reader.readLine()) != null) body.append(line);
                        }
                        JSONObject release = new JSONObject(body.toString());
                        String tag = release.optString("tag_name", "");
                        response.put("tag", tag);
                        response.put("url", release.optString("html_url", RELEASES_URL));
                        response.put("status", tag.equalsIgnoreCase("v" + NEXUS_VERSION) || tag.equalsIgnoreCase(NEXUS_VERSION) ? "CURRENT" : "UPDATE_AVAILABLE");
                    }
                } catch (Exception error) {
                    try { response.put("status", "ERROR"); response.put("message", error.getClass().getSimpleName()); } catch (JSONException ignored) { }
                } finally { if (connection != null) connection.disconnect(); }
                final String payload = response.toString();
                runOnUiThread(() -> { if (webView != null) webView.evaluateJavascript("window.onNexusUpdateResult(" + JSONObject.quote(payload) + ")", null); });
            }).start();
        }

        @JavascriptInterface
        public void openLatestRelease() {
            try { startActivity(new Intent(Intent.ACTION_VIEW, Uri.parse(RELEASES_URL))); } catch (Exception ignored) { }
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
