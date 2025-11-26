# Project Overview

This test automation project presents a small robust, efficient, and visible interaction with a sample form. 

This solution was developed by me using C# and the fast Selenium WebDriver framework to successfully fill three different input fields: Full Name, Date of Birth, Gender, with dummy inputs!

# Caveats and my approach towards them 

**Robust Element Locators:** Initial challenges with complex element structure were overcome by standardizing the test to use stable Attribute-Based Locators (e.g., //input[@type='date']), ensuring resilience against future UI changes.

**Efficient Execution Flow:** The multiple individual test steps (Name, Date, Gender) were combined into a single, unified method (Test_01_VerifyThreeFieldsAreFilled). This drastically improves efficiency by minimizing browser launch 3 times and shutdown cycles.

**Enhanced Visibility:** Strategic pauses (Thread.Sleep(2000)) were implemented after each key action, alongside JavaScript scrolling, to ensure the entire workflow—from field input to the final Submit button click—is clearly visible for demonstration purposes.

# Execution Summary

The test successfully launches Chrome, navigates to the form,  fills the three fields by sequence, and safely closes the browser, confirming: Test summary: total: 1, failed: 0, succeeded: 1.

---

# run on your machine! 

### This test is made for immediate execution using standard .NET testing tools.

Clone the repo.

Navigate to the root directory of this project in your terminal.

Execute: Run the following command:

```sh
dotnet test
```

**Demonstration:** A Chrome browser instance will automatically launch, perform the three required inputs (Name, Date, Gender), and close. The strategic pauses are included for visual clarity.

**Verification:** The console output confirms success: Test summary: total: 1, failed: 0, succeeded: 1.