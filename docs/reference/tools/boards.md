# Boards

## <code>pinterest_<wbr>list_<wbr>boards</code>

List a page of the account's boards: id, name, description, privacy (PUBLIC, PROTECTED or SECRET), pins, followers, collaborators (more than 0 is a group board, where other people's pins live too) and cover. Spends one request of the quota per page. Changes nothing.

*read-only · repeat-safe · may reach outside services.*

| Parameter | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `bookmark` | `string?` | — | `null` | The next value of the page before, to read the page after it; leave it out for the first page. |
| `pageSize` | `integer` | — | `25` | How many items the page holds, 1 to 250; 25 when not given. A bigger page spends the quota on fewer requests. |

<details><summary>JSON Schema</summary>

```json
{
  "type": "object",
  "properties": {
    "bookmark": {
      "description": "The next value of the page before, to read the page after it; leave it out for the first page.",
      "type": [
        "string",
        "null"
      ],
      "default": null
    },
    "pageSize": {
      "description": "How many items the page holds, 1 to 250; 25 when not given. A bigger page spends the quota on fewer requests.",
      "type": "integer",
      "default": 25
    }
  }
}
```

</details>

## <code>pinterest_<wbr>get_<wbr>board</code>

Read one board of the account by its id, with the same fields pinterest_list_boards gives. Spends one request of the quota. Changes nothing.

*read-only · repeat-safe · may reach outside services.*

| Parameter | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `boardId` | `string` | yes | — | The id of a board, as pinterest_list_boards gives it: digits only. |

<details><summary>JSON Schema</summary>

```json
{
  "type": "object",
  "properties": {
    "boardId": {
      "description": "The id of a board, as pinterest_list_boards gives it: digits only.",
      "type": "string"
    }
  },
  "required": [
    "boardId"
  ]
}
```

</details>

## <code>pinterest_<wbr>list_<wbr>sections</code>

List a page of the sections of one board: id and name. Spends one request of the quota per page. Changes nothing.

*read-only · repeat-safe · may reach outside services.*

| Parameter | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `boardId` | `string` | yes | — | The id of a board, as pinterest_list_boards gives it: digits only. |
| `bookmark` | `string?` | — | `null` | The next value of the page before, to read the page after it; leave it out for the first page. |
| `pageSize` | `integer` | — | `25` | How many items the page holds, 1 to 250; 25 when not given. A bigger page spends the quota on fewer requests. |

<details><summary>JSON Schema</summary>

```json
{
  "type": "object",
  "properties": {
    "boardId": {
      "description": "The id of a board, as pinterest_list_boards gives it: digits only.",
      "type": "string"
    },
    "bookmark": {
      "description": "The next value of the page before, to read the page after it; leave it out for the first page.",
      "type": [
        "string",
        "null"
      ],
      "default": null
    },
    "pageSize": {
      "description": "How many items the page holds, 1 to 250; 25 when not given. A bigger page spends the quota on fewer requests.",
      "type": "integer",
      "default": 25
    }
  },
  "required": [
    "boardId"
  ]
}
```

</details>

