# StudyDay Tracker

StudyDay Tracker is a simple Windows Forms desktop application created for an Object-Oriented Programming assignment.

The application allows a student to record daily study activity, including the subject studied, study duration, date, and mood after studying.

## Technologies Used

- C#
- Windows Forms / WinForms
- .NET Framework 4.7.2
- Visual Studio Community
- Object-Oriented Programming
- File handling with text files

## Main Features

- Enter student name
- Select subject from a ComboBox
- Choose study duration using NumericUpDown
- Select date using DateTimePicker
- Select mood using RadioButtons
- Add study records to a ListBox
- Remove selected records
- Clear saved records
- Export a study report to a text file
- Automatically load previous saved records when the app starts
- Automatically update the saved records file after adding or deleting records

## GUI Controls Used

The application uses several Windows Forms Toolbox controls:

- Label
- TextBox
- ComboBox
- NumericUpDown
- DateTimePicker
- GroupBox
- RadioButton
- Button
- ListBox
- MenuStrip
- StatusStrip
- SaveFileDialog
- ToolTip

## OOP Explanation

The project includes a class named `StudyRecord`.

This class represents one study entry and stores:

- Student name
- Subject
- Study minutes
- Mood
- Study date

The form creates `StudyRecord` objects when the user adds a new entry.

## Persistent Storage

The application saves study records in a local text file:

