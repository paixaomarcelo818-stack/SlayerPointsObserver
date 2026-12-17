package com.slayerpointsobserver

data class Entry(val timestampMs: Long, val points: Long)
data class Stats(val gained: Long, val hours: Double, val perHour: Long, val best: Long)

object StatsCalculator {
    fun compute(entries: List<Entry>): Stats? {
        val ordered = entries.filter { it.timestampMs >= 0 && it.points >= 0 }.sortedBy { it.timestampMs }
        if (ordered.size < 2) return null
        val deltas = ordered.zipWithNext { a, b ->
            if (b.points >= a.points) b.points - a.points else 0L
        }
        val gained = deltas.fold(0L) { total, delta ->
            try { Math.addExact(total, delta) } catch (_: ArithmeticException) { Long.MAX_VALUE }
        }
        val elapsedMs = ordered.last().timestampMs - ordered.first().timestampMs
        val hours = elapsedMs / 3_600_000.0
        val rate = if (hours > 0.0) (gained.toDouble() / hours).coerceAtMost(Long.MAX_VALUE.toDouble()).toLong() else 0L
        return Stats(gained, hours, rate, deltas.maxOrNull() ?: 0L)
    }
}
