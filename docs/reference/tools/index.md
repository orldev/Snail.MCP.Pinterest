# Tools

7 tools in 3 families.
The names, descriptions and schemas are generated from the server itself, so they are exactly what the model receives in `tools/list`.

| Tool | Family | What it does |
| --- | --- | --- |
| [`pinterest_diagnose`](diagnostics.md#pinterest_diagnose) | Diagnostics | Say what state this server is in: its version, which Pinterest it asks (the account or the sandbox), the day's request quota, and the account the token belon… |
| [`pinterest_list_boards`](boards.md#pinterest_list_boards) | Boards | List a page of the account's boards: id, name, description, privacy (PUBLIC, PROTECTED or SECRET), pins, followers, collaborators (more than 0 is a group boa… |
| [`pinterest_get_board`](boards.md#pinterest_get_board) | Boards | Read one board of the account by its id, with the same fields pinterest_list_boards gives. |
| [`pinterest_list_sections`](boards.md#pinterest_list_sections) | Boards | List a page of the sections of one board: id and name. |
| [`pinterest_list_pins`](pins.md#pinterest_list_pins) | Pins | List a page of pins: of one section when boardId and sectionId are given, of one board when only boardId is, of the whole account when neither is. |
| [`pinterest_get_pin`](pins.md#pinterest_get_pin) | Pins | Read one pin by its id, with the same fields pinterest_list_pins gives. |
| [`pinterest_view_pin`](pins.md#pinterest_view_pin) | Pins | Show one pin by its id: the fields pinterest_get_pin gives and its picture 600 pixels wide (the cover of a video, the first of several), to look at its style… |
