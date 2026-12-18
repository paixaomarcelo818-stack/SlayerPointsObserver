package com.slayerpointsobserver

data class Entry(val timestampMs: Long, val points: Long)
data class Stats(
    val gained: Long,
    val hours: Double,
    val perHour: Long,
    val best: Long,
    val resets: Int
)

object StatsCalculator {
    fun compute(entries: List<Entry>): Stats? {
        val ordered = entries
            .filter { it.timestampMs >= 0 && it.points >= 0 }
            .sortedBy { it.timestampMs }
        if (ordered.size < 2) return null

        var gained = 0L
        var elapsedMs = 0L
        var best = 0L
        var resets = 0

        for ((a, b) in ordered.zipWithNext()) {
            val intervalMs = b.timestampMs - a.timestampMs
            if (intervalMs <= 0L) continue
            if (b.points < a.points) {
                resets++
                continue
            }

            val delta = b.points - a.points
            gained = saturatingAdd(gained, delta)
            elapsedMs = saturatingAdd(elapsedMs, intervalMs)
            if (delta > best) best = delta
        }

        val hours = elapsedMs / 3_600_000.0
        val rate = if (hours > 0.0) {
            (gained.toDouble() / hours).coerceAtMost(Long.MAX_VALUE.toDouble()).toLong()
        } else {
            0L
        }
        return Stats(gained, hours, rate, best, resets)
    }

    private fun saturatingAdd(a: Long, b: Long): Long =
        try {
            Math.addExact(a, b)
        } catch (_: ArithmeticException) {
            Long.MAX_VALUE
        }
}
