import assert from "node:assert/strict"
import { execFileSync } from "node:child_process"
import { existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from "node:fs"
import { tmpdir } from "node:os"
import { join, relative, sep } from "node:path"
import { after, before, test } from "node:test"
import { fileURLToPath } from "node:url"

const repo = fileURLToPath(new URL("../..", import.meta.url))
const scratch = mkdtempSync(join(tmpdir(), "velle-docs-"))
const generated = join(scratch, "dotnet")
const retired = [
  "dist/extensions/htmx.js",
  "dist/js/htmx.js",
  "docs/htmx.html",
  "docs/htmx.md",
  "docs/button.html",
  "docs/button.md",
  "docs/assets/velle.js",
]
const source = (...paths) => readFileSync(join(repo, ...paths), "utf8")
const docs = name => readFileSync(join(generated, "docs", name), "utf8")

function files(root) {
  return readdirSync(root, { withFileTypes: true, recursive: true })
    .filter(entry => entry.isFile())
    .map(entry => relative(root, join(entry.parentPath, entry.name)).split(sep).join("/"))
    .sort()
}

function compareTrees(actual, expected) {
  const names = files(actual)
  assert.deepEqual(names, files(expected))
  for (const name of names) {
    const got = readFileSync(join(actual, name))
    const want = readFileSync(join(expected, name))
    assert.ok(got.equals(want), name + " differs")
  }
}

function runDocs(...args) {
  execFileSync("dotnet", ["run", "--project", "src/Velle.Docs", "--", ...args],
    { cwd: repo, encoding: "utf8" })
}

before(() => {
  for (const path of ["dist/extensions", "dist/js", "docs/assets"])
    mkdirSync(join(generated, path), { recursive: true })
  for (const path of retired) writeFileSync(join(generated, path), "old generated output")

  runDocs("--root", generated)
})
after(() => rmSync(scratch, { recursive: true, force: true }))

test("the .NET generator reproduces the committed distribution", () => {
  compareTrees(join(generated, "dist"), join(repo, "dist"))
})

test("--docs-only and --dist-only target only their respective directories", () => {
  const docsOnlyDir = join(scratch, "docs-only")
  const distOnlyDir = join(scratch, "dist-only")
  mkdirSync(docsOnlyDir, { recursive: true })
  mkdirSync(distOnlyDir, { recursive: true })

  runDocs("--root", docsOnlyDir, "--docs-only")
  assert.equal(existsSync(join(docsOnlyDir, "docs", "index.html")), true)
  assert.equal(existsSync(join(docsOnlyDir, "dist")), false)

  runDocs("--root", distOnlyDir, "--dist-only")
  assert.equal(existsSync(join(distOnlyDir, "dist", "velle.css")), true)
  assert.equal(existsSync(join(distOnlyDir, "docs")), false)
})

test("the documentation publishes every Blazor component, asset, and LLM reference without legacy CSS pages", () => {
  const blazorPages = [
    "velle-styles",
    "velle-accordion", "velle-alert", "velle-avatar", "velle-badge", "velle-breadcrumb",
    "velle-button", "velle-card", "velle-carousel", "velle-chart", "velle-collapsible", "velle-group",
    "velle-icon", "velle-kbd", "velle-list", "velle-pagination", "velle-progress", "velle-separator",
    "velle-skeleton", "velle-sortable", "velle-table", "velle-tabs",
    "velle-autosave", "velle-check-all", "velle-combobox", "velle-datepicker", "velle-dropzone",
    "velle-dual-range", "velle-editor", "velle-form-helper", "velle-input", "velle-input-clearable",
    "velle-input-copyable", "velle-input-mask", "velle-input-otp", "velle-input-revealable",
    "velle-switch", "velle-toggle", "velle-upload-preview",
    "velle-command", "velle-confirm", "velle-context-menu", "velle-dialog", "velle-dropdown",
    "velle-flash", "velle-lightbox", "velle-menu", "velle-popover", "velle-sheet",
    "velle-color-scheme", "velle-layout", "velle-resizable",
    "velle-auto-animate", "velle-auto-select", "velle-fullscreen", "velle-hotkey",
    "velle-local-time", "velle-timezone-cookie", "velle-toggle-class", "velle-web-share",
  ]
  const names = ["guide", "tokens", "utilities", ...blazorPages]

  const llms = docs("llms.txt")
  const full = docs("llms-full.txt")
  assert.match(llms, /^# Velle\n\n> /)
  for (const name of names) {
    assert.ok(llms.includes(`https://codedbyshoe.github.io/Velle/${name}.md)`), name)
    assert.ok(full.includes(docs(name + ".md")), name)
  }

  // Legacy CSS-only component pages and legacy velle.js runtime must not be published in docs/
  for (const legacy of ["button", "dialog", "layouts", "datepicker", "accordion"]) {
    assert.equal(existsSync(join(generated, "docs", legacy + ".html")), false, legacy + ".html")
    assert.equal(existsSync(join(generated, "docs", legacy + ".md")), false, legacy + ".md")
    assert.equal(llms.includes(`/${legacy}.md)`), false, legacy)
  }
  assert.equal(existsSync(join(generated, "docs", "assets", "velle.js")), false)

  const sidebarPages = ["index", "javascript", "tokens", "utilities", ...blazorPages]
  for (const page of sidebarPages) {
    const html = docs(page + ".html")
    assert.ok(html.includes(`href="${page}.html" aria-current="page"`), page)
    assert.doesNotMatch(html, /assets\/velle\.js/, page)
  }

  assert.equal(docs("assets/velle.css"), readFileSync(join(generated, "dist", "velle.css"), "utf8"))
  assert.equal(docs(".nojekyll"), "")
  assert.equal(docs("assets/docs.css"), source("src/Velle.Docs/Assets/docs.css"))
  assert.equal(docs("assets/images/avatar.svg"), source("registry/components/avatar/avatar.svg"))

  // Reflected parameters, companion components, supporting types, and live Razor previews
  assert.match(docs("velle-button.html"), /VelleButtonVariant/)
  assert.match(docs("velle-button.html"), /assets\/blazor-boot\.js/)
  assert.match(docs("velle-input.html"), /EditContext/)
  assert.match(docs("velle-list.html"), /VelleListRow/)
  assert.match(docs("velle-list.html"), /VelleListRowVariant/)
  assert.match(docs("velle-command.html"), /VelleCommandItem/)
  assert.match(docs("velle-resizable.html"), /VelleResizablePanel/)
  assert.match(docs("velle-tabs.html"), /TabItems/)
  assert.match(docs("velle-datepicker.html"), /VelleDatepickerType/)
  assert.match(docs("velle-datepicker.html"), /x-data="velleDatepicker"/)
  assert.match(docs("velle-datepicker.html"), /assets\/adapters\/datepicker\.css/)
  assert.match(docs("velle-chart.html"), /x-data="velleChart"/)
  assert.match(docs("velle-editor.html"), /x-data="velleEditor"/)
  assert.match(docs("velle-editor.html"), /<lexxy-editor/)
  assert.match(docs("velle-editor.html"), /VelleAttachmentResult/)
  assert.match(docs("velle-input-mask.html"), /x-mask="\(999\) 999-9999"/)
  assert.match(docs("velle-sortable.html"), /x-sort\.ghost="onSort"/)
  assert.match(docs("velle-layout.html"), /<iframe class="docs-frame-preview"/)
  assert.match(docs("velle-styles.html"), /IncludeDatepicker/)
  assert.match(docs("velle-icon.html"), /VelleIcons/)
  assert.ok(docs("assets/blazor/Velle.Blazor.lib.module.js").includes("afterWebStarted"))
  assert.ok(docs("assets/blazor-boot.js").includes("Velle.Blazor.lib.module.js"))
  assert.ok(docs("assets/docs.js").includes("velle:before-start"))
  assert.ok(docs("assets/highlight.js").includes("export function highlightCode"))
  assert.match(docs("index.html"), /data-docs-search/)
  assert.match(docs("index.html"), /x-data="docsShell"/)
  assert.match(docs("index.html"), /x-data="docsNav"/)
  assert.match(docs("index.html"), /x-data="docsCode"/)
  assert.match(docs("index.html"), /x-data="docsToc"/)
  assert.match(docs("index.html"), /x-data="velleToggleClass"/)
  assert.match(docs("index.html"), /x-data="velleColorScheme"/)
  assert.match(docs("index.html"), /x-data="velleDialog"/)
  assert.match(docs("index.html"), /<script type="module" src="assets\/docs\.js"><\/script>[\s\S]*<script type="module" src="assets\/blazor-boot\.js"><\/script>/)

  // Every <span class="... icon--*"> must be defined in dist/velle.css, and inline Lucide <svg class="... icon--*"> must have SVG content
  const velleCss = readFileSync(join(generated, "dist", "velle.css"), "utf8")
  const definedIcons = new Set([...velleCss.matchAll(/\.icon--([a-z0-9-]+)\b/g)].map(m => m[1]))
  for (const page of blazorPages) {
    const html = docs(page + ".html")
    for (const [, iconName] of html.matchAll(/<span\b[^>]*\bclass="[^"]*\bicon--([a-z0-9-]+)\b/g)) {
      assert.ok(definedIcons.has(iconName), `${page}.html <span class="icon--${iconName}"> is undefined in dist/velle.css`)
    }
    for (const [, iconName, body] of html.matchAll(/<svg\b[^>]*\bclass="[^"]*\bicon--([a-z0-9-]+)\b[^>]*>([\s\S]*?)<\/svg>/g)) {
      assert.ok(body.trim().length > 0, `${page}.html <svg class="icon--${iconName}"> rendered empty SVG body`)
    }
  }
  assert.match(docs("velle-icon.html"), /<svg[^>]*icon--rocket/)
})

