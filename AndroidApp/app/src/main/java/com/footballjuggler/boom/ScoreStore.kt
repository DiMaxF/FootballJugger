package com.footballjuggler.boom

import android.content.Context

object ScoreStore {
    private const val PREF = "shell"
    private const val BEST = "best"
    private const val LIST = "list"
    private const val REMIND = "remind"

    fun add(context: Context, score: Int) {
        if (score <= 0) return
        val prefs = prefs(context)
        val best = maxOf(prefs.getInt(BEST, 0), score)
        val line = "$score:${System.currentTimeMillis()}"
        val lines = listOf(line) + prefs.getString(LIST, "").orEmpty().lines().filter { it.isNotBlank() }
        prefs.edit()
            .putInt(BEST, best)
            .putString(LIST, lines.take(20).joinToString("\n"))
            .apply()
    }

    fun best(context: Context): Int = prefs(context).getInt(BEST, 0)

    fun recent(context: Context): List<Int> {
        return prefs(context).getString(LIST, "").orEmpty().lines().mapNotNull { line ->
            line.substringBefore(':').toIntOrNull()
        }
    }

    fun remindersOn(context: Context): Boolean = prefs(context).getBoolean(REMIND, false)

    fun setReminders(context: Context, on: Boolean) {
        prefs(context).edit().putBoolean(REMIND, on).apply()
    }

    private fun prefs(context: Context) =
        context.getSharedPreferences(PREF, Context.MODE_PRIVATE)
}
