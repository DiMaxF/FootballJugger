package com.footballjuggler.boom

import android.Manifest
import android.content.Intent
import android.content.pm.PackageManager
import android.os.Build
import android.os.Bundle
import android.widget.Button
import android.widget.TextView
import androidx.activity.result.contract.ActivityResultContracts
import androidx.appcompat.app.AppCompatActivity
import androidx.appcompat.widget.SwitchCompat
import androidx.core.content.ContextCompat

class MainActivity : AppCompatActivity() {
    private lateinit var remindSwitch: SwitchCompat
    private var ignoreSwitch = false

    private val askNotifications = registerForActivityResult(
        ActivityResultContracts.RequestPermission()
    ) { granted ->
        if (granted) ReminderScheduler.enable(this)
        else {
            ReminderScheduler.disable(this)
            setSwitch(false)
        }
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_main)
        findViewById<Button>(R.id.play).setOnClickListener {
            startActivity(Intent(this, GameActivity::class.java))
        }
        findViewById<Button>(R.id.records).setOnClickListener {
            startActivity(Intent(this, RecordsActivity::class.java))
        }
        remindSwitch = findViewById(R.id.remind)
        if (ScoreStore.remindersOn(this) && !canNotify()) ReminderScheduler.disable(this)
        setSwitch(ScoreStore.remindersOn(this))
        remindSwitch.setOnCheckedChangeListener { _, checked ->
            if (ignoreSwitch) return@setOnCheckedChangeListener
            if (!checked) {
                ReminderScheduler.disable(this)
                return@setOnCheckedChangeListener
            }
            if (Build.VERSION.SDK_INT >= 33 && !canNotify()) {
                askNotifications.launch(Manifest.permission.POST_NOTIFICATIONS)
            } else {
                ReminderScheduler.enable(this)
            }
        }
    }

    override fun onResume() {
        super.onResume()
        findViewById<TextView>(R.id.best).text = getString(R.string.best, ScoreStore.best(this))
    }

    private fun canNotify(): Boolean {
        if (Build.VERSION.SDK_INT < 33) return true
        return ContextCompat.checkSelfPermission(
            this,
            Manifest.permission.POST_NOTIFICATIONS
        ) == PackageManager.PERMISSION_GRANTED
    }

    private fun setSwitch(on: Boolean) {
        ignoreSwitch = true
        remindSwitch.isChecked = on
        ignoreSwitch = false
    }
}
