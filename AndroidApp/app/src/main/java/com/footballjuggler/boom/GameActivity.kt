package com.footballjuggler.boom

import android.annotation.SuppressLint
import android.content.Intent
import android.graphics.Color
import android.os.Bundle
import android.view.View
import android.webkit.WebResourceRequest
import android.webkit.WebResourceResponse
import android.webkit.WebView
import android.webkit.WebViewClient
import android.widget.Button
import android.widget.LinearLayout
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity
import androidx.webkit.WebViewAssetLoader
import java.io.ByteArrayInputStream
import java.io.File

class GameActivity : AppCompatActivity() {
    private lateinit var webView: WebView
    private lateinit var error: LinearLayout
    private lateinit var errorText: TextView
    private lateinit var config: ShellConfig
    private var loader: WebViewAssetLoader? = null

    @SuppressLint("SetJavaScriptEnabled")
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_game)
        config = ShellConfig.load(this)
        webView = findViewById(R.id.web)
        error = findViewById(R.id.error)
        errorText = findViewById(R.id.errorText)
        findViewById<Button>(R.id.retry).setOnClickListener { openGame() }
        findViewById<Button>(R.id.share).setOnClickListener { ShareHelper.shareBest(this) }
        findViewById<Button>(R.id.records).setOnClickListener {
            startActivity(Intent(this, RecordsActivity::class.java))
        }

        webView.setBackgroundColor(Color.BLACK)
        webView.settings.javaScriptEnabled = true
        webView.settings.domStorageEnabled = true
        webView.settings.mediaPlaybackRequiresUserGesture = false
        webView.settings.allowFileAccess = false
        webView.settings.allowContentAccess = false
        webView.addJavascriptInterface(ShellBridge(this), "AndroidShell")
        webView.webViewClient = object : WebViewClient() {
            override fun shouldInterceptRequest(view: WebView, request: WebResourceRequest): WebResourceResponse? {
                if (!config.allows(request.url.host)) return blocked()
                return loader?.shouldInterceptRequest(request.url)
            }

            override fun shouldOverrideUrlLoading(view: WebView, request: WebResourceRequest): Boolean {
                return !config.allows(request.url.host)
            }

            override fun onReceivedError(
                view: WebView,
                request: WebResourceRequest,
                error: android.webkit.WebResourceError
            ) {
                if (request.isForMainFrame) showError(getString(R.string.error_load))
            }
        }
        openGame()
    }

    private fun openGame() {
        val downloaded = File(filesDir, "game/index.html")
        val builder = WebViewAssetLoader.Builder()
        if (downloaded.isFile) {
            builder.addPathHandler(
                "/game/",
                WebViewAssetLoader.InternalStoragePathHandler(this, File(filesDir, "game"))
            )
        } else if (bundled()) {
            builder.addPathHandler("/game/", BundledGameHandler(this))
        } else {
            loader = null
            showError(getString(R.string.error_missing))
            return
        }
        loader = builder.build()
        error.visibility = View.GONE
        webView.visibility = View.VISIBLE
        webView.loadUrl("https://${ShellConfig.LOCAL_HOST}/game/index.html")
    }

    private fun bundled(): Boolean {
        return try {
            assets.open("game/index.html").close()
            true
        } catch (_: Exception) {
            false
        }
    }

    private fun showError(text: String) {
        webView.visibility = View.GONE
        error.visibility = View.VISIBLE
        errorText.text = text
    }

    private fun blocked(): WebResourceResponse {
        return WebResourceResponse(
            "text/plain",
            "utf-8",
            403,
            "Blocked",
            emptyMap(),
            ByteArrayInputStream(ByteArray(0))
        )
    }

    override fun onDestroy() {
        webView.destroy()
        super.onDestroy()
    }
}

private class BundledGameHandler(private val context: android.content.Context) : WebViewAssetLoader.PathHandler {
    override fun handle(path: String): WebResourceResponse? {
        val asset = "game/" + path.trimStart('/')
        return try {
            WebResourceResponse(mime(asset), null, context.assets.open(asset))
        } catch (_: Exception) {
            null
        }
    }

    private fun mime(path: String): String {
        val name = path.substringBefore('?')
        return when {
            name.endsWith(".html") -> "text/html"
            name.endsWith(".js") -> "application/javascript"
            name.endsWith(".css") -> "text/css"
            name.endsWith(".wasm") -> "application/wasm"
            name.endsWith(".png") -> "image/png"
            name.endsWith(".jpg") || name.endsWith(".jpeg") -> "image/jpeg"
            name.endsWith(".json") -> "application/json"
            else -> "application/octet-stream"
        }
    }
}
