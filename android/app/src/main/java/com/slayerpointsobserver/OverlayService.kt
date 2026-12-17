package com.slayerpointsobserver

import android.app.Notification
import android.app.NotificationChannel
import android.app.NotificationManager
import android.app.Service
import android.content.Intent
import android.net.Uri
import android.graphics.Color
import android.graphics.PixelFormat
import android.graphics.Typeface
import android.graphics.drawable.GradientDrawable
import android.os.Build
import android.os.IBinder
import android.os.Handler
import android.os.Looper
import android.text.InputType
import android.view.Gravity
import android.view.View
import android.view.WindowManager
import android.widget.Button
import android.widget.EditText
import android.widget.LinearLayout
import android.widget.ScrollView
import android.widget.TextView
import java.util.concurrent.Executors

class OverlayService : Service() {
    private lateinit var windowManager: WindowManager
    private var panel: View? = null
    private var bubble: Button? = null
    private var expanded = false
    private val updateExecutor = Executors.newSingleThreadExecutor()
    private val localStore by lazy(LazyThreadSafetyMode.NONE) { LocalStore(applicationContext) }
    private val mainHandler = Handler(Looper.getMainLooper())

    private val bg = Color.rgb(8, 12, 22)
    private val card = Color.rgb(17, 25, 40)
    private val card2 = Color.rgb(23, 34, 52)
    private val accent = Color.rgb(0, 225, 190)
    private val blue = Color.rgb(92, 155, 255)
    private val muted = Color.rgb(145, 160, 183)
    private val white = Color.rgb(239, 245, 255)
    private val warning = Color.rgb(255, 190, 90)

    override fun onCreate() {
        super.onCreate()
        createNotificationChannel()
        startForeground(1, buildNotification())
        windowManager = getSystemService(WINDOW_SERVICE) as WindowManager
        showBubble()
    }

    override fun onStartCommand(intent: Intent?, flags: Int, startId: Int): Int = START_NOT_STICKY
    private fun dp(v: Int) = (v * resources.displayMetrics.density).toInt()

    private fun shape(color: Int, radius: Int = 16, border: Int = 0) =
        GradientDrawable().apply {
            setColor(color)
            cornerRadius = dp(radius).toFloat()
            if (border != 0) setStroke(dp(1), border)
        }

    private fun text(value: String, size: Float, color: Int, bold: Boolean = false) =
        TextView(this).apply {
            text = value
            textSize = size
            setTextColor(color)
            if (bold) typeface = Typeface.create("sans-serif", Typeface.BOLD)
        }

