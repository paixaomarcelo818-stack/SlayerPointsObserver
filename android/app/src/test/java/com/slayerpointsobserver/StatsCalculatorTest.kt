package com.slayerpointsobserver

import org.junit.Assert.*
import org.junit.Test

class StatsCalculatorTest {
    @Test fun calculatesGainAndRate() {
        val result = StatsCalculator.compute(listOf(Entry(0, 100), Entry(3_600_000, 1100)))!!
        assertEquals(1000L, result.gained)
        assertEquals(1000L, result.perHour)
        assertEquals(1000L, result.best)
        assertEquals(0, result.resets)
    }

    @Test fun needsTwoEntries() {
        assertNull(StatsCalculator.compute(listOf(Entry(0, 100))))
    }

    @Test fun detectsCounterResetAndExcludesResetIntervalFromRate() {
        val result = StatsCalculator.compute(
            listOf(Entry(0, 1000), Entry(3_600_000, 50), Entry(7_200_000, 150))
        )!!
        assertEquals(100L, result.gained)
        assertEquals(1.0, result.hours, 0.0001)
        assertEquals(100L, result.perHour)
        assertEquals(1, result.resets)
    }

    @Test fun doesNotCountResetWhenCounterOnlyIncreases() {
        val result = StatsCalculator.compute(
            listOf(Entry(0, 10), Entry(3_600_000, 20), Entry(7_200_000, 30))
        )!!
        assertEquals(20L, result.gained)
        assertEquals(0, result.resets)
    }

    @Test fun saturatesGainInsteadOfOverflowing() {
        val result = StatsCalculator.compute(
            listOf(Entry(0, 0), Entry(1, Long.MAX_VALUE), Entry(2, Long.MAX_VALUE))
        )!!
        assertEquals(Long.MAX_VALUE, result.gained)
    }

    @Test fun sortsReadingsByTimestampBeforeCalculating() {
        val result = StatsCalculator.compute(
            listOf(Entry(3_600_000, 1100), Entry(0, 100))
        )!!
        assertEquals(1000L, result.gained)
        assertEquals(1000L, result.perHour)
    }

    @Test fun ignoresInvalidReadingsAndDuplicateTimestamps() {
        val result = StatsCalculator.compute(
            listOf(
                Entry(0, 100),
                Entry(0, 500),
                Entry(-1, 900),
                Entry(3_600_000, -10),
                Entry(3_600_000, 500),
                Entry(7_200_000, 600)
            )
        )!!
        assertEquals(100L, result.gained)
        assertEquals(1.0, result.hours, 0.0001)
    }
}
