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
}

class MultiplierCalculatorTest {
    @Test fun acceptsMinimumAndMaximumMultipliers() {
        assertEquals(2L, MultiplierCalculator.project(1, 2).getOrThrow())
        assertEquals(200L, MultiplierCalculator.project(1, 200).getOrThrow())
    }

    @Test fun acceptsEveryIntegerInsideRange() {
        for (multiplier in 2..200) {
            assertTrue("Multiplicador $multiplier deveria ser aceito",
                MultiplierCalculator.project(1, multiplier).isSuccess)
        }
    }

    @Test fun rejectsValuesOutsideRange() {
        assertTrue(MultiplierCalculator.project(100, 1).isFailure)
        assertTrue(MultiplierCalculator.project(100, 201).isFailure)
        assertTrue(MultiplierCalculator.project(100, 0).isFailure)
        assertTrue(MultiplierCalculator.project(100, -2).isFailure)
    }

    @Test fun rejectsOverflowAtMaximumMultiplier() {
        assertTrue(MultiplierCalculator.project(Long.MAX_VALUE, 200).isFailure)
    }

    @Test fun rejectsNegativeBasePoints() {
        assertTrue(MultiplierCalculator.project(-1, 2).isFailure)
    }
}
