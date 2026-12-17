package com.slayerpointsobserver

import android.content.Context

/**
 * Local demonstration gate only.
 *
 * A key embedded in an APK can be extracted and is NOT a secure commercial
 * licensing mechanism. Production licensing must validate opaque licenses
 * on a trusted server and must not ship signing secrets in the app.
 */
object LicenseManager {
    private const val PREFS = "nexus_license"
    private const val KEY_ACTIVATED = "activated"
    private const val DEMO_KEY = "NEXUS-RELEASE-2026"

    fun isActivated(context: Context): Boolean =
        context.getSharedPreferences(PREFS, Context.MODE_PRIVATE)
            .getBoolean(KEY_ACTIVATED, false)

    fun activate(context: Context, candidate: String): Boolean {
        if (!candidate.trim().equals(DEMO_KEY, ignoreCase = true)) return false
        context.getSharedPreferences(PREFS, Context.MODE_PRIVATE)
            .edit()
            .putBoolean(KEY_ACTIVATED, true)
            .apply()
        return true
    }
}
