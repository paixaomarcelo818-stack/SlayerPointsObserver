package com.slayerpointsobserver

import android.Manifest
import android.app.Activity
import android.content.Intent
import android.content.pm.PackageManager
import android.net.Uri
import android.os.Build
import android.os.Bundle
import android.os.Handler
import android.os.Looper
import android.provider.Settings
import android.widget.Button
import android.widget.EditText
import android.widget.LinearLayout
import android.widget.TextView
import java.util.concurrent.Executors

class MainActivity : Activity() {
    private val overlayRequestCode = 4102
    private val notificationRequestCode = 4103
    private val executor = Executors.newSingleThreadExecutor()
    private val mainHandler = Handler(Looper.getMainLooper())
    private lateinit var updateStatus: TextView
    private lateinit var permissionStatus: TextView
    private var latestReleaseUrl: String? = null
    private lateinit var openReleaseButton: Button
    private lateinit var licenseStatus: TextView
    private lateinit var startPanelButton: Button
    private lateinit var stopPanelButton: Button

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        val layout = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(dp(40), dp(48), dp(40), dp(32))
        }

        val title = TextView(this).apply {
            text = "NEXUS — Slayer Observer"
            textSize = 24f
        }
        val description = TextView(this).apply {
            text = "NEXUS Control Center: painel flutuante, permissões do Android e verificação de atualizações. Os multiplicadores são apenas demonstração e não alteram o Idle Slayer."
            textSize = 16f
            setPadding(0, 20, 0, 24)
        }

        val licenseTitle = TextView(this).apply {
            text = "NEXUS RELEASE — Ativação"
            textSize = 18f
            setPadding(0, 12, 0, 8)
        }
        licenseStatus = TextView(this).apply {
            textSize = 14f
            setPadding(0, 4, 0, 8)
        }
        val licenseInput = EditText(this).apply {
            hint = "Digite sua chave de ativação"
            setSingleLine(true)
            inputType = android.text.InputType.TYPE_CLASS_TEXT or android.text.InputType.TYPE_TEXT_FLAG_CAP_CHARACTERS
        }
        val activateButton = Button(this).apply {
            text = "Ativar NEXUS RELEASE"
            setOnClickListener {
                this@apply.isEnabled = false
                licenseStatus.text = "Validando chave no servidor..."
                val candidate = licenseInput.text.toString()
                executor.execute {
                    val result = runCatching { LicenseManager.activate(this@MainActivity, candidate) }
                    mainHandler.post {
                        this@apply.isEnabled = true
                        if (result.getOrDefault(false)) {
                            licenseInput.text.clear()
                            licenseStatus.text = "Licença ativada pelo servidor."
                            refreshLicenseStatus()
                        } else {
                            licenseStatus.text = result.exceptionOrNull()?.message ?: "Não foi possível ativar. Verifique a conexão."
                        }
                    }
                }
            }
        }

        val permissionTitle = TextView(this).apply {
            text = "Permissões restritas do Android"
            textSize = 18f
            setPadding(0, 18, 0, 8)
        }
        permissionStatus = TextView(this).apply {
            textSize = 14f
            setPadding(0, 4, 0, 12)
        }
        val overlayPermissionButton = Button(this).apply {
            text = "Configurar sobreposição de tela"
            setOnClickListener { openOverlaySettings() }
        }
        val notificationPermissionButton = Button(this).apply {
            text = "Ativar notificações"
            setOnClickListener { requestNotificationPermission() }
        }
        val appSettingsButton = Button(this).apply {
            text = "Abrir configurações do aplicativo"
            setOnClickListener {
                startActivity(Intent(Settings.ACTION_APPLICATION_DETAILS_SETTINGS, Uri.parse("package:$packageName")))
            }
        }

        startPanelButton = Button(this).apply {
            text = "Ativar painel flutuante"
            setOnClickListener {
                this@apply.isEnabled = false
                licenseStatus.text = "Conferindo licença com o servidor..."
                executor.execute {
                    val validation = runCatching { LicenseManager.validate(this@MainActivity) }
                    val valid = validation.getOrDefault(false)
                    mainHandler.post {
                        this@apply.isEnabled = true
                        if (valid) {
                            requestOverlayAndStart()
                        } else {
                            LicenseManager.clear(this@MainActivity)
                            refreshLicenseStatus()
                            licenseStatus.text = validation.exceptionOrNull()?.message
                                ?: "Licença inválida, expirada ou servidor indisponível."
                        }
                    }
                }
            }
        }
        stopPanelButton = Button(this).apply {
            text = "Fechar painel flutuante"
            setOnClickListener {
                stopService(Intent(this@MainActivity, OverlayService::class.java))
            }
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
        openReleaseButton = Button(this).apply {
            text = "Abrir atualização oficial"
            isEnabled = false
            setOnClickListener {
                latestReleaseUrl?.let { url ->
                    startActivity(Intent(Intent.ACTION_VIEW, Uri.parse(url)))
                }
            }
        }

        layout.addView(title)
        layout.addView(description)
        layout.addView(licenseTitle)
        layout.addView(licenseStatus)
        layout.addView(licenseInput)
        layout.addView(activateButton)
        layout.addView(permissionTitle)
        layout.addView(permissionStatus)
        layout.addView(overlayPermissionButton)
        layout.addView(notificationPermissionButton)
        layout.addView(appSettingsButton)
        layout.addView(startPanelButton)
        layout.addView(stopPanelButton)
        layout.addView(updateStatus)
        layout.addView(checkUpdatesButton)
        layout.addView(openReleaseButton)
        setContentView(layout)

        refreshLicenseStatus()
        verifySavedLicense()
        refreshPermissionStatus()
        checkForUpdates()
    }

    override fun onResume() {
        super.onResume()
        if (::permissionStatus.isInitialized) refreshPermissionStatus()
        if (::licenseStatus.isInitialized) refreshLicenseStatus()
    }

    private fun refreshLicenseStatus() {
        val hasToken = LicenseManager.hasActivationToken(this)
        licenseStatus.text = if (hasToken) {
            "Chave registrada. A validade será confirmada pelo servidor."
        } else {
            "NEXUS RELEASE não ativado. Informe uma chave emitida pelo servidor."
        }
        startPanelButton.isEnabled = hasToken
        stopPanelButton.isEnabled = true
    }

    private fun verifySavedLicense() {
        if (!LicenseManager.hasActivationToken(this)) return
        licenseStatus.text = "Revalidando licença no servidor..."
        executor.execute {
            val validation = runCatching { LicenseManager.validate(this) }
            val valid = validation.getOrDefault(false)
            mainHandler.post {
                if (!valid) LicenseManager.clear(this)
                refreshLicenseStatus()
                if (!valid) {
                    licenseStatus.text = validation.exceptionOrNull()?.message
                        ?: "Licença não validada. Ative novamente com uma chave válida."
                }
            }
        }
    }

    private fun refreshPermissionStatus() {
        val overlay = if (Build.VERSION.SDK_INT < Build.VERSION_CODES.M || Settings.canDrawOverlays(this)) {
            "Sobreposição de tela: permitida"
        } else {
            "Sobreposição de tela: não permitida"
        }
        val notifications = if (Build.VERSION.SDK_INT < 33 ||
            checkSelfPermission(Manifest.permission.POST_NOTIFICATIONS) == PackageManager.PERMISSION_GRANTED) {
            "Notificações: permitidas"
        } else {
            "Notificações: não permitidas"
        }
        permissionStatus.text = "$overlay\n$notifications\nAs permissões são concedidas pelo Android; o NEXUS não contorna as proteções do sistema."
    }

    private fun openOverlaySettings() {
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.M) {
            val intent = Intent(Settings.ACTION_MANAGE_OVERLAY_PERMISSION, Uri.parse("package:$packageName"))
            startActivityForResult(intent, overlayRequestCode)
        } else {
            refreshPermissionStatus()
        }
    }

    private fun requestNotificationPermission() {
        if (Build.VERSION.SDK_INT >= 33) {
            if (checkSelfPermission(Manifest.permission.POST_NOTIFICATIONS) != PackageManager.PERMISSION_GRANTED) {
                requestPermissions(arrayOf(Manifest.permission.POST_NOTIFICATIONS), notificationRequestCode)
            } else {
                refreshPermissionStatus()
            }
        } else {
            startActivity(Intent(Settings.ACTION_APP_NOTIFICATION_SETTINGS).putExtra(Settings.EXTRA_APP_PACKAGE, packageName))
        }
    }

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
            openOverlaySettings()
            return
        }
        startOverlayService()
    }

    @Deprecated("Deprecated by Android; retained for compatibility with the minimum SDK.")
    override fun onActivityResult(requestCode: Int, resultCode: Int, data: Intent?) {
        super.onActivityResult(requestCode, resultCode, data)
        if (requestCode == overlayRequestCode) {
            refreshPermissionStatus()
            if (Build.VERSION.SDK_INT < Build.VERSION_CODES.M || Settings.canDrawOverlays(this)) {
                startOverlayService()
            }
        }
    }

    override fun onRequestPermissionsResult(requestCode: Int, permissions: Array<out String>, grantResults: IntArray) {
        super.onRequestPermissionsResult(requestCode, permissions, grantResults)
        if (requestCode == notificationRequestCode) refreshPermissionStatus()
    }

    private fun startOverlayService() {
        val intent = Intent(this, OverlayService::class.java)
        if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.O) {
            startForegroundService(intent)
        } else {
            startService(intent)
        }
    }

    private fun dp(value: Int): Int =
        (value * resources.displayMetrics.density).toInt()

    override fun onDestroy() {
        executor.shutdownNow()
        super.onDestroy()
    }
}
