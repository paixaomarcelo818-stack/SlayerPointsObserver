package com.slayerpointsobserver

import android.app.Notification
import android.app.NotificationChannel
import android.app.NotificationManager
import android.app.Service
import android.content.Intent
import android.graphics.Color
import android.graphics.PixelFormat
import android.graphics.Typeface
import android.graphics.drawable.GradientDrawable
import android.os.Build
import android.os.IBinder
import android.view.Gravity
import android.view.WindowManager
import android.widget.Button
import android.widget.LinearLayout
import android.widget.ScrollView
import android.widget.TextView

class OverlayService : Service() {
    private lateinit var windowManager: WindowManager
    private var panel: LinearLayout? = null
    private var bubble: Button? = null
    private var expanded = false

    private val background = Color.rgb(10, 14, 25)
    private val surface = Color.rgb(20, 28, 45)
    private val accent = Color.rgb(0, 220, 190)
    private val muted = Color.rgb(145, 160, 183)
    private val white = Color.rgb(238, 245, 255)

    override fun onCreate() {
        super.onCreate()
        createNotificationChannel()
        startForeground(1, buildNotification())
        windowManager = getSystemService(WINDOW_SERVICE) as WindowManager
        showBubble()
    }

    override fun onStartCommand(intent: Intent?, flags: Int, startId: Int): Int = START_NOT_STICKY

    private fun dp(value: Int): Int = (value * resources.displayMetrics.density).toInt()

    private fun rounded(color: Int, radius: Int = 18, stroke: Int = 0): GradientDrawable =
        GradientDrawable().apply {
            setColor(color)
            cornerRadius = dp(radius).toFloat()
            if (stroke != 0) setStroke(dp(1), stroke)
        }

    private fun label(value: String, size: Float, color: Int, bold: Boolean = false) =
        TextView(this).apply {
            text = value
            textSize = size
            setTextColor(color)
            if (bold) typeface = Typeface.create("sans-serif", Typeface.BOLD)
        }

    private fun section(title: String): TextView =
        label(title.uppercase(), 11f, accent, true).apply {
            letterSpacing = 0.12f
            setPadding(0, dp(18), 0, dp(9))
        }

    private fun showBubble() {
        val button = Button(this).apply {
            text = "N"
            textSize = 18f
            typeface = Typeface.DEFAULT_BOLD
            setTextColor(background)
            background = rounded(accent, 24)
            minWidth = dp(54)
            minHeight = dp(54)
            setOnClickListener { if (expanded) hidePanel() else showPanel() }
        }
        val params = WindowManager.LayoutParams(
            dp(56), dp(56),
            WindowManager.LayoutParams.TYPE_APPLICATION_OVERLAY,
            WindowManager.LayoutParams.FLAG_NOT_FOCUSABLE,
            PixelFormat.TRANSLUCENT
        ).apply {
            gravity = Gravity.TOP or Gravity.END
            x = dp(18)
            y = dp(170)
        }
        bubble = button
        windowManager.addView(button, params)
    }

    private fun showPanel() {
        if (panel != null) return
        expanded = true

        val content = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(dp(18), dp(18), dp(18), dp(16))
            background = rounded(background, 24, Color.rgb(42, 62, 86))
        }

