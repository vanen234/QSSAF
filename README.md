# QSSAF
Developed a cross-platform mobile app to scan QR codes and analyse URLs for phishing risks. Implemented a modular risk-scoring engine using protocol checks, domain age, TLD reputation, and phishing signals, with explainable results, scan history logging, and real-device testing across 100+ QR codes.

The Quick Scan Security Assessment Framework (QSSAF) is a cross-platform mobile security application designed to scan QR codes and analyse the embedded URLs for potential phishing or malicious behaviour. The application was developed using a modular architecture in .NET MAUI, enabling a single C# codebase to operate across multiple mobile platforms. At its core, the system implements a structured risk-scoring engine that evaluates URLs using several security indicators, including protocol validation, domain age analysis, top-level domain reputation, URL length heuristics, and phishing signal detection.

The application integrates real-time camera-based QR scanning using the ZXing library, allowing users to scan codes directly from the device camera. To improve usability and resilience, a manual URL input option was also implemented as a fallback. The analysis process is handled through a service-oriented pipeline, where separate components manage URL normalisation, phishing detection, domain intelligence, and AI-driven explanation generation. This design ensures that each stage of the assessment is modular, maintainable, and easily extendable.

A key feature of the system is its explainable risk model, which converts technical findings into clear, user-readable explanations. Each scan is assigned a numerical score and categorised into Low, Moderate, Elevated, or High risk levels. The application also includes scan history logging with CSV export functionality, enabling auditability and post-incident review.

Testing was conducted using over 100 QR codes across both emulator and real Android devices to evaluate detection accuracy, performance, and interface responsiveness. During development, several platform and dependency challenges were resolved, including Android SDK configuration, camera integration, and cross-device compatibility. The final application was packaged as an installable APK for real-device deployment and demonstration.


Cross-Platform Deployment and Reproducibility Guide for the QSSAF
1. Overview
This appendix provides a cross-platform deployment guide for the Quick Scan and Security Assessment Framework (QSSAF). It documents installation procedures for both macOS and Windows environments, alongside a reproducibility checklist and a justification for the terminal-based deployment approach adopted during development and testing.
2. Cross-Platform Deployment Summary
The QSSAF was developed using .NET MAUI, enabling a single C# codebase to be compiled and deployed across multiple operating systems. Both macOS and Windows environments were used during development to validate platform independence and reproducibility.
2.1 macOS Deployment Summary
On macOS, the QSSAF was built and deployed using the .NET SDK and Android SDK installed via Homebrew. ADB was used to deploy the application directly to a physical Android device or emulator using terminal commands. This environment was primarily used for iterative development, emulator testing, and early-stage debugging.
2.2 Windows Deployment Summary
On Windows, the QSSAF was built using the .NET SDK and Android SDK installed via Android Studio. PowerShell was used to execute build and deployment commands, ensuring consistency with macOS workflows. This environment was used to validate cross-platform compatibility and real-device installation.
3. Reproducibility Checklist
- Correct .NET SDK version installed (9.0 or higher)
- Android SDK and platform-tools installed
- ANDROID_SDK_ROOT environment variable configured
- USB debugging enabled on Android device
- ADB device authorization confirmed
- Clean build performed (bin/ and obj/ removed)
- Dependencies restored using dotnet restore
- Application built using dotnet build -t:Run
- Camera and network permissions granted at runtime
- Application launch and scan functionality verified
4. Summary
This appendix demonstrates that QSSAF can be reliably deployed across macOS and Windows environments using standard tooling and repeatable procedures. The inclusion of a reproducibility checklist and explicit deployment rationale further strengthens the technical validity of the project and supports its evaluation as a robust, real-world security assessment framework.
Terminal Installation Commands for macOS

macOS (Android device connected via USB):

1. Verify device connection:
   adb devices

2. Build APK:
   dotnet publish -f net9.0-android -c Release

3. Install APK:
   adb install -r bin/Release/net9.0-android/publish/*.apk


Windows (PowerShell or CMD):

1. Verify device connection:
   adb devices

2. Build APK:
   dotnet publish -f net9.0-android -c Release

3. Install APK:
   adb install -r bin\Release\net9.0-android\publish\*.apk

 
Installation on Windows (Android Device)
This appendix describes the steps required to build and install the QSSAF application on a physical Android device using Windows and the Command Prompt or PowerShell.
Prerequisites
- Windows 10 or later
- .NET SDK 9.0 installed
- Android SDK Platform Tools (ADB)
- USB debugging enabled on the Android device
- USB drivers installed for the device manufacturer (e.g., Samsung USB Drivers)
Verify Device Connection
Open Command Prompt or PowerShell and run:

adb devices

The connected device should appear with the status 'device'. If the status is 'unauthorized', approve the USB debugging prompt on the phone.
Build the Android Application
Navigate to the QSSAF project directory:

cd path\to\QSSAFApp

Build the application for Android:

dotnet build -f net9.0-android
Install the Application on the Device
Once the build completes successfully, install the application using:

adb install -r bin\Debug\net9.0-android\com.example.qssaf.apk

The '-r' flag ensures the application is replaced if a previous version exists.
Run the Application
After installation, the application can be launched directly from the Android device. Alternatively, it can be started via the command line:

adb shell monkey -p com.example.qssaf -c android.intent.category.LAUNCHER 1
