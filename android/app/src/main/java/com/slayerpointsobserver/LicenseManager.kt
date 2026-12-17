package com.slayerpointsobserver

import android.content.Context
import org.json.JSONObject
import java.net.HttpURLConnection
import java.net.URL
import java.util.UUID

/**
 * Server-backed licensing. No license key or admin secret is embedded in the APK.
 * Set -PNEXUS_LICENSE_API_URL=https://your-worker.workers.dev when building.
 */
object LicenseManager {
    private const val PREFS = "nexus_license"
    private const val KEY_TOKEN = "activation_token"
    private const val KEY_DEVICE_ID = "device_id"

    private fun endpoint(path: String): URL {
        val base = BuildConfig.NEXUS_LICENSE_API_URL.trimEnd('/')
        require(base.startsWith("https://")) { "Servidor de licenças HTTPS não configurado." }
        return URL("$base$path")
    }

    private fun post(path: String, payload: JSONObject): JSONObject {
        val connection = endpoint(path).openConnection() as HttpURLConnection
        try {
            connection.requestMethod = "POST"
            connection.connectTimeout = 10000
            connection.readTimeout = 10000
            connection.doOutput = true
            connection.setRequestProperty("Content-Type", "application/json; charset=utf-8")
            connection.outputStream.use { it.write(payload.toString().toByteArray(Charsets.UTF_8)) }
            val status = connection.responseCode
            val stream = if (status in 200..299) connection.inputStream else connection.errorStream
            val body = stream?.bufferedReader()?.use { it.readText() }.orEmpty()
            val result = if (body.isBlank()) JSONObject() else JSONObject(body)
            if (status !in 200..299) throw IllegalStateException(
                when (result.optString("error")) {
                    "license_expired" -> "Esta licença expirou."
                    "device_limit_reached" -> "Limite de dispositivos atingido."
                    else -> "Chave inválida ou servidor indisponível (HTTP $status)."
                }
            )
            return result
        } finally {
            connection.disconnect()
        }
    }

    private fun deviceId(context: Context): String {
        val prefs = context.getSharedPreferences(PREFS, Context.MODE_PRIVATE)
        val existing = prefs.getString(KEY_DEVICE_ID, null)
        if (existing != null) return existing
        val created = UUID.randomUUID().toString()
        prefs.edit().putString(KEY_DEVICE_ID, created).apply()
        return created
    }

    fun hasActivationToken(context: Context): Boolean =
        !context.getSharedPreferences(PREFS, Context.MODE_PRIVATE).getString(KEY_TOKEN, null).isNullOrBlank()

    fun activate(context: Context, candidate: String): Boolean {
        val key = candidate.trim().uppercase()
        require(key.isNotBlank()) { "Digite a chave de ativação." }
        val response = post("/v1/activate", JSONObject()
            .put("key", key)
            .put("deviceId", deviceId(context)))
        val token = response.optString("token")
        check(response.optBoolean("ok") && token.isNotBlank()) { "Resposta inválida do servidor." }
        context.getSharedPreferences(PREFS, Context.MODE_PRIVATE)
            .edit().putString(KEY_TOKEN, token).apply()
        return true
    }

    fun validate(context: Context): Boolean {
        val token = context.getSharedPreferences(PREFS, Context.MODE_PRIVATE).getString(KEY_TOKEN, null)
            ?: return false
        return try {
            post("/v1/validate", JSONObject().put("token", token)).optBoolean("valid")
        } catch (_: Exception) {
            false
        }
    }

    fun clear(context: Context) {
        context.getSharedPreferences(PREFS, Context.MODE_PRIVATE).edit().remove(KEY_TOKEN).apply()
    }
}