        val brandRow = LinearLayout(this).apply {
            orientation = LinearLayout.HORIZONTAL
            gravity = Gravity.CENTER_VERTICAL
        }
        val brandMark = TextView(this).apply {
            text = "N"
            textSize = 22f
            typeface = Typeface.DEFAULT_BOLD
            setTextColor(background)
            gravity = Gravity.CENTER
            background = rounded(accent, 14)
            layoutParams = LinearLayout.LayoutParams(dp(44), dp(44))
        }
        val brandText = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(dp(11), 0, 0, 0)
            addView(label("NEXUS", 20f, white, true))
            addView(label("SLAYER CONTROL CENTER", 9f, muted, true))
        }
        brandRow.addView(brandMark)
        brandRow.addView(brandText, LinearLayout.LayoutParams(0, -2, 1f))
        val closeTop = TextView(this).apply {
            text = "✕"
            textSize = 18f
            setTextColor(muted)
            gravity = Gravity.CENTER
            setPadding(dp(10), dp(8), dp(4), dp(8))
            setOnClickListener { hidePanel() }
        }
        brandRow.addView(closeTop)
        content.addView(brandRow)

        val status = LinearLayout(this).apply {
            orientation = LinearLayout.HORIZONTAL
            gravity = Gravity.CENTER_VERTICAL
            setPadding(dp(12), dp(10), dp(12), dp(10))
            background = rounded(surface, 14)
        }
        val statusDot = label("●", 12f, accent, true)
        status.addView(statusDot)
        status.addView(label("  PAINEL ATIVO", 11f, white, true))
        val demoTag = label("MODO DEMO", 9f, accent, true).apply { gravity = Gravity.END }
        status.addView(demoTag, LinearLayout.LayoutParams(0, -2, 1f))
        val statusParams = LinearLayout.LayoutParams(-1, -2).apply { topMargin = dp(16) }
        content.addView(status, statusParams)

        content.addView(section("Multiplicadores • interface demonstrativa"))
        val multiplierGrid = LinearLayout(this).apply { orientation = LinearLayout.VERTICAL }
        val values = listOf("2X", "5X", "80X", "100X", "200X")
        values.chunked(2).forEach { pair ->
            val row = LinearLayout(this).apply { orientation = LinearLayout.HORIZONTAL }
            pair.forEach { value ->
                var enabled = false
                val toggle = Button(this).apply {
                    text = "$value  •  OFF"
                    textSize = 11f
                    isAllCaps = false
                    setTextColor(white)
                    background = rounded(surface, 13, Color.rgb(48, 68, 91))
                    setPadding(dp(4), dp(8), dp(4), dp(8))
                    setOnClickListener {
                        enabled = !enabled
                        text = "$value  •  " + if (enabled) "DEMO ON" else "OFF"
                        setTextColor(if (enabled) accent else white)
                    }
                }
                val lp = LinearLayout.LayoutParams(0, dp(48), 1f).apply {
                    if (row.childCount > 0) leftMargin = dp(8)
                }
                row.addView(toggle, lp)
            }
            if (pair.size == 1) row.addView(TextView(this), LinearLayout.LayoutParams(0, dp(48), 1f).apply { leftMargin = dp(8) })
            val rowLp = LinearLayout.LayoutParams(-1, -2).apply { topMargin = dp(7) }
            multiplierGrid.addView(row, rowLp)
        }
        content.addView(multiplierGrid)

        content.addView(section("Central de monitoramento"))
        val monitorCard = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(dp(13), dp(12), dp(13), dp(12))
            background = rounded(surface, 15)
        }
        monitorCard.addView(label("●  Serviço do painel funcionando", 12f, accent, true))
        val monitorNote = label("Alertas técnicos locais • sem acesso a dados privados ou internos do jogo.", 10f, muted)
        monitorNote.setPadding(0, dp(6), 0, 0)
        monitorCard.addView(monitorNote)
        content.addView(monitorCard)

        val disclaimer = label("Os botões de multiplicador são apenas visuais e não alteram pontos nem dados do jogo.", 10f, muted)
        disclaimer.setPadding(dp(2), dp(14), dp(2), dp(8))
        content.addView(disclaimer)

        val closeButton = Button(this).apply {
            text = "FECHAR PAINEL"
            textSize = 11f
            isAllCaps = false
            setTextColor(background)
            background = rounded(accent, 13)
            setOnClickListener { hidePanel() }
        }
        content.addView(closeButton, LinearLayout.LayoutParams(-1, dp(46)))

        val scroll = ScrollView(this).apply {
            isFillViewport = true
            addView(content)
            background = rounded(background, 24)
        }
        val params = WindowManager.LayoutParams(
            dp(330), dp(570),
            WindowManager.LayoutParams.TYPE_APPLICATION_OVERLAY,
            WindowManager.LayoutParams.FLAG_NOT_FOCUSABLE or WindowManager.LayoutParams.FLAG_LAYOUT_IN_SCREEN,
            PixelFormat.TRANSLUCENT
        ).apply { gravity = Gravity.CENTER }
        panel = content
        try {
            windowManager.addView(scroll, params)
            panel = scroll as? LinearLayout
        } catch (_: Exception) {
            panel = null
            expanded = false
        }
    }

    private fun hidePanel() {
        panel?.let {
            try { windowManager.removeView(it) } catch (_: Exception) { }
        }
        panel = null
        expanded = false
    }

    override fun onDestroy() {
        hidePanel()
        bubble?.let { try { windowManager.removeView(it) } catch (_: Exception) { } }
        bubble = null
        super.onDestroy()
    }

    private fun createNotificationChannel() {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            val channel = NotificationChannel("spo_overlay", "Painel flutuante", NotificationManager.IMPORTANCE_LOW)
            getSystemService(NotificationManager::class.java).createNotificationChannel(channel)
        }
    }

    private fun buildNotification(): Notification =
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            Notification.Builder(this, "spo_overlay")
                .setContentTitle("NEXUS • Slayer Observer")
                .setContentText("Painel flutuante em execução")
                .setSmallIcon(android.R.drawable.ic_menu_view)
                .build()
        } else {
            @Suppress("DEPRECATION")
            Notification.Builder(this)
                .setContentTitle("NEXUS • Slayer Observer")
                .setContentText("Painel flutuante em execução")
                .setSmallIcon(android.R.drawable.ic_menu_view)
                .build()
        }

    override fun onBind(intent: Intent?): IBinder? = null
}
