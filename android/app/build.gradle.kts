plugins {
    id("com.android.application")
    id("org.jetbrains.kotlin.android")
}

val nexusLicenseApiUrl = providers.gradleProperty("NEXUS_LICENSE_API_URL").orElse("").get()

android {
    namespace = "com.slayerpointsobserver"
    compileSdk = 35

    defaultConfig {
        applicationId = "com.slayerpointsobserver"
        minSdk = 26
        targetSdk = 34
        versionCode = 1
        versionName = "0.1.0"
        buildConfigField("String", "NEXUS_LICENSE_API_URL", "\"$nexusLicenseApiUrl\"")
    }

    buildFeatures {
        buildConfig = true
    }

    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_17
        targetCompatibility = JavaVersion.VERSION_17
    }

    kotlinOptions {
        jvmTarget = "17"
    }
}

dependencies {
    testImplementation("junit:junit:4.13.2")
}
