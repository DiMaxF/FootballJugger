package com.footballjuggler.boom

import android.content.Context
import org.json.JSONObject

data class ShellConfig(val allowedHost: String) {
    fun allows(host: String?): Boolean {
        if (host == null) return false
        if (host.equals(LOCAL_HOST, ignoreCase = true)) return true
        return allowedHost.isNotEmpty() && host.equals(allowedHost, ignoreCase = true)
    }

    companion object {
        const val LOCAL_HOST = "appassets.androidplatform.net"

        fun load(context: Context): ShellConfig {
            val text = context.assets.open("shell_config.json").bufferedReader().use { it.readText() }
            val raw = JSONObject(text).optString("allowedHost")
            return ShellConfig(normalize(raw))
        }

        private fun normalize(raw: String): String {
            var host = raw.trim()
            host = host.removePrefix("https://").removePrefix("http://")
            val slash = host.indexOf('/')
            if (slash >= 0) host = host.substring(0, slash)
            return host.trim()
        }
    }
}
