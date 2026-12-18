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


    fun clearHistory() { prefs.edit().remove(KEY_HISTORY).apply() }

    private companion object {
        const val KEY_HISTORY = "history"
        const val MAX_ENTRIES = 5000
    }
}
