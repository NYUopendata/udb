# Commit Message Format

## Format



the commit format is as follows:
```text
<type>:(subject)</type>

<body>

<footer>
```

Each block is separated by an empty line:

## Tag Categories

feat : Feature changes

fix : Bug fixes

docs : Documentation only changes

style : Non-code changes such as whitespace, formatting, semicolons, etc.

refactor : Code refactoring without changing functionality

perf : Performance improvements

test : Adding or modifying tests

ci : Changes to automation, auxiliary tools, or related objects

## Content Explanation

- `<type>:(subject)</type>`
    - `<type>`: The type of change being made, Choose the appropriate tag category to aid future statistical analysis.

    - `<subject>`:
             A brief description of the change. Use the imperative mood, present tense. Start with a verb. For example, "Add feature" instead of "Added feature" or "Adds feature."

    - `<body>`
    
        > If the subject line alone doesn't fully explain the change, use the body to provide detailed context, explaining the why, what, and how.
        
        Consider including:
        - Reason/Background:
        
        > The context or situation leading to the change. For bug fixes, explain how the bug occurred.

        - Issue:
        
        > Describe the underlying problem and any multiple issues with corresponding solutions.

        - Solution:

        > Outline how the issue was resolved.
        Detailed Explanation:
        Provide in-depth implementation details.

    - `<footer>`
    
        > Include any additional links such as documentation, related files, or issue/bug IDs.

## Rules

- title must be in the format `<{type}>:({subject})<{type}>`
- Each commit should be self-contained and cover one logical change.
- Avoid committing changes unrelated to the primary purpose of the commit.
- Use the imperative mood, present tense, and start with a verb.
- Keep the subject line concise and descriptive, max. 75 characters.
- Use the footer to provide issue links, related files, or bug IDs.
- Ensure clarity in the body of the message for better context, max. 100 characters per line.


## Example

```text
<fix>:(Fix pagination options on advanced search page)</fix>

Change Reason:
During testing, it was discovered that when selecting [City] + [Degree], the pagination section only displayed arrows without the numbers (10, 50, 100). This issue appears when selecting either [Field/Major] or [Degree].

Issue:
The DropDownList has a style attribute 'width:10px', which results in insufficient width.

Solution:
Set the width to 'unset'—similar to ComplexQueryListForUniversityList—so that the content determines the width.

Detailed Implementation:
new {@style = "width:unset;" }
```