test("regeneration removes retired htmx and legacy docs files", () => {
  for (const path of retired) assert.equal(existsSync(join(generated, path)), false, path)
  assert.equal(existsSync(join(generated, "dist/extensions")), false)
  for (const path of ["index.html", "javascript.html", "guide.md", "llms.txt", "llms-full.txt"]) {
    assert.doesNotMatch(docs(path), /\b(?:htmx|Extensions)\b/, path)
  }
})

test("the generated installation instructions match Velle.Blazor and omit legacy runtime docs", () => {
  const blazorVersion = source("Directory.Build.props").match(/<VelleBlazorVersion>([^<]+)<\/VelleBlazorVersion>/)[1]

  const blazorInstall = `dotnet add package Velle.Blazor --version ${blazorVersion}`
  const blazorPackageUrl = `https://www.nuget.org/packages/Velle.Blazor/${blazorVersion}`

  for (const path of ["index.html", "guide.md", "llms-full.txt"]) {
    const content = docs(path)
    assert.ok(content.includes(blazorInstall), path)
    assert.ok(content.includes(blazorPackageUrl), path)
    assert.doesNotMatch(content, /bin\/nuget|\/tmp\/velle-packages/, path)
  }

  for (const path of ["index.html", "javascript.html", "guide.md", "llms.txt"]) {
    const content = docs(path)
    assert.doesNotMatch(content, /Legacy <code>velle\.js<\/code>|Legacy CLI|Velle\.Tool/, path)
  }

  assert.ok(docs("javascript.html").includes("Alpine.plugin(ajax)"))
  assert.ok(docs("guide.md").includes("Alpine.plugin(ajax)"))
  assert.ok(docs("index.html").includes("VelleStyles"))
  assert.ok(docs("index.html").includes("npx skills add codedByShoe/Velle"))

  // Sidebar strips the Velle prefix while preserving Velle* in search metadata and component headings
  const navHtml = docs("velle-button.html").match(/<nav class="sidebar-menu__content"[\s\S]*?<\/nav>/)[0]
  assert.doesNotMatch(navHtml, /<span>Velle/)
  assert.ok(navHtml.includes("<span>Accordion</span>"))
  assert.ok(navHtml.includes("<span>Alert</span>"))
  assert.ok(navHtml.includes("<span>Avatar</span>"))
  assert.ok(navHtml.includes("<span>Badge</span>"))
  assert.ok(navHtml.includes("<span>Input OTP</span>"))
  assert.ok(navHtml.includes("<span>Styles</span>"))
  assert.ok(navHtml.includes("VelleButton"))
  assert.ok(docs("velle-button.html").includes("<h1>VelleButton</h1>"))
})
