package com.slayerpointsobserver

import android.app.Activity
import android.content.Intent
import android.net.Uri
import android.os.Build
import android.os.Bundle
import android.os.Handler
import android.os.Looper
import android.provider.Settings
import android.widget.Button
import android.widget.LinearLayout
import android.widget.TextView
import java.util.concurrent.Executors

class MainActivity : Activity() {
    private val overlayRequestCode = 4102
    private val executor = Executors.newSingleThreadExecutor()
    private val mainHandler = Handler(Looper.getMainLooper())
    private lateinit var updateStatus: TextView
    private var latestReleaseUrl: String? = null

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        val layout = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(40, 48, 40, 32)
        }

        val title = TextView(this).apply {
            text = "NEXUS — Slayer Observer"
            textSize = 24f
        }
        val description = TextView(this).apply {
            text = "NEXUS Control Center: painel flutuante, monitoramento técnico e verificação de atualizações. Os multiplicadores são apenas demonstração e não alteram o Idle Slayer."
            textSize = 16f
            setPadding(0, 20, 0, 24)
        }
        val startButton = Button(this).apply {
            text = "Ativar painel flutuante"
            setOnClickListener { requestOverlayAndStart() }
        }
        val stopButton = Button(this).apply {
            text = "Fechar painel flutuante"
            setOnClickListener { stopService(Intent(this@MainActivity, OverlayService::class.java)) }
        }
        updateStatus = TextView(this).apply {
            text = "Atualizações: ainda não verificadas."
            textSize = 14f
            setPadding(0, 24, 0, 8)
        }
        val checkUpdatesButton = Button(this).apply {
            text = "Verificar atualizações"
            setOnClickListener { checkForUpdates() }
        }
        val openReleaseButton = Button(this).apply {
            text = "Abrir atualização oficial"
            isEnabled = false
            setOnClickListener {
                latestReleaseUrl?.let { url ->
                    startActivity(Intent(Intent.ACTION_VIEW, Uri.parse(url)))
                }
            }
        }
        this.openReleaseButton = openReleaseButton

        layout.addView(title)
        layout.addView(description)
        layout.addView(startButton)
        layout.addView(stopButton)
        layout.addView(updateStatus)
        layout.addView(checkUpdatesButton)
        layout.addView(openReleaseButton)
        setContentView(layout)

        checkForUpdates()
    }

    private lateinit var openReleaseButton: Button

    private fun checkForUpdates() {
        updateStatus.text = "Verificando a versão estável no GitHub oficial..."
        openReleaseButton.isEnabled = false
        executor.execute {
            try {
                val release = UpdateChecker.fetchLatest()
                val installed = packageManager.getPackageInfo(packageName, 0).versionName ?: "0.1.0"
                val newer = UpdateChecker.isNewer(release.tag, installed)
                mainHandler.post {
                    latestReleaseUrl = release.pageUrl
                    updateStatus.text = if (newer) {
                        "Nova versão disponível: ${release.tag}\nInstalada: $installed\n\n${release.notes.ifBlank { "Consulte as notas no GitHub." }}"
                    } else {
                        "Seu app está na versão $installed. Última versão estável publicada: ${release.tag}.\nNão foi identificada uma atualização mais recente."
                    }
                    openReleaseButton.isEnabled = newer
                }
            } catch (error: Exception) {
                mainHandler.post {
                    updateStatus.text = "Não foi possível verificar atualizações. Confira a internet e tente novamente.\nMotivo: ${error.message ?: "erro de conexão"}"
                }
            }
        }
    }

    private fun requestOverlayAndStart() {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.M && !Settings.canDrawOverlays(this)) {
            val intent = Intent(
                Settings.ACTION_MANAGE_OVERLAY_PERMISSION,
                Uri.parse("package:$packageName")
            )
            startActivityForResult(intent, overlayRequestCode)
            return
        }
        startOverlayService()
    }

    @Deprecated("Deprecated by Android; retained for compatibility with the minimum SDK.")
    override fun onActivityResult(requestCode: Int, resultCode: Int, data: Intent?) {
        super.onActivityResult(requestCode, resultCode, data)
        if (requestCode == overlayRequestCode && Settings.canDrawOverlays(this)) {
            startOverlayService()
        }
    }

    private fun startOverlayService() {
        val intent = Intent(this, OverlayService::class.java)
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            startForegroundService(intent)
        } else {
            startService(intent)
        }
    }

    override fun onDestroy() {
        executor.shutdownNow()
        super.onDestroy()
    }
}
