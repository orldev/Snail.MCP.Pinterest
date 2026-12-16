# Pins

## <code>pinterest_<wbr>list_<wbr>pins</code>

List a page of pins: of one section when boardId and sectionId are given, of one board when only boardId is, of the whole account when neither is. Each pin has id, title, description, altText, link, boardId, sectionId, createdAt, mediaType, dominantColor, the address of its largest picture, and isOwner (false for a pin saved from someone else). Spends one request of the quota per page. Changes nothing.

*read-only · repeat-safe · may reach outside services.*

| Parameter | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `boardId` | `string?` | — | `null` | The id of the board whose pins to list, as pinterest_list_boards gives it; leave it out for the pins of the whole account. |
| `sectionId` | `string?` | — | `null` | The id of a section of that board, as pinterest_list_sections gives it; needs boardId. |
| `bookmark` | `string?` | — | `null` | The next value of the page before, to read the page after it; leave it out for the first page. |
| `pageSize` | `integer` | — | `25` | How many items the page holds, 1 to 250; 25 when not given. A bigger page spends the quota on fewer requests. |

<details><summary>JSON Schema</summary>

```json
{
  "type": "object",
  "properties": {
    "boardId": {
      "description": "The id of the board whose pins to list, as pinterest_list_boards gives it; leave it out for the pins of the whole account.",
      "type": [
        "string",
        "null"
      ],
      "default": null
    },
    "sectionId": {
      "description": "The id of a section of that board, as pinterest_list_sections gives it; needs boardId.",
      "type": [
        "string",
        "null"
      ],
      "default": null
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
  }
}
```

</details>

## <code>pinterest_<wbr>get_<wbr>pin</code>

Read one pin by its id, with the same fields pinterest_list_pins gives. Spends one request of the quota. Changes nothing.

*read-only · repeat-safe · may reach outside services.*

| Parameter | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `pinId` | `string` | yes | — | The id of a pin, as pinterest_list_pins gives it: digits only. |

<details><summary>JSON Schema</summary>

```json
{
  "type": "object",
  "properties": {
    "pinId": {
      "description": "The id of a pin, as pinterest_list_pins gives it: digits only.",
      "type": "string"
    }
  },
  "required": [
    "pinId"
  ]
}
```

</details>

## <code>pinterest_<wbr>view_<wbr>pin</code>

Show one pin by its id: the fields pinterest_get_pin gives and its picture 600 pixels wide (the cover of a video, the first of several), to look at its style or contents. Spends one request of the quota; the picture comes from Pinterest's CDN and spends none. Changes nothing.

*read-only · repeat-safe · may reach outside services.*

| Parameter | Type | Required | Default | Description |
| --- | --- | --- | --- | --- |
| `pinId` | `string` | yes | — | The id of a pin, as pinterest_list_pins gives it: digits only. |

<details><summary>JSON Schema</summary>

```json
{
  "type": "object",
  "properties": {
    "pinId": {
      "description": "The id of a pin, as pinterest_list_pins gives it: digits only.",
      "type": "string"
    }
  },
  "required": [
    "pinId"
  ]
}
```

</details>

