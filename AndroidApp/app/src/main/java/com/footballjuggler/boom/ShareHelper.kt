package com.footballjuggler.boom

import android.content.Context
import android.content.Intent
import android.widget.Toast

object ShareHelper {
    fun shareBest(context: Context) {
        val score = ScoreStore.best(context)
        if (score <= 0) {
            Toast.makeText(context, R.string.share_empty, Toast.LENGTH_SHORT).show()
            return
        }
        val text = context.getString(R.string.share_text, score)
        val send = Intent(Intent.ACTION_SEND).apply {
            type = "text/plain"
            putExtra(Intent.EXTRA_TEXT, text)
        }
        context.startActivity(Intent.createChooser(send, context.getString(R.string.share)))
    }
}
