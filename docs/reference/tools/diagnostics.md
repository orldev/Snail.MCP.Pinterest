# Diagnostics

## <code>pinterest_<wbr>diagnose</code>

Say what state this server is in: its version, which Pinterest it asks (the account or the sandbox), the day's request quota, and the account the token belongs to, or what to set when there is no token or Pinterest refuses it. Asking for the account spends one request of the quota. Changes nothing.

*read-only · repeat-safe · may reach outside services.*

Takes no parameters.

<details><summary>JSON Schema</summary>

```json
{
  "type": "object",
  "properties": {}
}
```

</details>

