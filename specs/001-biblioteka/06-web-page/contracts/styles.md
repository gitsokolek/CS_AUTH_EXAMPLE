# Wygląd strony

↑ [Moduł](../spec.md) · [Cała aplikacja](../../spec.md)

Kontrakt pliku `css/site.css`. Każdy wiersz to jedna reguła, w tej samej kolejności co w pliku.

| Selektor | Właściwości |
|---|---|
| `:root` | `--ink: #20292b; --faded: #55605f; --paper: #f4f1ea; --card: #fff; --line: #d8d2c4; --accent: #1d5b4f; --danger: #a12a1f;` |
| `*` | `box-sizing: border-box;` |
| `body` | `margin: 0; color: var(--ink); background: var(--paper); font: 1rem/1.5 system-ui, sans-serif;` |
| `[x-cloak]` | `display: none;` |
| `header` | `display: flex; flex-wrap: wrap; align-items: center; gap: 0.5rem 1.5rem; padding: 0.75rem 1rem; background: var(--card); border-bottom: 1px solid var(--line);` |
| `.badge` | `margin: 0; padding: 0.35rem 0.9rem; color: #fff; background: var(--accent); border-radius: 2rem; font-weight: 700;` |
| `.badge[data-status="bronze"]` | `background: #8a4a17;` |
| `.badge[data-status="silver"]` | `background: #59646c;` |
| `.badge[data-status="gold"]` | `background: #7c5c00;` |
| `.badge[data-status="platinum"]` | `background: #2c5675;` |
| `h1` | `margin: 0; font-size: 1.25rem;` |
| `h2` | `margin: 0 0 0.75rem; font-size: 1.15rem;` |
| `h3` | `margin: 1rem 0 0.25rem; font-size: 1rem;` |
| `nav` | `display: flex; gap: 1rem;` |
| `nav a` | `color: var(--accent);` |
| `nav a[aria-current]` | `color: var(--ink); font-weight: 700; text-decoration: none;` |
| `.user` | `display: flex; align-items: center; gap: 0.75rem; margin: 0 0 0 auto;` |
| `.message` | `display: block; min-height: 1.5rem; margin: 0.75rem 1rem 0; color: var(--accent); font-weight: 700;` |
| `.message[data-failed="true"]` | `color: var(--danger);` |
| `main` | `display: grid; grid-template-columns: repeat(auto-fit, minmax(min(100%, 28rem), 1fr)); align-items: start; gap: 1rem; max-width: 90rem; padding: 0.75rem 1rem 2rem;` |
| `.column` | `display: grid; gap: 1rem; min-width: 0;` |
| `.card` | `padding: 1rem; overflow-x: auto; background: var(--card); border: 1px solid var(--line); border-radius: 0.5rem;` |
| `form` | `display: flex; flex-wrap: wrap; align-items: end; gap: 0.75rem;` |
| `form label` | `display: grid; flex: 1 1 11rem; font-size: 0.9rem;` |
| `input, select, button` | `padding: 0.45rem 0.7rem; border: 1px solid var(--faded); border-radius: 0.35rem; font: inherit;` |
| `button` | `color: #fff; background: var(--accent); border-color: var(--accent); overflow-wrap: normal; cursor: pointer;` |
| `button.quiet` | `color: var(--accent); background: none;` |
| `button.danger` | `color: var(--danger); background: none; border-color: var(--danger);` |
| `:focus-visible` | `outline: 3px solid #c77700; outline-offset: 2px;` |
| `table` | `width: 100%; border-collapse: collapse;` |
| `th, td` | `padding: 0.4rem 0.75rem 0.4rem 0; border-top: 1px solid var(--line); overflow-wrap: anywhere; text-align: left; vertical-align: top;` |
| `th, code, td span` | `white-space: nowrap;` |
| `th` | `border-top: 0; color: var(--faded); font-size: 0.85rem;` |
| `ul` | `margin: 0; padding: 0; list-style: none;` |
| `.hint` | `color: var(--faded); font-size: 0.9rem;` |
| `progress` | `display: block; width: 100%; accent-color: var(--accent);` |
| `.check` | `display: block; margin: 0.5rem 0;` |
| `.token` | `padding: 0.75rem; overflow-wrap: anywhere; background: var(--paper); border-radius: 0.35rem; font: 0.85rem/1.6 ui-monospace, monospace;` |
| `.token span:nth-child(1)` | `color: #a3263f;` |
| `.token span:nth-child(2)` | `color: #5b3f9e;` |
| `.token span:nth-child(3)` | `color: #0b6078;` |
| `.events li` | `padding: 0.2rem 0; overflow-wrap: anywhere; font-size: 0.9rem;` |
| `.events time` | `color: var(--faded); font-variant-numeric: tabular-nums;` |
