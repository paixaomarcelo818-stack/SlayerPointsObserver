package com.slayerpointsobserver

import org.json.JSONObject
import java.net.HttpURLConnection
import java.net.URL

data class ReleaseInfo(
    val tag: String,
    val pageUrl: String,
    val notes: String
)

object UpdateChecker {
    private const val RELEASE_API =
        "https://api.github.com/repos/paixaomarcelo818-stack/SlayerPointsObserver/releases/latest"

    fun fetchLatest(): ReleaseInfo {
        val connection = (URL(RELEASE_API).openConnection() as HttpURLConnection).apply {
            requestMethod = "GET"
            connectTimeout = 10000
            readTimeout = 10000
            setRequestProperty("Accept", "application/vnd.github+json")
            setRequestProperty("User-Agent", "SlayerPointsObserver-Android")
        }

        try {
            if (connection.responseCode !in 200..299) {
                throw IllegalStateException("GitHub respondeu com HTTP ${connection.responseCode}")
            }
            val body = connection.inputStream.bufferedReader().use { it.readText() }
            val release = JSONObject(body)
            if (release.optBoolean("draft") || release.optBoolean("prerelease")) {
                throw IllegalStateException("A última publicação disponível não é uma versão estável.")
            }
            return ReleaseInfo(
                tag = release.getString("tag_name"),
                pageUrl = release.getString("html_url"),
                notes = release.optString("body").take(1200)
            )
        } finally {
            connection.disconnect()
        }
    }

    fun isNewer(latestTag: String, installedVersion: String): Boolean {
        fun numbers(value: String): List<Int> =
            Regex("\\d+").findAll(value).mapNotNull { it.value.toIntOrNull() }.toList()

        val latest = numbers(latestTag)
        val installed = numbers(installedVersion)
        if (latest.isEmpty() || installed.isEmpty()) return latestTag.removePrefix("v") != installedVersion
        for (index in 0 until maxOf(latest.size, installed.size)) {
            val a = latest.getOrElse(index) { 0 }
            val b = installed.getOrElse(index) { 0 }
            if (a != b) return a > b
        }
        return false
    }
}
