package com.slayerpointsobserver

import org.junit.Assert.*
import org.junit.Test

class StatsCalculatorTest {
    @Test fun calculatesGainAndRate() {
        val result = StatsCalculator.compute(listOf(Entry(0, 100), Entry(3_600_000, 1100)))!!
        assertEquals(1000L, result.gained)
        assertEquals(1000L, result.perHour)
        assertEquals(1000L, result.best)
    }

    @Test fun needsTwoEntries() {
        assertNull(StatsCalculator.compute(listOf(Entry(0, 100))))
    }

    @Test fun ignoresCounterResetAsNegativeGain() {
        val result = StatsCalculator.compute(listOf(Entry(0, 1000), Entry(3_600_000, 50), Entry(7_200_000, 150)))!!
        assertEquals(100L, result.gained)
    }
}

class MultiplierCalculatorTest {
    @Test fun projectsWithAllowedMultiplier() {
        assertEquals(500L, MultiplierCalculator.project(100, 5).getOrThrow())
    }

    @Test fun rejectsUnsupportedMultiplier() {
        assertTrue(MultiplierCalculator.project(100, 3).isFailure)
    }

    @Test fun rejectsOverflow() {
        assertTrue(MultiplierCalculator.project(Long.MAX_VALUE, 10).isFailure)
    }
}
