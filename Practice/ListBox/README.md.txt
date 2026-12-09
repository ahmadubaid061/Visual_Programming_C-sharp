# Course Selection System (Windows Forms)

## Project Overview
This is a simple Windows Forms practice project developed in C#. The application allows users to manage course selections by moving courses between two ListBoxes.

The user can select individual courses, add all available courses, remove selected courses, or remove all selected courses. Finally, the selected courses can be displayed in a DataGridView.

## Features

- **Add Selected:** Moves the selected course from the Available Courses ListBox to the Selected Courses ListBox.
- **Delete Selected:** Moves the selected course back to the Available Courses ListBox.
- **Add All:** Moves all available courses to the Selected Courses ListBox.
- **Delete All:** Moves all selected courses back to the Available Courses ListBox.
- **Finalize Selection:** Displays the selected courses in a DataGridView after confirmation.

## How It Works

### 1. DataTable Creation
I created two DataTables:

- `dtCOurses`: Stores all available courses.
- `SelectedCOurses`: Stores the courses selected by the user.

Both DataTables have three columns:
- CourseID
- CourseName
- CourseDuration

### 2. Adding Course Data
I created a method called `filldtCourses()` to add sample course records to the available courses DataTable using `Rows.Add()`.

### 3. Binding Data to ListBoxes
I used the `DataSource` property to connect both DataTables to their respective ListBoxes.

I also used `DisplayMember` to display only the CourseName in each ListBox.

### 4. Moving Courses Between ListBoxes
I used `ImportRow()` to copy an existing row from one DataTable to another.

After importing the row, I used `Delete()` to remove it from the original DataTable.

For individual selections, I used `SelectedIndex` to identify the selected course.

### 5. Adding and Removing All Courses
For the Add All and Delete All buttons, I used a `for` loop to iterate through all DataTable rows.

I started the loop from the last row and moved backwards to avoid problems with row indexes when deleting records.

### 6. Finalizing Course Selection
When the user clicks the Finalize button, a confirmation MessageBox appears.

If the user clicks Yes:
- The Selected Courses DataTable is assigned as the DataSource of the DataGridView.
- The DataGridView is disabled.
- Row headers are hidden.
- The CourseID column is hidden.

## Concepts Practised

- Windows Forms (C#)
- DataTable and DataRow
- DataSource and DisplayMember
- ListBox controls
- DataGridView
- Rows.Add()
- ImportRow()
- Delete()
- SelectedIndex
- For loops
- If conditions
- MessageBox and DialogResult
- Event handling

## Purpose of the Practice

The main purpose of this task was to understand how to work with DataTables, bind data to ListBox controls, move records between two DataTables, and display the final selection using a DataGridView.