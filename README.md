# Calculator Automation — WinAppDriver + MSTest + C#

Demo Link: https://drive.google.com/file/d/1rFgjug_iDmEUCFnnTVpiI2Q_YmX2nDkG/view?usp=sharing

Automated UI tests for the Windows Calculator application using **WinAppDriver**, **MSTest**, and **C#** in Visual Studio.

---

## Table of Contents

- [Overview](#overview)
- [Prerequisites](#prerequisites)
- [Project Structure](#project-structure)
- [Setup Instructions](#setup-instructions)
- [Running the Tests](#running-the-tests)
- [Test Cases](#test-cases)
- [Key Concepts](#key-concepts)
- [Element Locator Reference](#element-locator-reference)
- [Troubleshooting](#troubleshooting)

---

## Overview

This project demonstrates **Desktop UI Test Automation** using the WinAppDriver service, which acts as a WebDriver-compatible server for Windows applications. Each test launches the Windows Calculator, performs an arithmetic operation, validates the result, and closes the session.

```
MSTest C# (Test Code)
        ↓  WebDriver Protocol
  WinAppDriver (Port 4723)
        ↓  UI Automation
  Windows Calculator (UWP App)
```

---

## Prerequisites

| Requirement        | Version          | Notes                             |
| ------------------ | ---------------- | --------------------------------- |
| Windows OS         | 10 / 11          | Developer Mode must be ON         |
| Visual Studio      | 2019 / 2022      | .NET Desktop Development workload |
| WinAppDriver       | 1.2.1+           | Run as Administrator              |
| Appium.WebDriver   | 4.3.1            | Must be version 4.x               |
| .NET Framework     | 4.7.2 or .NET 6+ |                                   |
| Windows Calculator | Pre-installed    | UWP version                       |

### Enable Developer Mode

```
Settings → Update & Security → For Developers → Developer Mode → ON
```

---

## Project Structure

```
CalculatorAutomation/
│
├── CalculatorTests.cs       # All test cases and driver setup
├── CalculatorAutomation.csproj
└── README.md
```

---

## Setup Instructions

### Step 1 — Install WinAppDriver

1. Download from [WinAppDriver Releases](https://github.com/microsoft/WinAppDriver/releases)
2. Run the `.msi` installer
3. Default install path: `C:\Program Files (x86)\Windows Application Driver\`

### Step 2 — Create Visual Studio Project

1. Open Visual Studio → **Create a new project**
2. Select **MSTest Test Project (C#)**
3. Name it: `CalculatorAutomation`
4. Target: **.NET Framework 4.7.2** or **.NET 6.0**

### Step 3 — Install NuGet Packages

Open **Tools → NuGet Package Manager → Package Manager Console** and run:

```powershell
Install-Package Appium.WebDriver -Version 4.3.1
Install-Package MSTest.TestFramework
Install-Package MSTest.TestAdapter
Install-Package Microsoft.NET.Test.Sdk
```

> ⚠️ Use **Appium.WebDriver version 4.3.1** only.  
> Version 5.x removed `AddAdditionalCapability()` and is not compatible.

### Step 4 — Add the Test Code

Replace the contents of your test class with the code from `CalculatorTests.cs`.

---

## Running the Tests

### Step 1 — Start WinAppDriver (Required before every run)

```
C:\Program Files (x86)\Windows Application Driver\WinAppDriver.exe
```

> Must be launched as **Administrator**  
> You should see: `Listening for requests at: http://127.0.0.1:4723/`

### Step 2 — Build the Solution

```
Ctrl + Shift + B
```

### Step 3 — Run Tests via Test Explorer

```
Test → Test Explorer → Run All Tests
```

### Expected Output

```
✅ Test_Addition_5_Plus_3_Equals_8
✅ Test_Subtraction_10_Minus_4_Equals_6
✅ Test_Multiplication_7_Times_6_Equals_42
✅ Test_Division_20_DividedBy_4_Equals_5
✅ Test_Subtraction_3_Minus_9_Equals_Negative6
✅ Test_Division_By_Zero
```

---

## Test Cases

| #   | Test Name                                     | Operation | Expected Result |
| --- | --------------------------------------------- | --------- | --------------- |
| 1   | `Test_Addition_5_Plus_3_Equals_8`             | 5 + 3     | 8               |
| 2   | `Test_Subtraction_10_Minus_4_Equals_6`        | 10 − 4    | 6               |
| 3   | `Test_Multiplication_7_Times_6_Equals_42`     | 7 × 6     | 42              |
| 4   | `Test_Division_20_DividedBy_4_Equals_5`       | 20 ÷ 4    | 5               |
| 5   | `Test_Subtraction_3_Minus_9_Equals_Negative6` | 3 − 9     | −6              |
| 6   | `Test_Division_By_Zero`                       | 5 ÷ 0     | Error message   |

---

## Key Concepts

### Test Lifecycle (Per Test)

```
[TestInitialize]   →   launches Calculator (fresh session)
     ↓
[TestMethod]       →   clicks buttons, reads result, asserts
     ↓
[TestCleanup]      →   quits driver, closes Calculator
```

> Each test gets its own independent Calculator session.  
> This prevents one failing test from crashing all others.

### Why `[TestInitialize]` Instead of `[ClassInitialize]`

| `[ClassInitialize]`                 | `[TestInitialize]`          |
| ----------------------------------- | --------------------------- |
| One shared session for all tests    | Fresh session per test      |
| One crash kills all remaining tests | Tests are fully independent |
| Faster (one app launch)             | Safer and more reliable     |

### Result Extraction

The Calculator's result display returns text like:

```
"Display is 8"
```

The `GetResult()` helper strips the prefix:

```csharp
private string GetResult()
{
    string raw = _driver
        .FindElementByAccessibilityId("CalculatorResults")
        .Text;

    return raw.Replace("Display is", "").Trim(); // → "8"
}
```

---

## Element Locator Reference

| Button         | AccessibilityId             |
| -------------- | --------------------------- |
| 0              | `num0Button`                |
| 1–9            | `num1Button` → `num9Button` |
| + (Add)        | `plusButton`                |
| − (Subtract)   | `minusButton`               |
| × (Multiply)   | `multiplyButton`            |
| ÷ (Divide)     | `divideButton`              |
| = (Equals)     | `equalButton`               |
| C / CE (Clear) | `clearButton`               |
| Result display | `CalculatorResults`         |

> Always prefer `FindElementByAccessibilityId` over `FindElementByName`.  
> AccessibilityIds are stable — button names can change between Windows versions.

---

## Troubleshooting

| Problem                                 | Cause                            | Fix                                                                    |
| --------------------------------------- | -------------------------------- | ---------------------------------------------------------------------- |
| `Connection refused` on startup         | WinAppDriver not running         | Launch `WinAppDriver.exe` as Administrator                             |
| Only 1 test runs                        | Shared static driver crashes     | Use `[TestInitialize]` with instance-level driver                      |
| `AddAdditionalCapability` red underline | Appium.WebDriver v5.x installed  | Downgrade to version `4.3.1`                                           |
| `Cannot find element` error             | Wrong AccessibilityId            | Use Inspect.exe or WinAppDriver UI Recorder to verify IDs              |
| Calculator not launching                | Wrong App ID                     | App ID must be exactly `Microsoft.WindowsCalculator_8wekyb3d8bbwe!App` |
| Tests pass locally but fail on CI       | Developer Mode off on CI machine | Enable Developer Mode on the CI agent                                  |

---

## Tech Stack

- **WinAppDriver** — Windows UI Automation server by Microsoft
- **Appium.WebDriver 4.3.1** — WebDriver client for Appium
- **MSTest** — Microsoft's unit testing framework
- **C# / .NET** — Programming language and runtime
- **Visual Studio** — IDE and test runner

---
