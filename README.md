# MaxTemp

MaxTemp is a WPF application for analyzing temperature measurement data stored in CSV files.

The application reads temperature records, ignores invalid entries, and determines the highest recorded temperature together with the location and timestamp of the measurement.

---

# Contents

1. [Requirements](#requirements)
2. [Installation](#installation)
3. [Usage](#usage)
4. [CSV File Format](#csv-file-format)
5. [Project Structure](#project-structure)
6. [Error Handling](#error-handling)
7. [Features](#features)
8. [Troubleshooting](#troubleshooting)
9. [Author](#author)

---


# Requirements

Before running this project, make sure the following requirements are met:

- Windows operating system
- .NET Framework 4.8
- Visual Studio 2022 or another compatible .NET IDE

---

# Installation

1. Clone or download the repository.
2. Open the solution in Visual Studio.
3. Ensure that .NET Framework 4.8 is installed.
4. Build the solution.
5. Start the application.

---

# Usage

1. Launch the application.
2. Click the **"Select CSV File"** button.
3. Choose a valid temperature data file.
4. The application will analyze the file and display:
    - Highest recorded temperature
    - Measurement location
    - Measurement timestamp
    - Number of ignored lines

---


# CSV File Format

The CSV file must contain one temperature record per line using the following format:

```csv
Location,Timestamp,Temperature
```

Example:

```csv
Stuttgart,2025-09-01 14:30:00,31.5
Karlsruhe,2025-09-01 15:10:00,33.2
Ulm,2025-09-01 16:00:00,29.8
```

## Column Description

| Column | Description |
|----------|-------------|
| Location | Name of the measurement location |
| Timestamp | Date and time in the format `yyyy-MM-dd HH:mm:ss` |
| Temperature | Temperature value in degrees Celsius |

Example:

```csv
Stuttgart,2025-07-20 12:00:00,35.6
```

Interpretation:

- Location: Stuttgart
- Timestamp: 20 July 2025, 12:00:00
- Temperature: 35.6 °C

---

# Project Structure

```text
MaxTemp
│
├── Models
│   ├── TempDataPoint.cs
│   └── ReadResult.cs
│
├── Services
│   ├── TemperatureCsvReader.cs
│   └── TemperatureAnalyzer.cs
│
├── MainWindow.xaml
└── MainWindow.xaml.cs
```

---

# Error Handling

The application automatically ignores:

- Empty lines
- Invalid date formats
- Invalid temperature values
- Incomplete records
- Corrupted CSV entries

The total number of ignored lines is displayed after the analysis has completed.

---

# Features

- CSV file selection
- Temperature data import
- Maximum temperature calculation
- Location and timestamp display
- Invalid data detection
- Ignored line counter
- Simple and user-friendly interface

---

# Troubleshooting

### No data is displayed

Verify that:

- The selected file is a valid CSV file.
- Every line follows the required format.
- Date values use the format `yyyy-MM-dd HH:mm:ss`.
- Temperature values are numeric.

### All lines are ignored

This usually indicates that the file format does not match the expected CSV structure.

Correct format:

```csv
Location,Timestamp,Temperature
```

Example:

```csv
Munich,2025-08-15 13:45:00,28.4
```

---

# Author

Developed as part of a software development project at the IT School Stuttgart (ITS Stuttgart).

Contributors:
- @joel-its
- @maja777cos
- @minkuan-itschule