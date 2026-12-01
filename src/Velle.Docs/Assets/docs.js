// Documentation Alpine.js CSP components registered through Velle's `velle:before-start` hook.
import { highlightCode } from "./highlight.js"

const DEMO_AREA = ".docs-preview, .docs-frame"

function showToast(message) {
  const flash = document.createElement("div")
  flash.setAttribute("popover", "manual")
  flash.setAttribute("role", "status")
  flash.setAttribute("x-data", "velleFlash")
  flash.setAttribute("x-on:animationend", "hide")
  flash.className = "flash"
  flash.addEventListener("toggle", event => {
    if (event.newState === "closed") flash.remove()
  })

  const content = document.createElement("div")
  content.className = "flash__content font-medium"
  content.textContent = message

  flash.append(content)
  document.body.append(flash)
}

function docsShell() {
  let schemeHandler

  return {
    init() {
      schemeHandler = event => {
        document.querySelectorAll("iframe.docs-frame-preview").forEach(frame => {
          const root = frame.contentDocument?.documentElement
          if (root) root.dataset.colorScheme = event.detail.colorScheme
        })
      }
      document.addEventListener("velle:color-scheme:change", schemeHandler)
    },

    destroy() {
      if (schemeHandler) {
        document.removeEventListener("velle:color-scheme:change", schemeHandler)
        schemeHandler = undefined
      }
    },

    onClick(event) {
      if (!(event.target instanceof Element)) return

      const flashTrigger = event.target.closest("[data-demo-flash]")
      if (flashTrigger) {
        const template = document.getElementById(flashTrigger.dataset.demoFlash)
        if (template instanceof HTMLTemplateElement) {
          document.body.append(template.content.cloneNode(true))
        }
        return
      }

      const toastTrigger = event.target.closest("[data-demo-toast]")
      if (toastTrigger) {
        showToast(toastTrigger.dataset.demoToast)
        return
      }

      const tokenSwatch = event.target.closest("[data-copy-token]")
      if (tokenSwatch && navigator.clipboard) {
        const token = tokenSwatch.dataset.copyToken
        navigator.clipboard.writeText(token).then(() => showToast(`Copied ${token}`)).catch(() => {})
        return
      }

      const placeholderLink = event.target.closest('a[href="#"]')
      if (placeholderLink && placeholderLink.closest(DEMO_AREA)) {
        event.preventDefault()
      }
    },

    onSubmit(event) {
      const form = event.target
      if (!(form instanceof HTMLFormElement)) return

      const method = event.submitter?.getAttribute("formmethod") || form.getAttribute("method")
      if (!form.closest(DEMO_AREA) || method === "dialog") return

      event.preventDefault()
      showToast(`Submitted ${form.getAttribute("action") || "the form"} (demo: nothing was sent)`)
    },
  }
}

function docsNav() {
  return {
    visibleCount: 1,

    get hasResults() {
      return this.visibleCount > 0
    },

    filter() {
      const query = (this.$refs.input?.value || "").trim().toLowerCase()
      let total = 0
      for (const group of this.$el.querySelectorAll("[data-docs-nav-group]")) {
        let groupVisible = 0
        for (const item of group.querySelectorAll("[data-docs-nav-item]")) {
          const text = (item.dataset.searchText || item.textContent || "").toLowerCase()
          const match = !query || text.includes(query)
          item.hidden = !match
          if (match) groupVisible++
        }
        group.hidden = groupVisible === 0
        total += groupVisible
      }
      this.visibleCount = total
    },

    clear() {
      if (!this.$refs.input?.value) return
      this.$refs.input.value = ""
      this.filter()
    },

    onShortcut(event) {
      if (!this.$el.closest("#sidebar") || !this.$refs.input) return

      const active = document.activeElement
      const typing = active && (active.tagName === "INPUT" || active.tagName === "TEXTAREA" || active.isContentEditable)
      const isSlash = event.key === "/" && !typing && !event.metaKey && !event.ctrlKey && !event.altKey
      const isCmdK = event.key.toLowerCase() === "k" && (event.metaKey || event.ctrlKey)
      if (!isSlash && !isCmdK) return

      event.preventDefault()
      this.$refs.input.focus()
      this.$refs.input.select()
    },
  }
}

function docsCode() {
  let resetTimer

  return {
    source: "",
    copied: false,

    get buttonLabel() {
      return this.copied ? "Copied" : "Copy"
    },

    init() {
      const code = this.$refs.code
      if (!code) return

      this.source = code.textContent || ""
      const highlighted = highlightCode(this.source, this.$el.dataset.lang)
      if (highlighted !== null) {
        code.innerHTML = highlighted
      }
    },

    destroy() {
      clearTimeout(resetTimer)
    },

    copy() {
      if (this.source && navigator.clipboard) {
        navigator.clipboard.writeText(this.source).catch(() => {})
      }
      this.copied = true
      clearTimeout(resetTimer)
      resetTimer = setTimeout(() => {
        this.copied = false
      }, 1500)
    },
  }
}

function docsToc() {
  let observer

  return {
    visible: false,

    get isHidden() {
      return !this.visible
    },

    init() {
      const list = this.$refs.list
      const article = document.querySelector(".docs-content")
      if (!list || !article) return

      const headings = [...article.querySelectorAll("h2[id], h3[id]")]
        .filter(heading => !heading.closest("details"))
      if (headings.length < 2) return

      const links = new Map()
      for (const heading of headings) {
        const li = document.createElement("li")
        const link = document.createElement("a")
        link.href = `#${heading.id}`
        link.textContent = heading.textContent.replace(/\s+/g, " ").trim()
        link.className = heading.tagName === "H3" ? "docs-toc__link docs-toc__link--sub" : "docs-toc__link"
        li.append(link)
        list.append(li)
        links.set(heading.id, link)
      }

      this.visible = true

      const setActive = id => {
        for (const [key, link] of links) {
          if (key === id) link.setAttribute("aria-current", "true")
          else link.removeAttribute("aria-current")
        }
      }

      setActive(headings[0].id)

      observer = new IntersectionObserver(entries => {
        const visible = entries.filter(entry => entry.isIntersecting)
        if (visible.length > 0) setActive(visible[0].target.id)
      }, { rootMargin: "-80px 0px -70% 0px" })

      for (const heading of headings) observer.observe(heading)
    },

    destroy() {
      observer?.disconnect()
      observer = undefined
    },
  }
}

window.addEventListener("velle:before-start", ({ detail: { Alpine } }) => {
  Alpine.data("docsShell", docsShell)
  Alpine.data("docsNav", docsNav)
  Alpine.data("docsCode", docsCode)
  Alpine.data("docsToc", docsToc)
})
