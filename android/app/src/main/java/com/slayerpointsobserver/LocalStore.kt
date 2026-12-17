package com.slayerpointsobserver

import android.content.Context

class LocalStore(context: Context) {
    private val prefs = context.getSharedPreferences("nexus_stats", Context.MODE_PRIVATE)

    @Synchronized
    fun add(entry: Entry) {
        require(entry.timestampMs >= 0 && entry.points >= 0)
        val updated = (load() + entry).takeLast(MAX_ENTRIES)
        val encoded = updated.joinToString(";") { "${it.timestampMs},${it.points}" }
        prefs.edit().putString(KEY_HISTORY, encoded).apply()
    }

    @Synchronized
    fun load(): List<Entry> = prefs.getString(KEY_HISTORY, "").orEmpty()
        .split(";")
        .mapNotNull { row ->
            val parts = row.split(",", limit = 2)
            val timestamp = parts.getOrNull(0)?.toLongOrNull()
            val points = parts.getOrNull(1)?.toLongOrNull()
            if (timestamp != null && points != null && timestamp >= 0 && points >= 0) {
                Entry(timestamp, points)
            } else null
        }

    var multiplier: Int
        get() = prefs.getInt(KEY_MULTIPLIER, 1).takeIf { it in MultiplierCalculator.allowed } ?: 1
        set(value) {
            require(value in MultiplierCalculator.allowed)
            prefs.edit().putInt(KEY_MULTIPLIER, value).apply()
        }

    fun clearHistory() { prefs.edit().remove(KEY_HISTORY).apply() }

    private companion object {
        const val KEY_HISTORY = "history"
        const val KEY_MULTIPLIER = "multiplier"
        const val MAX_ENTRIES = 5000
    }
}
