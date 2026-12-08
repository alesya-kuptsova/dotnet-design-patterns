# Changelog

## 1.0.0 (unreleased)

### Recovered functionality

- Recovered six applications from university exercises dating to 2017–2020. They cover figures, numerical sequences, lectures, two separate curve editors, and commands with undo.
- Retained the original recurrence formulas and the observed pointwise subtraction in the exercise formerly labelled “Sum.”

### Fixes

- Corrected figure and fragment removal, counts, and cyclic traversal. Made the report file path portable.
- Added bounded sequence traversal and exact integer arithmetic. Isolated professor subscriptions and added explicit removal.
- Kept curve sampling inside the parameter interval and used one arc-length approximation for forward and inverse measurements.
- Made WinForms repaint from scene state and release temporary drawing resources. Enabled SVG export from both editors and restored undo of the first command.
- Preserved existing fragments when generating fresh curves and improved control access when windows are smaller than their contents.

### Architecture

- Migrated the applications to SDK-style .NET 10 projects, with separate full and cross-platform solutions.
- Extracted reusable geometry and portable command state. Preserved the editors' separate rendering approaches and removed global ownership of command history. Named the command-based application and its core library `CurveCommandEditor` and `CurveCommandEditor.Core`.

### Tests and documentation

- Added xUnit regression tests for composition, sequences, subscriptions, curve evaluation and SVG export, and command history.
- Added platform-specific build instructions, pattern and mathematics notes, reproducible output examples, and Ubuntu and Windows CI jobs.
