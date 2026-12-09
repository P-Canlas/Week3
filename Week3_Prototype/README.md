# Week3_Prototype — Name Queue

A C# Windows Forms prototype targeting `net11.0-windows`. The task is to add names to a queue and remove a selected name only after confirmation. Open `Week3.slnx` in Visual Studio or run `dotnet run --project Week3_Prototype\Week3_Prototype.csproj` on Windows.

## Audit of the instructor-provided app

The instructor starter, archived in `InstructorStarter\`, opens a blank 800 × 450 form. `InstructorStarter\Form1.vb` has no behavior, and `InstructorStarter\Form1.Designer.vb` only sets the default window size and title.

| # | Location | Heuristic | User impact | Suggested fix |
|---|---|---|---|---|
| 1 | `InstructorStarter\Form1.Designer.vb`, `InitializeComponent`: generic `Form1` caption; no task heading or instructions | Recognition rather than recall; match between system and real world | Users cannot tell the app's purpose or what to do next | Give the window a task-oriented title and show a heading plus concise instructions. |
| 2 | `InstructorStarter\Form1.Designer.vb`, `InitializeComponent`: no input, list, or action controls | Consistency and standards; recognition | There is no discoverable path to complete the expected task | Provide a labeled name field, visible queue, and clearly named add/remove actions. |
| 3 | `InstructorStarter\Form1.vb` and `InstructorStarter\Form1.Designer.vb`: no status, validation, or recovery behavior | Visibility of system status; error prevention and recovery | Users receive no success/error feedback and cannot recover from invalid input or an accidental deletion | Validate before changing the queue, display persistent status feedback, handle missing selection, and confirm destructive actions. |

## Wireframe and behavior

```text
+------------------------------------------------------------------+
| Name queue                                                       |
| Add a name, then select an entry to remove it.                    |
|                                                                  |
| Name (up to 60 characters)                                       |
| [ txtName: __________________________________ ] [ btnAdd          ]|
|                                                                  |
| Queue entries                                                    |
| +--------------------------------------------------------------+ |
| | lstQueue                                                     | |
| |                                                              | |
| +--------------------------------------------------------------+ |
| [ btnRemove: Remove selected ]   lblStatus: action/result text   |
+------------------------------------------------------------------+
```

- `txtName`: accepts a trimmed, non-empty name of at most 60 characters; Enter invokes Add.
- `btnAdd`: rejects blank, over-limit, or control-character input without changing the queue; otherwise appends the name, clears the field, and updates `lblStatus`.
- `lstQueue`: displays entries and allows a selection.
- `btnRemove`: without a selection, leaves the queue unchanged and explains what to do. With a selection, asks for Yes/No confirmation (No is the safe default). No preserves the entry; Yes removes it and updates `lblStatus`.
- `lblStatus`: announces ready, success, and validation/recovery states.
- Keyboard tab order: `txtName` (0) → `btnAdd` (1) → `lstQueue` (2) → `btnRemove` (3). Non-interactive labels are skipped. The form and list anchor to the right/bottom as appropriate when resized.

The controls and their `Name`, `Text`, `TabIndex`, and anchor properties are in `Form1.Designer.cs`, following the Windows Forms Designer partial-class pattern.

## Verification checklist

| Scenario | Expected result |
|---|---|
| Add `Avery` | One `Avery` entry; field clears; success status appears. |
| Add blank/whitespace | No item added; friendly validation status; focus returns to `txtName`. |
| Add more than 60 characters (paste) | No item added; length message appears. |
| Remove with no selection | No item removed; status asks user to select an entry. |
| Select an entry, choose No | Entry remains; cancellation status appears. |
| Select an entry, choose Yes | Only the selected entry is removed; success status appears. |
| Press Tab repeatedly | Focus follows `txtName` → `btnAdd` → `lstQueue` → `btnRemove`. |

The project builds with no warnings. Interactive Windows UI verification passed the checklist above, including both confirmation choices and actual Tab-key traversal.

## 60-second presentation

**Highest-priority audit issue: the instructor app is an empty, unlabelled form, so the main task is invisible and users have no way to act.** The prototype leads with a clear “Name queue” heading and one-sentence instruction, then groups the labeled entry field and Add action above a visible queue. The selected-item remove action is separated from adding and requires confirmation. Invalid input and no-selection states explain recovery through the persistent status label, while successful changes provide immediate feedback. Tab order follows the same top-to-bottom task flow.