    private fun section(title: String, subtitle: String? = null): LinearLayout =
        LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(0, dp(18), 0, dp(9))
            addView(text(title.uppercase(), 11f, accent, true).apply { letterSpacing = .12f })
            if (subtitle != null) addView(text(subtitle, 10f, muted).apply { setPadding(0, dp(3), 0, 0) })
        }

    private fun cardLayout(): LinearLayout = LinearLayout(this).apply {
        orientation = LinearLayout.VERTICAL
        setPadding(dp(14), dp(13), dp(14), dp(13))
        background = shape(card, 17)
    }

    private fun addGap(parent: LinearLayout, height: Int = 8) {
        parent.addView(View(this), LinearLayout.LayoutParams(1, dp(height)))
    }

    private fun showBubble() {
        val button = Button(this).apply {
            text = "N"
            textSize = 19f
            typeface = Typeface.DEFAULT_BOLD
            setTextColor(bg)
            background = shape(accent, 22)
            minWidth = dp(54); minHeight = dp(54)
            setOnClickListener { if (expanded) hidePanel() else showPanel() }
        }
        val params = WindowManager.LayoutParams(
            dp(56), dp(56), WindowManager.LayoutParams.TYPE_APPLICATION_OVERLAY,
            WindowManager.LayoutParams.FLAG_NOT_FOCUSABLE, PixelFormat.TRANSLUCENT
        ).apply { gravity = Gravity.TOP or Gravity.END; x = dp(18); y = dp(170) }
        bubble = button
        windowManager.addView(button, params)
    }

    private fun showPanel() {
        if (panel != null) return
        expanded = true
        val root = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL
            setPadding(dp(17), dp(17), dp(17), dp(16))
            background = shape(bg, 25, Color.rgb(43, 65, 91))
        }

        val header = LinearLayout(this).apply { orientation = LinearLayout.HORIZONTAL; gravity = Gravity.CENTER_VERTICAL }
        val logo = TextView(this).apply {
            text = "N"; textSize = 22f; typeface = Typeface.DEFAULT_BOLD
            setTextColor(bg); gravity = Gravity.CENTER; background = shape(accent, 14)
        }
        header.addView(logo, LinearLayout.LayoutParams(dp(45), dp(45)))
        val heading = LinearLayout(this).apply {
            orientation = LinearLayout.VERTICAL; setPadding(dp(11), 0, 0, 0)
            addView(text("NEXUS", 20f, white, true))
            addView(text("SLAYER OBSERVER  •  v1.0", 9f, muted, true))
        }
        header.addView(heading, LinearLayout.LayoutParams(0, -2, 1f))
        header.addView(text("✕", 18f, muted, true).apply {
            gravity = Gravity.CENTER; setPadding(dp(12), dp(8), dp(4), dp(8))
            setOnClickListener { hidePanel() }
        })
        root.addView(header)

        val hero = cardLayout().apply {
            orientation = LinearLayout.HORIZONTAL
            gravity = Gravity.CENTER_VERTICAL
            background = shape(card2, 16, Color.rgb(37, 65, 83))
            addView(text("●", 15f, accent, true))
            val info = LinearLayout(this@OverlayService).apply {
                orientation = LinearLayout.VERTICAL; setPadding(dp(9), 0, 0, 0)
                addView(text("PAINEL EM EXECUÇÃO", 11f, white, true))
                addView(text("Interface local • modo observador", 10f, muted))
            }
            addView(info, LinearLayout.LayoutParams(0, -2, 1f))
            addView(text("DEMO", 9f, accent, true))
        }
        root.addView(hero, LinearLayout.LayoutParams(-1, -2).apply { topMargin = dp(15) })

        root.addView(section("Registrar pontos", "Digite o total exibido no Idle Slayer. O registro fica salvo somente neste aparelho."))
        val pointsCard = cardLayout()
        val pointsInput = EditText(this).apply {
            hint = "Total atual de pontos"
            inputType = InputType.TYPE_CLASS_NUMBER
            setSingleLine(true)
            setTextColor(white)
            setHintTextColor(muted)
            background = shape(card2, 12, Color.rgb(45, 65, 88))
            setPadding(dp(12), dp(10), dp(12), dp(10))
        }
        val statsView = text("", 10f, muted)
        fun refreshStats() {
            val entries = localStore.load()
            val stats = StatsCalculator.compute(entries)
            statsView.text = if (stats == null) {
                "Registre pelo menos duas leituras. Leituras salvas: ${entries.size}."
            } else {
                "Ganho total: ${stats.gained} pontos\nTempo válido observado: %.2f h\nMédia: ${stats.perHour} pontos/h\nMaior ganho entre leituras: ${stats.best}\nReinicializações detectadas: ${stats.resets}".format(stats.hours)
            }
        }
        val recordButton = Button(this).apply {
            text = "REGISTRAR LEITURA"
            isAllCaps = false
            setTextColor(bg)
            background = shape(accent, 12)
            setOnClickListener {
                val points = pointsInput.text.toString().toLongOrNull()
                if (points == null) {
                    statsView.text = "Digite um total válido de pontos."
                    return@setOnClickListener
                }
                runCatching { localStore.add(Entry(System.currentTimeMillis(), points)) }
                    .onSuccess { pointsInput.text.clear(); refreshStats() }
                    .onFailure { statsView.text = "Não foi possível salvar esta leitura." }
            }
        }
        pointsCard.addView(pointsInput)
        pointsCard.addView(recordButton, LinearLayout.LayoutParams(-1, dp(42)).apply { topMargin = dp(8) })
        pointsCard.addView(statsView.apply { setPadding(0, dp(10), 0, 0) })
        refreshStats()
        root.addView(pointsCard)

        root.addView(section("Multiplicador de projeção", "Estimativa local: não altera pontos nem memória do jogo."))
        val multiplierCard = cardLayout()
        val multiplierInput = EditText(this).apply {
            hint = "Pontos base para projeção"
            inputType = InputType.TYPE_CLASS_NUMBER
            setSingleLine(true)
            setTextColor(white)
            setHintTextColor(muted)
            background = shape(card2, 12, Color.rgb(45, 65, 88))
            setPadding(dp(12), dp(10), dp(12), dp(10))
        }
        val multiplierResult = text("Escolha um multiplicador.", 10f, muted)
        multiplierCard.addView(multiplierInput)
        val multiplierRow = LinearLayout(this).apply { orientation = LinearLayout.HORIZONTAL }
        MultiplierCalculator.allowed.forEach { multiplier ->
            val control = Button(this).apply {
                text = "${multiplier}×"
                isAllCaps = false
                textSize = 10f
                setTextColor(white)
                background = shape(card2, 10)
                setOnClickListener {
                    localStore.multiplier = multiplier
                    val base = multiplierInput.text.toString().toLongOrNull()
                    multiplierResult.text = if (base == null) {
                        "Multiplicador ${multiplier}× salvo. Digite os pontos base."
                    } else {
                        MultiplierCalculator.project(base, multiplier).fold(
                            onSuccess = { "Projeção local: $it pontos (${multiplier}×). Não altera o jogo." },
                            onFailure = { "Valor inválido ou grande demais para calcular." }
                        )
                    }
                }
            }
            multiplierRow.addView(control, LinearLayout.LayoutParams(0, dp(42), 1f).apply {
                if (multiplierRow.childCount > 0) leftMargin = dp(6)
            })
        }
        multiplierCard.addView(multiplierRow, LinearLayout.LayoutParams(-1, -2).apply { topMargin = dp(8) })
        multiplierCard.addView(multiplierResult.apply { setPadding(0, dp(9), 0, 0) })
        root.addView(multiplierCard)

        root.addView(section("Monitoramento", "Estado do próprio aplicativo"))
        val monitor = cardLayout()
        listOf(
            Triple("Serviço flutuante", "Ativo nesta sessão", accent),
            Triple("Coleta de dados do jogo", "Entrada manual", muted),
            Triple("Conexão com servidores do jogo", "Não utilizada", muted)
        ).forEach { item ->
            val line = LinearLayout(this).apply { orientation = LinearLayout.HORIZONTAL; gravity = Gravity.CENTER_VERTICAL }
            line.addView(text("●", 11f, item.third, true))
            line.addView(text("  ${item.first}", 11f, white, true), LinearLayout.LayoutParams(0, -2, 1f))
            line.addView(text(item.second, 9f, item.third))
            monitor.addView(line)
            addGap(monitor, 10)
        }
        root.addView(monitor)

        root.addView(section("Jogo e compatibilidade", "Transparência sobre o que o aplicativo consegue verificar"))
        val compatibility = cardLayout()
        listOf(
            Triple("Jogo detectado", "Não conectado", muted),
            Triple("Compatibilidade da versão", "Não verificada", warning),
            Triple("Automação de jogo", "Desativada", muted),
            Triple("Atualização do NEXUS", "Verificação ao abrir o app", accent),
            Triple("Instalação de atualização", "Confirmada pelo usuário", blue)
        ).forEach { item ->
            val line = LinearLayout(this).apply { orientation = LinearLayout.HORIZONTAL; gravity = Gravity.CENTER_VERTICAL }
            line.addView(text("●", 11f, item.third, true))
            line.addView(text("  ${item.first}", 11f, white, true), LinearLayout.LayoutParams(0, -2, 1f))
            line.addView(text(item.second, 9f, item.third))
            compatibility.addView(line)
            addGap(compatibility, 10)
        }
        compatibility.addView(text("O NEXUS não se conecta ao jogo nem confirma versões instaladas. Os registros são informados pelo usuário e armazenados localmente.", 10f, muted))
        root.addView(compatibility)

        root.addView(section("Atualização do NEXUS", "Consulta manual da última versão estável no GitHub"))
        val updateCard = cardLayout()
        val updateStatus = text("Aguardando verificação. Esta função consulta somente atualizações do NEXUS.", 10f, muted)
        updateCard.addView(updateStatus)
        val updateButton = Button(this).apply {
            text = "VERIFICAR VERSÃO AGORA"
            textSize = 10f
            isAllCaps = false
            setTextColor(bg)
            background = shape(accent, 12)
        }
        updateButton.setOnClickListener {
            updateButton.isEnabled = false
            updateButton.text = "VERIFICANDO..."
            updateStatus.text = "Consultando a release estável oficial..."
            updateExecutor.execute {
                try {
                    val release = UpdateChecker.fetchLatest()
                    val installed = packageManager.getPackageInfo(packageName, 0).versionName ?: "0.1.0"
                    val newer = UpdateChecker.isNewer(release.tag, installed)
                    mainHandler.post {
                        updateStatus.text = if (newer) {
                            "Nova versão " + release.tag + " disponível. Instalado: " + installed + ". Abra a página oficial para conferir as notas."
                        } else {
                            "NEXUS instalado: " + installed + ". Última release estável: " + release.tag + ". Nenhuma versão mais recente identificada."
                        }
                        updateButton.text = if (newer) "ABRIR RELEASE OFICIAL" else "VERIFICAR NOVAMENTE"
                        updateButton.isEnabled = true
                        updateButton.setOnClickListener {
                            if (newer) {
                                try {
                                    startActivity(Intent(Intent.ACTION_VIEW, Uri.parse(release.pageUrl)).addFlags(Intent.FLAG_ACTIVITY_NEW_TASK))
                                } catch (_: Exception) {
                                    updateStatus.text = "Não foi possível abrir o navegador neste dispositivo."
                                }
                            } else {
                                updateStatus.text = "Toque em verificar para consultar novamente."
                            }
                        }
                    }
                } catch (error: Exception) {
                    mainHandler.post {
                        updateStatus.text = "Não foi possível verificar. Confira a internet e tente novamente."
                        updateButton.text = "TENTAR NOVAMENTE"
                        updateButton.isEnabled = true
                    }
                }
            }
        }
        updateCard.addView(updateButton, LinearLayout.LayoutParams(-1, dp(42)).apply { topMargin = dp(10) })
        updateCard.addView(text("A instalação não é automática. O Android e o usuário mantêm o controle da instalação.", 9f, muted).apply { setPadding(0, dp(7), 0, 0) })
        root.addView(updateCard)

        root.addView(section("Central de alertas"))
        val alerts = cardLayout()
        alerts.addView(text("Tudo certo por enquanto", 12f, white, true))
        alerts.addView(text("Avisos técnicos locais podem informar falhas do painel ou necessidade de reabrir o serviço. Não detecta ações de administradores nem monitoramento interno do jogo.", 10f, muted).apply { setPadding(0, dp(5), 0, 0) })
        root.addView(alerts)

        root.addView(section("Informações"))
        val about = cardLayout()
        about.addView(text("NEXUS • Slayer Points Observer", 11f, white, true))
        about.addView(text("Painel local de estatísticas e projeções. Registra leituras informadas pelo usuário; não altera pontos, memória, arquivos ou partidas.", 10f, muted).apply { setPadding(0, dp(5), 0, 0) })
        root.addView(about)

        val close = Button(this).apply {
            text = "FECHAR PAINEL"; textSize = 11f; isAllCaps = false
            setTextColor(bg); background = shape(accent, 14)
            setOnClickListener { hidePanel() }
        }
        root.addView(close, LinearLayout.LayoutParams(-1, dp(46)).apply { topMargin = dp(15) })

        val scroll = ScrollView(this).apply { isFillViewport = true; addView(root); background = shape(bg, 25) }
        val params = WindowManager.LayoutParams(
            dp(340), dp(590), WindowManager.LayoutParams.TYPE_APPLICATION_OVERLAY,
            WindowManager.LayoutParams.FLAG_LAYOUT_IN_SCREEN,
            PixelFormat.TRANSLUCENT
        ).apply { gravity = Gravity.CENTER }
        try {
            windowManager.addView(scroll, params)
            panel = scroll
        } catch (_: Exception) {
            panel = null; expanded = false
        }
    }

    private fun hidePanel() {
        panel?.let { try { windowManager.removeView(it) } catch (_: Exception) { } }
        panel = null; expanded = false
    }

    override fun onDestroy() {
        hidePanel()
        updateExecutor.shutdownNow()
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
            Notification.Builder(this, "spo_overlay").setContentTitle("NEXUS • Slayer Observer")
                .setContentText("Painel flutuante em execução").setSmallIcon(android.R.drawable.ic_menu_view).build()
        } else {
            @Suppress("DEPRECATION")
            Notification.Builder(this).setContentTitle("NEXUS • Slayer Observer")
                .setContentText("Painel flutuante em execução").setSmallIcon(android.R.drawable.ic_menu_view).build()
        }

    override fun onBind(intent: Intent?): IBinder? = null
}
