package com.footballjuggler.boom

import android.app.NotificationChannel
import android.app.NotificationManager
import android.app.PendingIntent
import android.content.Context
import android.content.Intent
import android.os.Build
import androidx.core.app.NotificationCompat
import androidx.work.ExistingPeriodicWorkPolicy
import androidx.work.PeriodicWorkRequestBuilder
import androidx.work.WorkManager
import androidx.work.Worker
import androidx.work.WorkerParameters
import java.util.concurrent.TimeUnit

object ReminderScheduler {
    private const val WORK = "daily_play"
    private const val CHANNEL = "reminder"

    fun enable(context: Context) {
        ScoreStore.setReminders(context, true)
        val request = PeriodicWorkRequestBuilder<ReminderWorker>(24, TimeUnit.HOURS)
            .setInitialDelay(24, TimeUnit.HOURS)
            .build()
        WorkManager.getInstance(context).enqueueUniquePeriodicWork(
            WORK,
            ExistingPeriodicWorkPolicy.UPDATE,
            request
        )
        notify(context, context.getString(R.string.notify_ready_title), context.getString(R.string.notify_ready_text), 1)
    }

    fun disable(context: Context) {
        ScoreStore.setReminders(context, false)
        WorkManager.getInstance(context).cancelUniqueWork(WORK)
    }

    fun notify(context: Context, title: String, text: String, id: Int) {
        ensureChannel(context)
        val intent = Intent(context, MainActivity::class.java)
        val flags = PendingIntent.FLAG_UPDATE_CURRENT or PendingIntent.FLAG_IMMUTABLE
        val pending = PendingIntent.getActivity(context, 0, intent, flags)
        val notification = NotificationCompat.Builder(context, CHANNEL)
            .setSmallIcon(R.drawable.ic_notification)
            .setContentTitle(title)
            .setContentText(text)
            .setContentIntent(pending)
            .setAutoCancel(true)
            .build()
        val manager = context.getSystemService(NotificationManager::class.java)
        manager.notify(id, notification)
    }

    private fun ensureChannel(context: Context) {
        if (Build.VERSION.SDK_INT < 26) return
        val channel = NotificationChannel(
            CHANNEL,
            context.getString(R.string.notify_channel),
            NotificationManager.IMPORTANCE_DEFAULT
        )
        context.getSystemService(NotificationManager::class.java).createNotificationChannel(channel)
    }
}

class ReminderWorker(context: Context, params: WorkerParameters) : Worker(context, params) {
    override fun doWork(): Result {
        if (!ScoreStore.remindersOn(applicationContext)) return Result.success()
        ReminderScheduler.notify(
            applicationContext,
            applicationContext.getString(R.string.notify_title),
            applicationContext.getString(R.string.notify_text),
            2
        )
        return Result.success()
    }
}
