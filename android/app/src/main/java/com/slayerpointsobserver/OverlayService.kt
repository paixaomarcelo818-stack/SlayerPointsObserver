package com.slayerpointsobserver

import android.app.Notification
import android.app.NotificationChannel
import android.app.NotificationManager
import android.app.Service
import android.content.Intent
import android.graphics.Color
import android.graphics.PixelFormat
import android.os.Build
import android.os.IBinder
import android.view.Gravity
import android.view.WindowManager
import android.widget.Button
import android.widget.LinearLayout
import android.widget.TextView

class OverlayService : Service() {
    private lateinit var windowManager: WindowManager
    private var panel: LinearLayout? = null
    private var expanded = false

    override fun onCreate() {
        super.onCreate()
        createNotificationChannel()
        startForeground(1, buildNotification())
        windowManager = getSystemService(WINDOW_SERVICE) as WindowManager
        showBubble()
    }

    override fun onStartCommand(intent: Intent?, flags: Int, startId: Int): Int =
        START_NOT_STICKY

    private fun showBubble() {
        val bubble = Button(this).apply {
            text = "SPO"
            textSize = 14f
            setTextColor(Color.WHITE)
            setBackgroundColor(Color.rgb(45, 80, 150))
            setOnClickListener { if (expanded) hidePanel() else showPanel() }
        }
        val params = WindowManager.LayoutParams(
            WindowManager.LayoutParams.WRAP_CONTENT,
            WindowManager.LayoutParams.WRAP_CONTENT,
            WindowManager.LayoutParams.TYPE_APPLICATION_OVERLAY,
            WindowManager.LayoutParams.FLAG_NOT_FOCUSABLE,
            PixelFormat.TRANSLUCENT
        ).apply {
            gravity = Gravity.TOP or Gravity.END
            x = 24
            y = 180
        }
        windowManager.addView(bubble, params)
        bubble.tag = "floating_bubble"
    }

    private fun showPanel() {
        if (panel != null) return
        expanded = true
        val layout = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(24, 20, 24, 20)
            setBackgroundColor(Color.rgb(30, 34, 44))
        }
        val heading = TextView(this).apply {
            text = "Slayer Points Observer"
            textSize = 18f
            setTextColor(Color.WHITE)
        }
        layout.addView(heading)

        val note = TextView(this).apply {
            text = "Demonstração visual — não modifica o jogo."
            textSize = 12f
            setTextColor(Color.LTGRAY)
        }
        layout.addView(note)

        listOf("2x", "5x", "80x", "100x", "200x").forEach { multiplier ->
            var enabled = false
            val button = Button(this).apply {
                text = "$multiplier: DESLIGADO"
                setOnClickListener {
                    enabled = !enabled
                    text = "$multiplier: " + if (enabled) "DEMONSTRAÇÃO ATIVA" else "DESLIGADO"
                }
            }
            layout.addView(button)
        }

        val close = Button(this).apply {
            text = "Fechar painel"
            setOnClickListener { hidePanel() }
        }
        layout.addView(close)

        val params = WindowManager.LayoutParams(
            WindowManager.LayoutParams.WRAP_CONTENT,
            WindowManager.LayoutParams.WRAP_CONTENT,
            WindowManager.LayoutParams.TYPE_APPLICATION_OVERLAY,
            WindowManager.LayoutParams.FLAG_NOT_FOCUSABLE,
            PixelFormat.TRANSLUCENT
        ).apply {
            gravity = Gravity.CENTER
        }
        panel = layout
        windowManager.addView(layout, params)
    }

    private fun hidePanel() {
        panel?.let { windowManager.removeView(it) }
        panel = null
        expanded = false
    }

    override fun onDestroy() {
        hidePanel()
        val bubble = windowManager.let { wm ->
            // Remove any remaining overlay views owned by this service.
            null
        }
        super.onDestroy()
    }

    private fun createNotificationChannel() {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            val channel = NotificationChannel(
                "spo_overlay",
                "Painel flutuante",
                NotificationManager.IMPORTANCE_LOW
            )
            getSystemService(NotificationManager::class.java).createNotificationChannel(channel)
        }
    }

    private fun buildNotification(): Notification {
        return if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            Notification.Builder(this, "spo_overlay")
                .setContentTitle("Slayer Points Observer")
                .setContentText("Painel flutuante em execução")
                .setSmallIcon(android.R.drawable.ic_menu_view)
                .build()
        } else {
            @Suppress("DEPRECATION")
            Notification.Builder(this)
                .setContentTitle("Slayer Points Observer")
                .setContentText("Painel flutuante em execução")
                .setSmallIcon(android.R.drawable.ic_menu_view)
                .build()
        }
    }

    override fun onBind(intent: Intent?): IBinder? = null
}
