package com.slayerpointsobserver

object MultiplierCalculator {
    val allowed = listOf(1, 2, 5, 10)

    fun project(basePoints: Long, multiplier: Int): Result<Long> {
        if (basePoints < 0) return Result.failure(IllegalArgumentException("Pontos negativos"))
        if (multiplier !in allowed) return Result.failure(IllegalArgumentException("Multiplicador inválido"))
        return runCatching { Math.multiplyExact(basePoints, multiplier.toLong()) }
    }
}
