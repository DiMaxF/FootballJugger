package com.footballjuggler.boom

import android.content.Context
import android.os.Build
import android.os.VibrationEffect
import android.os.Vibrator
import android.webkit.JavascriptInterface

class ShellBridge(private val context: Context) {
    @JavascriptInterface
    fun saveScore(score: String) {
        val value = score.toIntOrNull() ?: return
        ScoreStore.add(context.applicationContext, value)
    }

    @JavascriptInterface
    fun share(score: String) {
        val value = score.toIntOrNull() ?: 0
        if (value > 0) ScoreStore.add(context.applicationContext, value)
        val activity = context
        if (activity is android.app.Activity) {
            activity.runOnUiThread { ShareHelper.shareBest(activity) }
        }
    }

    @JavascriptInterface
    fun vibrate() {
        val vibrator = context.getSystemService(Vibrator::class.java) ?: return
        if (Build.VERSION.SDK_INT >= 26) {
            vibrator.vibrate(VibrationEffect.createOneShot(20, VibrationEffect.DEFAULT_AMPLITUDE))
        } else {
            @Suppress("DEPRECATION")
            vibrator.vibrate(20)
        }
    }
}
