// Lightweight zero-dependency syntax highlighting for razor, html, js, and sh.

function escapeHtml(text) {
  return text
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
}

function span(type, text) {
  return `<span class="tok-${type}">${escapeHtml(text)}</span>`
}

function highlightPattern(source, pattern, classify) {
  let out = ""
  let last = 0
  for (const match of source.matchAll(pattern)) {
    if (match.index > last) out += escapeHtml(source.slice(last, match.index))
    out += classify(match)
    last = match.index + match[0].length
  }
  if (last < source.length) out += escapeHtml(source.slice(last))
  return out
}

function highlightTag(tagText, isRazor) {
  const match = tagText.match(/^(<\/?)([a-zA-Z][\w:-]*)([\s\S]*?)(\/?>)$/)
  if (!match) return escapeHtml(tagText)
  const [, open, name, attrs, close] = match
  const nameClass = isRazor && /^[A-Z]/.test(name) ? "component" : "tag"
  const highlightedAttrs = highlightPattern(
    attrs,
    /(@?[a-zA-Z_:][\w:.-]*)(=)("[^"]*"|'[^']*')|(@?[a-zA-Z_:][\w:.-]+)/g,
    m => {
      if (m[2]) {
        const attrName = m[1].startsWith("@") ? span("keyword", m[1]) : span("attr", m[1])
        return attrName + span("punct", m[2]) + span("string", m[3])
      }
      return m[4].startsWith("@") ? span("keyword", m[4]) : span("attr", m[4])
    }
  )
  return span("punct", open) + span(nameClass, name) + highlightedAttrs + span("punct", close)
}

function highlightHtml(source, isRazor = false) {
  const pattern = isRazor
    ? /(@\*[\s\S]*?\*@|<!--[\s\S]*?-->)|(<!doctype[^>]*>)|(<\/?[a-zA-Z][\w:-]*(?:[^>"']|"[^"]*"|'[^']*')*\/?>)|(@(?:using|code|page|namespace|inject|inherits|if|else|for|foreach|await)\b)|(@[a-zA-Z_][\w.!?[\]]*)/gi
    : /(<!--[\s\S]*?-->)|(<!doctype[^>]*>)|(<\/?[a-zA-Z][\w:-]*(?:[^>"']|"[^"]*"|'[^']*')*\/?>)/gi

  return highlightPattern(source, pattern, m => {
    if (m[1]) return span("comment", m[1])
    if (m[2]) return span("punct", m[2])
    if (m[3]) return highlightTag(m[3], isRazor)
    if (m[4]) return span("keyword", m[4])
    if (m[5]) return span("attr", m[5])
    return escapeHtml(m[0])
  })
}

function highlightCSharp(source) {
  const pattern = /(\/\/[^\n]*|\/\*[\s\S]*?\*\/)|(\$@?"(?:\\.|[^"\\])*"|"(?:\\.|[^"\\])*")|(@<[\s\S]*?(?=\n\s*\)|,\s*\n|;\s*$))|\b(private|public|protected|internal|static|readonly|sealed|class|record|struct|enum|new|return|void|var|string|bool|int|null|true|false|override|get|set|async|await|nameof|using)\b|\b([A-Z][a-zA-Z0-9_]*)\b|\b(\d+(?:\.\d+)?)\b/gm
  return highlightPattern(source, pattern, m => {
    if (m[1]) return span("comment", m[1])
    if (m[2]) return span("string", m[2])
    if (m[3]) return span("keyword", "@") + highlightHtml(m[3].slice(1), true)
    if (m[4]) return span("keyword", m[4])
    if (m[5]) return span("component", m[5])
    if (m[6]) return span("number", m[6])
    return escapeHtml(m[0])
  })
}

function highlightRazor(source) {
  const codeIndex = source.search(/^@code\b/m)
  if (codeIndex === -1) return highlightHtml(source, true)
  const markup = source.slice(0, codeIndex)
  const codeBlock = source.slice(codeIndex)
  const header = codeBlock.match(/^@code\b/)
  return highlightHtml(markup, true) + span("keyword", header[0]) + highlightCSharp(codeBlock.slice(header[0].length))
}

function highlightJs(source) {
  const pattern = /(\/\/[^\n]*|\/\*[\s\S]*?\*\/)|(`(?:\\.|[^`\\])*`|"(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*')|\b(import|export|from|const|let|var|function|class|extends|return|if|else|for|of|in|switch|case|default|break|try|catch|throw|async|await|new|typeof|this|true|false|null|undefined)\b|\b(\d+(?:\.\d+)?)\b|\b([a-zA-Z_$][\w$]*)(?=\s*\()/g
  return highlightPattern(source, pattern, m => {
    if (m[1]) return span("comment", m[1])
    if (m[2]) return span("string", m[2])
    if (m[3]) return span("keyword", m[3])
    if (m[4]) return span("number", m[4])
    if (m[5]) return span("fn", m[5])
    return escapeHtml(m[0])
  })
}

function highlightShell(source) {
  return source.split("\n").map(line =>
    highlightPattern(
      line,
      /(#.*$)|("(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*')|(^\s*(?:dotnet|npm|npx|git|python3)\b)|(\s--?[a-zA-Z0-9-]+)/g,
      m => {
        if (m[1]) return span("comment", m[1])
        if (m[2]) return span("string", m[2])
        if (m[3]) return span("keyword", m[3])
        if (m[4]) return span("attr", m[4])
        return escapeHtml(m[0])
      }
    )
  ).join("\n")
}

const highlighters = {
  razor: highlightRazor,
  html: source => highlightHtml(source, false),
  js: highlightJs,
  javascript: highlightJs,
  sh: highlightShell,
  bash: highlightShell,
}

export function highlightCode(source, language) {
  const highlighter = highlighters[(language || "").trim().toLowerCase()]
  return highlighter ? highlighter(source) : null
}
