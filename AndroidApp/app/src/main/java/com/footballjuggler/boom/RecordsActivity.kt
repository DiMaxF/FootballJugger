package com.footballjuggler.boom

import android.os.Bundle
import android.view.View
import android.widget.Button
import android.widget.LinearLayout
import android.widget.TextView
import androidx.appcompat.app.AppCompatActivity

class RecordsActivity : AppCompatActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContentView(R.layout.activity_records)
        findViewById<Button>(R.id.share).setOnClickListener { ShareHelper.shareBest(this) }
    }

    override fun onResume() {
        super.onResume()
        val scores = ScoreStore.recent(this)
        findViewById<TextView>(R.id.best).text = getString(R.string.best, ScoreStore.best(this))
        findViewById<TextView>(R.id.empty).visibility = if (scores.isEmpty()) View.VISIBLE else View.GONE
        val list = findViewById<LinearLayout>(R.id.list)
        list.removeAllViews()
        for (score in scores) {
            val row = TextView(this)
            row.text = score.toString()
            row.textSize = 20f
            row.setPadding(0, 12, 0, 12)
            list.addView(row)
        }
    }
}
